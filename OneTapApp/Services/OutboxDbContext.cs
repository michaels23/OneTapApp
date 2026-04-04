using Microsoft.EntityFrameworkCore;

namespace OneTapApp.Services;

public class OutboxDbContext : DbContext
{
    public OutboxDbContext(DbContextOptions<OutboxDbContext> options) : base(options) { }

    public DbSet<OutboxEntity> Outbox { get; set; } = null!;
}

public class OutboxEntity
{
    public Guid Id { get; set; }
    public string Path { get; set; } = string.Empty;
    public string Payload { get; set; } = string.Empty;
    public DateTime CreatedUtc { get; set; }
}
