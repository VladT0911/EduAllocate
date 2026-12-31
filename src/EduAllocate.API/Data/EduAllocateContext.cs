using EduAllocate.Modules.AdmissionAllocation.Infrastructure.Entities;
using EduAllocate.Modules.AdmissionConfiguration.Infrastructure.Entities;
using EduAllocate.Modules.ClassManagement.Infrastructure.Entities;
using EduAllocate.Modules.IdentityAccess.Infrastructure.Entities;
using EduAllocate.Modules.ParentPortal.Infrastructure.Entities;
using EduAllocate.Modules.StudentManagement.Infrastructure.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduAllocate.API.Data;

public sealed class EduAllocateContext(DbContextOptions<EduAllocateContext> options) : DbContext(options)
{
    public DbSet<MiddleSchoolEntity> MiddleSchools => Set<MiddleSchoolEntity>();
    public DbSet<StudentEntity> Students => Set<StudentEntity>();
    public DbSet<HighSchoolEntity> HighSchools => Set<HighSchoolEntity>();
    public DbSet<SpecializationEntity> Specializations => Set<SpecializationEntity>();
    public DbSet<SchoolClassEntity> SchoolClasses => Set<SchoolClassEntity>();
    public DbSet<PreferencePeriodEntity> PreferencePeriod => Set<PreferencePeriodEntity>();
    public DbSet<PreferenceListEntity> PreferenceLists => Set<PreferenceListEntity>();
    public DbSet<PreferenceEntity> Preferences => Set<PreferenceEntity>();
    public DbSet<AccountEntity> Accounts => Set<AccountEntity>();
    public DbSet<AllocationRunEntity> AllocationRuns => Set<AllocationRunEntity>();
    public DbSet<AllocationResultEntity> AllocationResults => Set<AllocationResultEntity>();
    public DbSet<ClassAssignmentEntity> ClassAssignments => Set<ClassAssignmentEntity>();

