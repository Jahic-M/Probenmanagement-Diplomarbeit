using Microsoft.EntityFrameworkCore;
using Probenmanagement.Data;

var builder = WebApplication.CreateBuilder(args);

// Datenbank
builder.Services.AddDbContext<ProbenContext>(options =>
    options.UseSqlite("Data Source=probenmanagement.db"));

// CORS (für React Frontend falls gewünscht)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Datenbank automatisch erstellen und Seed-Daten einfügen
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProbenContext>();
    db.Database.EnsureCreated();
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.MapControllers();

app.Run();

