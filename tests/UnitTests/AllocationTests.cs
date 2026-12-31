using EduAllocate.Modules.AdmissionAllocation.Domain;
using EduAllocate.Modules.ClassManagement.Domain;

namespace EduAllocate.UnitTests;

public class AllocationTests
{
    private static Candidate Student(int id, decimal average, decimal? middle, params int[] choices) =>
        new(id, average, middle, average, average, choices);

    [Fact]
    public void Allocate_HigherAverage_ChoosesFirst()
    {
        var result = AllocationEngine.Allocate(
            [Student(1, 8m, 9m, 1, 2), Student(2, 9m, 9m, 1)], new Dictionary<int, int> { [1] = 1, [2] = 1 });

        Assert.Equal([2, 1], result.Select(a => a.StudentId));
        Assert.Equal([1, 2], result.Select(a => a.SpecializationId!.Value));
    }

    [Fact]
    public void Allocate_EqualAverage_MiddleSchoolAverageDecides()
    {
        var result = AllocationEngine.Allocate(
            [Student(1, 9m, null, 1), Student(2, 9m, 9.5m, 1)], new Dictionary<int, int> { [1] = 1 });

        Assert.Equal(1, result[0].SpecializationId);
        Assert.Equal(2, result[0].StudentId);
        Assert.Equal(AllocationStatus.NotAllocatedNoSeats, result[1].Status);
    }

    [Fact]
    public void Allocate_FullTieOnLastSeat_AdmitsBoth()
    {
        var result = AllocationEngine.Allocate(
            [Student(1, 9m, 9m, 1), Student(2, 9m, 9m, 1), Student(3, 8m, 9m, 1)],
            new Dictionary<int, int> { [1] = 1 });

        Assert.Equal(2, result.Count(a => a.Status == AllocationStatus.Allocated));
        Assert.Equal(AllocationStatus.NotAllocatedNoSeats, result[2].Status);
    }

    [Fact]
    public void Allocate_NoChoices_IsNotAllocated()
    {
        var result = AllocationEngine.Allocate([Student(1, 9m, 9m)], new Dictionary<int, int>());

        Assert.Equal(AllocationStatus.NotAllocatedNoPreferences, result[0].Status);
    }

    [Fact]
    public void Form_FillsClassesInZigzag()
    {
        var result = ClassFormation.Form([10, 11, 12, 13], [new(1, 2), new(2, 2)]);

        Assert.Equal([1, 2, 2, 1], result.Select(p => p.SchoolClassId));
    }

    [Fact]
    public void Form_SkipsFullClass()
    {
        var result = ClassFormation.Form([.. Enumerable.Range(1, 46)], [new(1, 28), new(2, 20)]);

        Assert.Equal(26, result.Count(p => p.SchoolClassId == 1));
        Assert.Equal(20, result.Count(p => p.SchoolClassId == 2));
    }

    [Fact]
    public void Form_OverflowGoesToLast()
    {
        var result = ClassFormation.Form([10, 11, 12, 13], [new(1, 2), new(2, 1)]);

        Assert.Equal([1, 2, 1, 2], result.Select(p => p.SchoolClassId));
    }
}
