using Microsoft.EntityFrameworkCore;

namespace OneTapApp.Services;

public class OutboxStore
{
    readonly OutboxDbContext _db;

    public OutboxStore(OutboxDbContext db)
    {
        _db = db;
        //_db.Database.Migrate();
    }

    public async Task SaveAsync(OutboxItem item)
    {
        var e = new OutboxEntity { Id = item.Id, Path = item.Path, Payload = item.Payload, CreatedUtc = item.CreatedUtc };
        _db.Outbox.Add(e);
        await _db.SaveChangesAsync();
    }

    public IEnumerable<OutboxItem> GetAll()
    {
        return _db.Outbox.AsNoTracking().OrderBy(o => o.CreatedUtc).Select(o => new OutboxItem(o.Id, o.Path, o.Payload, o.CreatedUtc)).ToList();
    }

    public void Remove(OutboxItem item)
    {
        var e = new OutboxEntity { Id = item.Id };
        _db.Outbox.Attach(e);
        _db.Outbox.Remove(e);
        _db.SaveChanges();
    }
}
