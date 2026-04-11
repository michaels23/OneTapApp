using Microsoft.EntityFrameworkCore;

namespace OneTapApp.Services;

public interface ILabelsService
{
    Task<List<LabelEntity>> GetAllAsync();
    Task<LabelEntity> AddLabelAsync(string label);
    Task RemoveLabelAsync(Guid id);
    Task UpdateLabelAsync(Guid id, string text);
    Task ReorderAsync(List<Guid> orderedIds);
}

public class LabelsService : ILabelsService
{
    readonly OutboxDbContext _db;
    readonly List<string> _defaults = new() { "Alpha", "Bravo", "Charlie", "Delta", "Echo" };

    public LabelsService(OutboxDbContext db)
    {
        _db = db;
        // Ensure defaults exist when empty
        //if (!_db.Labels.Any())
        //{
        //    var i = 0;
        //    foreach (var d in _defaults)
        //    {
        //        _db.Labels.Add(new LabelEntity { Id = Guid.NewGuid(), Text = d, Ord = i++ });
        //    }
        //    _db.SaveChanges();
        //}
    }


    public async Task<List<LabelEntity>> GetAllAsync()
    {
        var labels = new List<LabelEntity>(); //await _db.Labels.OrderBy(l => l.Ord).ToListAsync();

        return labels;  
    }

    public async Task<LabelEntity> AddLabelAsync(string label)
    {
        var maxOrd = _db.Labels.Any() ? _db.Labels.Max(l => l.Ord) : -1;
        var entity = new LabelEntity { Id = Guid.NewGuid(), Text = label, Ord = maxOrd + 1 };
        _db.Labels.Add(entity);
        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task RemoveLabelAsync(Guid id)
    {
        var e = await _db.Labels.FindAsync(id);
        if (e != null) { _db.Labels.Remove(e); await _db.SaveChangesAsync(); }
    }

    public async Task UpdateLabelAsync(Guid id, string text)
    {
        var e = await _db.Labels.FindAsync(id);
        if (e != null) { e.Text = text; await _db.SaveChangesAsync(); }
    }

    public async Task ReorderAsync(List<Guid> orderedIds)
    {
        for (int i = 0; i < orderedIds.Count; i++)
        {
            var id = orderedIds[i];
            var e = await _db.Labels.FindAsync(id);
            if (e != null) e.Ord = i;
        }
        await _db.SaveChangesAsync();
    }
}
