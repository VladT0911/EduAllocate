using EduAllocate.API.Data;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddEduAllocateData(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Missing DefaultConnection in appsettings.json or user-secrets."));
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
app.Run();
