namespace EduAllocate.Modules.ClassManagement.Domain;

public sealed record ClassSeats(int SchoolClassId, int Capacity);

public sealed record ClassPlacement(int StudentId, int SchoolClassId);

public static class ClassFormation
{
    /// <summary>
    /// Places students, given in ranking order, in zigzag over the classes of one specialization
    /// (A, B, B, A), so that the classes are balanced. A full class is skipped.
    /// Students admitted over capacity (ties on the last seat) go to the last class.
    /// </summary>
    public static IReadOnlyList<ClassPlacement> Form(
        IReadOnlyList<int> rankedStudentIds, IReadOnlyList<ClassSeats> classes)
    {
        if (rankedStudentIds.Count == 0)
            return [];

        var free = classes.Select(c => c.Capacity).ToArray();
        int seatsLeft = free.Sum();

        // One full zigzag: 0, 1, ..., n-1, n-1, ..., 1, 0.
        var zigzag = Enumerable.Range(0, classes.Count)
            .Concat(Enumerable.Range(0, classes.Count).Reverse())
            .ToArray();
        int turn = 0;

        var placements = new List<ClassPlacement>(rankedStudentIds.Count);
        foreach (int studentId in rankedStudentIds)
        {
            if (seatsLeft == 0)
            {
                placements.Add(new ClassPlacement(studentId, classes[^1].SchoolClassId));
                continue;
            }

            while (free[zigzag[turn % zigzag.Length]] == 0)
                turn++;

            int index = zigzag[turn++ % zigzag.Length];
            free[index]--;
            seatsLeft--;
            placements.Add(new ClassPlacement(studentId, classes[index].SchoolClassId));
        }

        return placements;
    }
}
