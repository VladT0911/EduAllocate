using EduAllocate.Shared.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Spune aplicației că folosim SQLite și unde e fișierul
builder.Services.AddEduAllocateData(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Lipsește DefaultConnection."));

var app = builder.Build();

// Creează tabelele și adaugă datele de test
app.InitializeDatabase();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "EduAllocate"));
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();