using EduAllocate.Modules.StudentManagement.Domain;

namespace UnitTests;

public class StudentTests
{
    private static Student Classify(decimal? romanian, decimal? math, decimal? middle = 9.75m) =>
        new Student.Unvalidated("0000000000001", "Popescu", "Ana", romanian, math, middle)
            .Validate()
            .Match(valid => valid.CheckEligibility(), _ => throw new InvalidOperationException());

    [Fact]
    public void CheckEligibility_ValidGrades_TruncatesAverage()
    {
        var student = Assert.IsType<Student.Eligible>(Classify(9.15m, 9.20m));
        Assert.Equal(9.17m, student.AdmissionAverage.Value);
    }

    [Fact]
    public void CheckEligibility_MissingGrade_IsIncomplete()
    {
        var student = Assert.IsType<Student.Incomplete>(Classify(8m, null));
        Assert.Null(student.AdmissionAverage);
    }

    [Fact]
    public void CheckEligibility_MissingMiddleSchoolAverage_IsIncomplete() =>
        Assert.IsType<Student.Incomplete>(Classify(8m, 9m, null));

    [Fact]
    public void CheckEligibility_AverageBelowFive_IsEligible() =>
        Assert.IsType<Student.Eligible>(Classify(4m, 4.5m));

    [Fact]
    public void Validate_SeveralInvalidFields_ReportsAllErrors()
    {
        int errors = new Student.Unvalidated("1", "", "Ana", 11m, 0m, null)
            .Validate()
            .Match(_ => 0, list => list.Count);
        Assert.Equal(4, errors);
    }
}
