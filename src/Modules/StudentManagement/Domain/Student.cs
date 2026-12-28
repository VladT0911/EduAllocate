namespace StudentManagement.Domain;

public class Student
{
    public int Id { get; set; }
    public required string Cnp { get; set; }
    public required string LastName { get; set; }
    public required string FirstName { get; set; }

    public decimal? RomanianGrade { get; private set; }
    public decimal? MathGrade { get; private set; }
    public decimal? MiddleSchoolAverage { get; set; }
    public decimal? AdmissionAverage { get; private set; }

    public bool IsEligible => AdmissionAverage.HasValue && MiddleSchoolAverage.HasValue;

    public void SetGrades(decimal? romanianGrade, decimal? mathGrade)
    {
        RomanianGrade = romanianGrade;
        MathGrade = mathGrade;

        if (romanianGrade.HasValue && mathGrade.HasValue)
        {
            decimal average = (romanianGrade.Value + mathGrade.Value) / 2;
            AdmissionAverage = Math.Truncate(average * 100) / 100;
        }
        else
        {
            AdmissionAverage = null;
        }
    }
}
