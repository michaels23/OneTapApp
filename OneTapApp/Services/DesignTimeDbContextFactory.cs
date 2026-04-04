using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace OneTapApp.Services;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<OutboxDbContext>
{
    public OutboxDbContext CreateDbContext(string[] args)
    {
        var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "onetapapp_outbox.db");
        var options = new DbContextOptionsBuilder<OutboxDbContext>()
            .UseSqlite($"Data Source={dbPath}")
            .Options;

        return new OutboxDbContext(options);
    }
}
