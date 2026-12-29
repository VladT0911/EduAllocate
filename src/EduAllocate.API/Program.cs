using EduAllocate.API.Data;
using EduAllocate.API.Endpoints;
using EduAllocate.Modules.StudentManagement.Domain.Workflows;
using EduAllocate.Modules.AdmissionConfiguration.Domain;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddEduAllocateData(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Missing DefaultConnection in appsettings.json or user-secrets."));
builder.Services.AddScoped<SaveStudentWorkflow>();
builder.Services.AddScoped<SetPreferencePeriodWorkflow>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();

WebApplication app = builder.Build();

app.InitializeDatabase();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseHttpsRedirection();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "EduAllocate"));
}
app.MapStudents();
app.MapPreferencePeriod();
app.Run();
