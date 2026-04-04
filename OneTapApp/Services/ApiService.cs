using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace OneTapApp.Services;

public interface IApiService
{
    Task PostAsync<T>(string relativeUrl, T payload);
}

public class ApiService : IApiService
{
    readonly HttpClient _http;
    readonly ILogger<ApiService> _log;
    readonly ApiOptions _options;
    readonly OutboxStore _outbox;

    public ApiService(HttpClient http, ILogger<ApiService> log, IOptions<ApiOptions> options, OutboxStore outbox)
    {
        _http = http;
        _log = log;
        _options = options.Value;
        _outbox = outbox;
    }

    public async Task PostAsync<T>(string relativeUrl, T payload)
    {
        var opts = _options;

        // Define transient check for HTTP responses
        bool IsTransient(HttpResponseMessage? r) => r == null || ((int)r.StatusCode >= 500) || r.StatusCode == System.Net.HttpStatusCode.RequestTimeout;

        var attempt = 0;
        while (true)
        {
            attempt++;
            try
            {
                var res = await _http.PostAsJsonAsync(relativeUrl, payload);
                if (res.IsSuccessStatusCode) return;

                var content = await res.Content.ReadAsStringAsync();
                _log.LogWarning("Non-success status {Status} from {Url}: {Content}", res.StatusCode, relativeUrl, content);

                if (!IsTransient(res) || attempt > Math.Max(1, opts.RetryCount))
                    throw new HttpRequestException($"Response {res.StatusCode}: {content}");
            }
            catch (Exception ex) when (attempt <= Math.Max(1, opts.RetryCount))
            {
                _log.LogWarning(ex, "Transient failure posting to {Url}, attempt {Attempt}", relativeUrl, attempt);
                // Backoff with jitter
                var backoff = TimeSpan.FromSeconds(Math.Pow(2, attempt));
                var jitter = TimeSpan.FromMilliseconds(new Random().Next(0, 1000));
                await Task.Delay(backoff + jitter);
                continue;
            }
            catch (Exception ex)
            {
                _log.LogWarning(ex, "POST failed, saving to outbox {Url}", relativeUrl);
                // Save to outbox for later retry
                try
                {
                    var json = JsonSerializer.Serialize(payload);
                    var item = new OutboxItem(Guid.NewGuid(), relativeUrl, json, DateTime.UtcNow);
                    await _outbox.SaveAsync(item);
                }
                catch (Exception saveEx)
                {
                    _log.LogError(saveEx, "Failed to save outbox item");
                }

                throw;
            }
        }
    }
}
