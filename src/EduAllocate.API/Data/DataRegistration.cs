using Microsoft.EntityFrameworkCore;

namespace EduAllocate.Shared.Infrastructure;

public static class DataRegistration
{
    public static IServiceCollection AddEduAllocateData(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton(TimeProvider.System);
        return services.AddDbContext<EduAllocateContext>(o => o.UseSqlite(connectionString));
    }

    public static void InitializeDatabase(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<EduAllocateContext>();
        db.Database.EnsureCreated();
        if (app.Environment.IsDevelopment())
            TestData.Seed(db, scope.ServiceProvider.GetRequiredService<TimeProvider>());
    }
}
