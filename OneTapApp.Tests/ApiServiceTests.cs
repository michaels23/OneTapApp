using System.Net.Http;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using OneTapApp.Services;
using Xunit;

public class ApiServiceTests
{
    [Fact]
    public async Task PostAsync_Success_DoesNotSaveOutbox()
    {
        var handler = new DelegatingHandlerStub(new HttpResponseMessage(HttpStatusCode.OK));
        var client = new HttpClient(handler) { BaseAddress = new System.Uri("https://test") };
        var options = Options.Create(new ApiOptions { BaseAddress = "https://test", RetryCount = 1 });
        var outbox = new OutboxStore(new InMemoryOutboxDbContextFactory().Create());
        var svc = new ApiService(client, NullLogger<ApiService>.Instance, Options.Create(new ApiOptions()), outbox);

        await svc.PostAsync("/events", new { Label = "x" });

        var items = outbox.GetAll();
        Assert.Empty(items);
    }

    [Fact]
    public async Task PostAsync_Failure_SavesOutbox()
    {
        var handler = new DelegatingHandlerStub(new HttpResponseMessage(HttpStatusCode.InternalServerError));
        var client = new HttpClient(handler) { BaseAddress = new System.Uri("https://test") };
        var outbox = new OutboxStore(new InMemoryOutboxDbContextFactory().Create());
        var svc = new ApiService(client, NullLogger<ApiService>.Instance, Options.Create(new ApiOptions()), outbox);

        await Assert.ThrowsAsync<HttpRequestException>(async () => await svc.PostAsync("/events", new { Label = "x" }));

        var items = outbox.GetAll();
        Assert.NotEmpty(items);
    }
}
