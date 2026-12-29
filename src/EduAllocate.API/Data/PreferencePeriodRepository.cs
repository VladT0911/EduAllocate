using EduAllocate.Modules.AdmissionConfiguration.Domain;
using EduAllocate.Modules.AdmissionConfiguration.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduAllocate.API.Data;

public sealed class PreferencePeriodRepository(EduAllocateContext db) : IPreferencePeriodRepository
{
    public async Task<PreferenceWindow?> GetAsync(CancellationToken ct)
    {
        var row = await db.PreferencePeriod.AsNoTracking().SingleOrDefaultAsync(ct);
        return row is null
            ? null
            : PreferenceWindow.Create(Utc(row.OpensAt), Utc(row.ClosesAt)).Match(
                window => window,
                error => throw new InvalidDataException(error.ToMessage()));
    }

    public async Task SaveAsync(PreferenceWindow window, CancellationToken ct)
    {
        // There is a single row: update it, or create it the first time.
        var row = await db.PreferencePeriod.SingleOrDefaultAsync(ct)
                  ?? db.PreferencePeriod.Add(new PreferencePeriodEntity { Id = 1 }).Entity;
        row.OpensAt = window.OpensAt.UtcDateTime;
        row.ClosesAt = window.ClosesAt.UtcDateTime;
        await db.SaveChangesAsync(ct);
    }

    private static DateTimeOffset Utc(DateTime value) => new(DateTime.SpecifyKind(value, DateTimeKind.Utc));
}