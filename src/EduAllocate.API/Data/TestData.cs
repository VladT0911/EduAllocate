using EduAllocate.Modules.AdmissionConfiguration.Infrastructure.Entities;
using EduAllocate.Modules.ParentPortal.Infrastructure.Entities;
using EduAllocate.Modules.StudentManagement.Domain;
using EduAllocate.Modules.StudentManagement.Infrastructure.Entities;

namespace EduAllocate.API.Data;

public static class TestData
{
    public static void Seed(EduAllocateContext db, TimeProvider clock)
    {
        if (db.Students.Any() || db.HighSchools.Any()) return;

        db.MiddleSchools.AddRange(
            new MiddleSchoolEntity { Id = 1, Name = "Gimnaziul de Test 1" },
            new MiddleSchoolEntity { Id = 2, Name = "Gimnaziul de Test 2" });
        db.HighSchools.AddRange(
            new HighSchoolEntity { Id = 1, Name = "Liceul Teoretic de Test" },
            new HighSchoolEntity { Id = 2, Name = "Colegiul de Test" });
        db.Specializations.AddRange(
            new SpecializationEntity { Id = 1, HighSchoolId = 1, Name = "Matematică-Informatică" },
            new SpecializationEntity { Id = 2, HighSchoolId = 1, Name = "Științe ale Naturii" },
            new SpecializationEntity { Id = 3, HighSchoolId = 2, Name = "Filologie" });
        db.SchoolClasses.AddRange(
            new SchoolClassEntity { Id = 1, SpecializationId = 1, Name = "A", Capacity = 2 },
            new SchoolClassEntity { Id = 2, SpecializationId = 1, Name = "B", Capacity = 1 },
            new SchoolClassEntity { Id = 3, SpecializationId = 2, Name = "A", Capacity = 2 },
            new SchoolClassEntity { Id = 4, SpecializationId = 3, Name = "A", Capacity = 1 });

        DateTime now = clock.GetUtcNow().UtcDateTime;
        db.PreferencePeriod.Add(new PreferencePeriodEntity { Id = 1, OpensAt = now.AddDays(-1), ClosesAt = now.AddDays(14) });

        db.Students.AddRange(
            Student(1, "Popescu", "Ana", 9.80m, 9.80m, 9.75m),
            Student(2, "Ionescu", "Mihai", 9.60m, 9.60m, 9.50m),
            Student(3, "Dumitru", "Elena", 9.40m, 9.40m, 9.30m),
            Student(4, "Stan", "Andrei", 9.40m, 9.40m, 9.30m),
            Student(5, "Marin", "Ioana", 9.15m, 9.20m, 9.00m),
            Student(6, "Radu", "Matei", 9.20m, 9.15m, 9.40m),
            Student(7, "Georgescu", "Daria", 8.50m, 8.00m, 8.70m),
            Student(8, "Toma", "Alex", 4.20m, 4.50m, 5.10m),
            Student(9, "Enache", "Maria", 7.00m, null, 8.00m),
            Student(10, "Dinu", "Sofia", 8.90m, 9.10m, 9.00m));

        // Students 9 and 10 have no preference list.
        int[][] choices = [[1, 2], [1, 2], [1, 2], [1, 3], [2, 3], [2, 1], [1], [3]];
        for (int i = 0; i < choices.Length; i++)
        {
            int id = i + 1;
            db.PreferenceLists.Add(new PreferenceListEntity { Id = id, StudentId = id, IsSubmitted = true, Version = 1 });
            db.Preferences.AddRange(choices[i].Select((s, p) => new PreferenceEntity
            {
                PreferenceListId = id, SpecializationId = s, Priority = p + 1
            }));
        }

        db.SaveChanges();
    }

    private static StudentEntity Student(int id, string last, string first, decimal? romanian, decimal? math, decimal middle) => new()
    {
        Id = id,
        MiddleSchoolId = id <= 5 ? 1 : 2,
        Cnp = $"5{id:D12}", // fictitious: month and day are 00
        LastName = last,
        FirstName = first,
        RomanianGrade = romanian,
        MathGrade = math,
        MiddleSchoolAverage = middle,
        AdmissionAverage = romanian is null || math is null
            ? null
            : Grade.Average(ToGrade(romanian.Value), ToGrade(math.Value)).Value
    };

    private static Grade ToGrade(decimal value) =>
        Grade.Create(value).Match(grade => grade, error => throw new InvalidOperationException(error.ToMessage()));
}
