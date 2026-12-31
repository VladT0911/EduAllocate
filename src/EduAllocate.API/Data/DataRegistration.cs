using EduAllocate.API.Data.Repositories;
using EduAllocate.Modules.StudentManagement.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using EduAllocate.API.Data.Queries;
using EduAllocate.Modules.AdmissionConfiguration.Domain;
using EduAllocate.Modules.ParentPortal.Domain;
using EduAllocate.Modules.AdmissionConfiguration.Domain.Repositories;
using EduAllocate.Modules.IdentityAccess.Domain.Repositories;

namespace EduAllocate.API.Data;


public static class DataRegistration
{
    public static IServiceCollection AddEduAllocateData(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<IStudentsRepository, StudentsRepository>();
        services.AddScoped<IStudentsQuery, StudentsQuery>();
        services.AddScoped<IPreferencePeriodRepository, PreferencePeriodRepository>();
        services.AddScoped<IPreferenceListRepository, PreferenceListRepository>();
        services.AddScoped<IHighSchoolsQuery, HighSchoolsQuery>();
        services.AddScoped<IHighSchoolsRepository, HighSchoolsRepository>();
        services.AddScoped<IAccountsRepository, AccountsRepository>();
        return services.AddDbContext<EduAllocateContext>(o => o.UseSqlite(connectionString));
    }

    public static void InitializeDatabase(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EduAllocateContext>();
        db.Database.EnsureCreated();
        if (app.Environment.IsDevelopment())
            TestData.Seed(db, scope.ServiceProvider.GetRequiredService<TimeProvider>());
        AdministratorAccount.Create(db, app.Configuration);
    }
}
