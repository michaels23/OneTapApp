using Microsoft.EntityFrameworkCore;
using OneTapApp.Services;

public class InMemoryOutboxDbContextFactory
{
    public OutboxDbContext Create()
    {
        var options = new DbContextOptionsBuilder<OutboxDbContext>()
            .UseInMemoryDatabase("testdb")
            .Options;

        var db = new OutboxDbContext(options);
        db.Database.EnsureCreated();
        return db;
    }
}

public class DelegatingHandlerStub : DelegatingHandler
{
    readonly HttpResponseMessage _response;

    public DelegatingHandlerStub(HttpResponseMessage response)
    {
        _response = response;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        return Task.FromResult(_response);
    }
}
