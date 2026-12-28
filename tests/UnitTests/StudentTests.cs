using StudentManagement.Domain;

namespace UnitTests;

public class StudentTests
{
  private static Student CreateStudent()
  {
    return new Student
    {
      Cnp = "0000000000001",
      LastName = "Popescu",
      FirstName = "Ana",
      MiddleSchoolAverage = 9.75m
    };
  }

  [Fact]
  public void SetGrades_TruncatesAverageToTwoDecimals()
  {
    var student = CreateStudent();

    student.SetGrades(9.15m, 9.20m);

    Assert.Equal(9.17m, student.AdmissionAverage);
  }

  [Fact]
  public void SetGrades_RecalculatesAverage_WhenGradeChanges()
  {
    var student = CreateStudent();
    student.SetGrades(8.00m, 9.00m);

    student.SetGrades(10.00m, 9.00m);

    Assert.Equal(9.50m, student.AdmissionAverage);
  }

  [Fact]
  public void IsEligible_IsFalse_WhenGradeIsMissing()
  {
    var student = CreateStudent();

    student.SetGrades(8.00m, null);

    Assert.Null(student.AdmissionAverage);
    Assert.False(student.IsEligible);
  }

  [Fact]
  public void IsEligible_IsFalse_WhenMiddleSchoolAverageIsMissing()
  {
    var student = CreateStudent();
    student.MiddleSchoolAverage = null;

    student.SetGrades(8.00m, 9.00m);

    Assert.False(student.IsEligible);
  }

  [Fact]
  public void IsEligible_IsTrue_WhenAverageIsBelowFive()
  {
    var student = CreateStudent();

    student.SetGrades(4.00m, 4.50m);

    Assert.True(student.IsEligible);
  }
}
