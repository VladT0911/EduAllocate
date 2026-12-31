namespace EduAllocate.Modules.StudentManagement.Infrastructure.Entities;

/// <summary>EF entity for one database row.</summary>
public sealed class StudentEntity
{
    public int Id { get; set; }
    public int MiddleSchoolId { get; set; }
    public required string Cnp { get; set; }
    public required string LastName { get; set; }
    public required string FirstName { get; set; }
    public decimal? RomanianGrade { get; set; }
    public decimal? MathGrade { get; set; }
    public decimal? MiddleSchoolAverage { get; set; }
    public decimal? AdmissionAverage { get; set; }
}
