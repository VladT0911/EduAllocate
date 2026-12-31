using EduAllocate.API.Data;
using EduAllocate.API.Endpoints;
using EduAllocate.Modules.StudentManagement.Domain.Workflows;
using EduAllocate.Modules.AdmissionConfiguration.Domain;
using EduAllocate.Modules.ParentPortal.Domain;
using EduAllocate.Modules.AdmissionConfiguration.Domain.Workflows;
using EduAllocate.Modules.IdentityAccess.Domain.Workflows;
using Microsoft.AspNetCore.Authentication.Cookies;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddEduAllocateData(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Missing DefaultConnection in appsettings.json or user-secrets."));
builder.Services.AddScoped<SaveStudentWorkflow>();
builder.Services.AddScoped<SetPreferencePeriodWorkflow>();
builder.Services.AddScoped<LoginWorkflow>();
builder.Services.AddScoped<GenerateParentPasswordWorkflow>();
builder.Services.AddScoped<GenerateSchoolPasswordWorkflow>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
builder.Services.AddAuthorization();
builder.Services.AddScoped<HighSchoolWorkflow>();
builder.Services.AddScoped<SpecializationWorkflow>();
builder.Services.AddScoped<SchoolClassWorkflow>();
builder.Services.AddScoped<AllocationRunner>();
builder.Services.AddHostedService<AllocationBackgroundService>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddScoped<SavePreferencesWorkflow>();

WebApplication app = builder.Build();

app.InitializeDatabase();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "EduAllocate"));
}
app.MapAuthentication();
app.MapMiddleSchools();
app.MapStudents();
app.MapParentPassword();
app.MapPreferencePeriod();
app.MapPreferences();
app.MapAllocation();
app.MapHighSchools();
app.MapSpecializations();
app.MapSchoolClasses();
app.Run();