    // SQLite stores decimal as TEXT, which sorts wrongly; REAL keeps ordering correct.
    protected override void ConfigureConventions(ModelConfigurationBuilder builder) =>
        builder.Properties<decimal>().HaveConversion<double>().HavePrecision(4, 2);

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<StudentEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.ToTable("Students", t =>
            {
                t.HasCheckConstraint("CK_Students_Cnp", "length(Cnp) = 13");
                t.HasCheckConstraint("CK_Students_RomanianGrade", "RomanianGrade BETWEEN 1 AND 10");
                t.HasCheckConstraint("CK_Students_MathGrade", "MathGrade BETWEEN 1 AND 10");
                t.HasCheckConstraint("CK_Students_MiddleSchoolAverage", "MiddleSchoolAverage BETWEEN 1 AND 10");
            });
            e.HasIndex(x => x.Cnp).IsUnique().HasDatabaseName("UQ_Students_Cnp");
        });

        model.Entity<MiddleSchoolEntity>(e =>
        {
            e.ToTable("MiddleSchools");
            e.Property(x => x.Name).HasMaxLength(100);
            e.HasIndex(x => x.Name).IsUnique().HasDatabaseName("UQ_MiddleSchools_Name");
        });

        model.Entity<StudentEntity>()
            .HasOne<MiddleSchoolEntity>().WithMany().HasForeignKey(x => x.MiddleSchoolId)
            .OnDelete(DeleteBehavior.Cascade).HasConstraintName("FK_Students_MiddleSchoolId");

        model.Entity<HighSchoolEntity>().ToTable("HighSchools");

        model.Entity<SpecializationEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.ToTable("Specializations");
            e.HasOne<HighSchoolEntity>().WithMany().HasForeignKey(x => x.HighSchoolId).HasConstraintName("FK_Specializations_HighSchoolId");
        });

        model.Entity<SchoolClassEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.ToTable("SchoolClasses", t => t.HasCheckConstraint("CK_SchoolClasses_Capacity", "Capacity > 0"));
            e.HasOne<SpecializationEntity>().WithMany().HasForeignKey(x => x.SpecializationId).HasConstraintName("FK_SchoolClasses_SpecializationId");
        });

        model.Entity<PreferencePeriodEntity>().ToTable("PreferencePeriod", t =>
        {
            t.HasCheckConstraint("CK_PreferencePeriod_SingleRow", "Id = 1");
            t.HasCheckConstraint("CK_PreferencePeriod_Dates", "ClosesAt > OpensAt");
        });

        model.Entity<PreferenceListEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.ToTable("PreferenceLists");
            e.HasIndex(x => x.StudentId).IsUnique().HasDatabaseName("UQ_PreferenceLists_StudentId");
            e.Property(x => x.Version).IsConcurrencyToken();
            e.HasOne<StudentEntity>().WithOne().HasForeignKey<PreferenceListEntity>(x => x.StudentId).HasConstraintName("FK_PreferenceLists_StudentId");
        });

        model.Entity<PreferenceEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.ToTable("Preferences", t => t.HasCheckConstraint("CK_Preferences_Priority", "Priority >= 1"));
            e.HasIndex(x => new { x.PreferenceListId, x.Priority }).IsUnique().HasDatabaseName("UQ_Preferences_Priority");
            e.HasIndex(x => new { x.PreferenceListId, x.SpecializationId }).IsUnique().HasDatabaseName("UQ_Preferences_Specialization");
            e.HasOne<PreferenceListEntity>().WithMany().HasForeignKey(x => x.PreferenceListId).HasConstraintName("FK_Preferences_PreferenceListId");
            e.HasOne<SpecializationEntity>().WithMany().HasForeignKey(x => x.SpecializationId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("FK_Preferences_SpecializationId");
        });

        model.Entity<AccountEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.ToTable("Accounts");
            e.Property(x => x.Role).HasConversion<string>();
            e.HasIndex(x => x.Username).IsUnique().HasDatabaseName("UQ_Accounts_Username");
            e.HasIndex(x => x.StudentId).IsUnique().HasDatabaseName("UQ_Accounts_StudentId");
            e.HasOne<StudentEntity>().WithOne().HasForeignKey<AccountEntity>(x => x.StudentId).OnDelete(DeleteBehavior.Cascade).HasConstraintName("FK_Accounts_StudentId");
            e.HasIndex(x => x.MiddleSchoolId).IsUnique().HasDatabaseName("UQ_Accounts_MiddleSchoolId");
            e.HasOne<MiddleSchoolEntity>().WithOne().HasForeignKey<AccountEntity>(x => x.MiddleSchoolId)
                .OnDelete(DeleteBehavior.Cascade).HasConstraintName("FK_Accounts_MiddleSchoolId");
        });

        model.Entity<AllocationRunEntity>().ToTable("AllocationRuns");

        model.Entity<AllocationResultEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.ToTable("AllocationResults");
            e.Property(x => x.Status).HasConversion<string>();
            e.HasIndex(x => new { x.AllocationRunId, x.StudentId }).IsUnique().HasDatabaseName("UQ_AllocationResults_Run_Student");
            e.HasOne<AllocationRunEntity>().WithMany().HasForeignKey(x => x.AllocationRunId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("FK_AllocationResults_AllocationRunId");
            e.HasOne<StudentEntity>().WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("FK_AllocationResults_StudentId");
            e.HasOne<SpecializationEntity>().WithMany().HasForeignKey(x => x.SpecializationId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("FK_AllocationResults_SpecializationId");
        });

        model.Entity<ClassAssignmentEntity>(e =>
        {
            e.HasKey(x => x.Id);
            e.ToTable("ClassAssignments");
            e.HasIndex(x => new { x.AllocationRunId, x.StudentId }).IsUnique().HasDatabaseName("UQ_ClassAssignments_Run_Student");
            e.HasOne<AllocationRunEntity>().WithMany().HasForeignKey(x => x.AllocationRunId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("FK_ClassAssignments_AllocationRunId");
            e.HasOne<StudentEntity>().WithMany().HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("FK_ClassAssignments_StudentId");
            e.HasOne<SchoolClassEntity>().WithMany().HasForeignKey(x => x.SchoolClassId).OnDelete(DeleteBehavior.Restrict).HasConstraintName("FK_ClassAssignments_SchoolClassId");
        });

        model.Entity<StudentEntity>(e =>
        {
            e.Property(x => x.Cnp).HasMaxLength(13);
            e.Property(x => x.LastName).HasMaxLength(100);
            e.Property(x => x.FirstName).HasMaxLength(100);
        });
        model.Entity<HighSchoolEntity>().Property(x => x.Name).HasMaxLength(100);
        model.Entity<SpecializationEntity>().Property(x => x.Name).HasMaxLength(100);
        model.Entity<SchoolClassEntity>().Property(x => x.Name).HasMaxLength(100);
        model.Entity<AccountEntity>().Property(x => x.Username).HasMaxLength(50);
    }
}
