namespace EduAllocate.Modules.AdmissionAllocation.Domain;

/// <summary>An eligible student: both exam grades exist. Choices are empty if no list was submitted.</summary>
public sealed record Candidate(
    int StudentId,
    decimal AdmissionAverage,
    decimal? MiddleSchoolAverage,
    decimal RomanianGrade,
    decimal MathGrade,
    IReadOnlyList<int> Choices);

public sealed record Allocation(int StudentId, decimal AdmissionAverage, AllocationStatus Status, int? SpecializationId);

public static class AllocationEngine
{
    /// <summary>
    /// Returns the allocations in ranking order. Tie-break: middle school average, Romanian, math.
    /// Students equal on everything are processed together, so all of them get the last seat.
    /// </summary>
    public static IReadOnlyList<Allocation> Allocate(
        IReadOnlyList<Candidate> candidates, IReadOnlyDictionary<int, int> seatsBySpecialization)
    {
        var free = new Dictionary<int, int>(seatsBySpecialization);
        var results = new List<Allocation>(candidates.Count);

        var ranking = candidates
            .GroupBy(c => (c.AdmissionAverage, Middle: c.MiddleSchoolAverage ?? 0m, c.RomanianGrade, c.MathGrade))
            .OrderByDescending(g => g.Key.AdmissionAverage)
            .ThenByDescending(g => g.Key.Middle)
            .ThenByDescending(g => g.Key.RomanianGrade)
            .ThenByDescending(g => g.Key.MathGrade);

        foreach (var tied in ranking)
        {
            // Seats are taken only after the whole group has chosen.
            var group = tied.OrderBy(c => c.StudentId).Select(c => Choose(c, free)).ToList();
            foreach (var allocation in group)
                if (allocation.SpecializationId is { } id)
                    free[id]--;
            results.AddRange(group);
        }

        return results;
    }

    private static Allocation Choose(Candidate candidate, Dictionary<int, int> free)
    {
        foreach (int id in candidate.Choices)
            if (free.GetValueOrDefault(id) > 0)
                return new(candidate.StudentId, candidate.AdmissionAverage, AllocationStatus.Allocated, id);

        var status = candidate.Choices.Count == 0
            ? AllocationStatus.NotAllocatedNoPreferences
            : AllocationStatus.NotAllocatedNoSeats;
        return new(candidate.StudentId, candidate.AdmissionAverage, status, null);
    }
}
