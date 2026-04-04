using System;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace OneTapApp.Services;

public class OutboxProcessor : BackgroundService
{
    readonly OutboxStore _store;
    readonly IServiceProvider _sp;
    readonly ILogger<OutboxProcessor> _log;
    readonly ApiOptions _opts;

    public OutboxProcessor(OutboxStore store, IServiceProvider sp, ILogger<OutboxProcessor> log, IOptions<ApiOptions> opts)
    {
        _store = store;
        _sp = sp;
        _log = log;
        _opts = opts.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var delay = TimeSpan.FromSeconds(Math.Max(5, _opts.OutboxProcessIntervalSeconds));

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessOnceAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _log.LogError(ex, "Outbox processing failed");
            }

            await Task.Delay(delay, stoppingToken);
        }
    }

    async Task ProcessOnceAsync(CancellationToken ct)
    {
        var items = _store.GetAll().ToList();
        if (!items.Any()) return;

        using var scope = _sp.CreateScope();
        var api = scope.ServiceProvider.GetRequiredService<IApiService>();

        foreach (var item in items)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                await api.PostAsync(item.Path, JsonSerializer.Deserialize<object>(item.Payload) ?? item.Payload);
                _store.Remove(item);
                _log.LogInformation("Sent outbox item {Id}", item.Id);
            }
            catch (Exception ex)
            {
                _log.LogWarning(ex, "Failed to send outbox item {Id}", item.Id);
            }
        }
    }
}
