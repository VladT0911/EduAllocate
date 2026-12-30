using EduAllocate.Modules.ParentPortal.Domain;
using EduAllocate.Modules.ParentPortal.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduAllocate.API.Data.Repositories;

public sealed class PreferenceListRepository(EduAllocateContext db) : IPreferenceListRepository
{
    public async Task<PreferenceListSnapshot?> GetAsync(int studentId, CancellationToken ct)
    {
        var list = await db.PreferenceLists.AsNoTracking()
            .SingleOrDefaultAsync(l => l.StudentId == studentId, ct);
        if (list is null)
            return null;

        var ids = await db.Preferences.AsNoTracking()
            .Where(p => p.PreferenceListId == list.Id)
            .OrderBy(p => p.Priority)
            .Select(p => p.SpecializationId)
            .ToListAsync(ct);

        return new PreferenceListSnapshot(list.IsSubmitted, list.Version, ids);
    }

    public async Task<bool?> HasBothExamGradesAsync(int studentId, CancellationToken ct)
    {
        var student = await db.Students.AsNoTracking()
            .SingleOrDefaultAsync(s => s.Id == studentId, ct);
            return student is null ? null : student.RomanianGrade is not null && student.MathGrade is not null && student.MiddleSchoolAverage is not null;
    }

    public async Task<bool> SpecializationsExistAsync(IReadOnlyList<int> ids, CancellationToken ct) =>
        await db.Specializations.CountAsync(s => ids.Contains(s.Id), ct) == ids.Count;

    public async Task<bool> SaveAsync(SavePreferencesCommand command, CancellationToken ct)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(ct);

        var list = await db.PreferenceLists.SingleOrDefaultAsync(l => l.StudentId == command.StudentId, ct);
        if ((list?.Version ?? 0) != command.ExpectedVersion)
            return false;

        list ??= db.PreferenceLists.Add(new PreferenceListEntity { StudentId = command.StudentId }).Entity;
        list.Version = command.ExpectedVersion + 1;
        list.IsSubmitted = command.Submit;

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return false;
        }

        // ștergem lista veche și o scriem din nou, în ordinea aleasă de părinte
        await db.Preferences.Where(p => p.PreferenceListId == list.Id).ExecuteDeleteAsync(ct);
        db.Preferences.AddRange(command.ToChoices().Select(c => new PreferenceEntity
        {
            PreferenceListId = list.Id,
            SpecializationId = c.SpecializationId,
            Priority = c.Priority,
        }));
        await db.SaveChangesAsync(ct);

        await transaction.CommitAsync(ct);
        return true;
    }
}