using System.Data;
using LearnCsharp.Data;
using LearnCsharp.Services;
using LearnCsharp.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);

// === Services ===

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Sistem Akademik API",
        Version = "v1",
        Description = "API untuk sistem akademik sederhana (Siswa, Guru, Kelas, Mata Pelajaran, Raport)."
    });

    // Sertakan XML comments agar dokumentasi endpoint muncul di Swagger UI
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

// === Database (EF Core + Pomelo MySQL) ===

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' tidak ditemukan di appsettings.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// === Dependency Injection (Services) ===

builder.Services.AddScoped<ISiswaService, SiswaService>();
builder.Services.AddScoped<IGuruService, GuruService>();

// Inject IDbConnection untuk Dapper (raw SQL di Services)
builder.Services.AddScoped<IDbConnection>(_ =>
    new MySqlConnection(
        builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// === Middleware Pipeline ===
// CLAUDE.md: Swagger aktif di SEMUA environment untuk project belajar.

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Sistem Akademik API V1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
