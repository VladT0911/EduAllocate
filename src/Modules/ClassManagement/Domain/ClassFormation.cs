namespace EduAllocate.Modules.ClassManagement.Domain;

public sealed record ClassSeats(int SchoolClassId, int Capacity);

public sealed record ClassPlacement(int StudentId, int SchoolClassId);

public static class ClassFormation
{
    /// <summary>
    /// Fills the classes of one specialization in the given order, with students in ranking order.
    /// Students admitted over capacity (ties on the last seat) go to the last class.
    /// </summary>
    public static IReadOnlyList<ClassPlacement> Form(
        IReadOnlyList<int> rankedStudentIds, IReadOnlyList<ClassSeats> classes)
    {
        if (rankedStudentIds.Count == 0)
            return [];

        var seats = classes.SelectMany(c => Enumerable.Repeat(c.SchoolClassId, c.Capacity)).ToList();
        return [.. rankedStudentIds.Select((student, i) =>
            new ClassPlacement(student, i < seats.Count ? seats[i] : classes[^1].SchoolClassId))];
    }
}
