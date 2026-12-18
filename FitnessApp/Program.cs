using DAL.Models;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;

// Priprema konfiguracije aplikacije.
var builder = WebApplication.CreateBuilder(args);

// Registracija servisa za rad kontrolera.
builder.Services.AddControllers();

// Registracija DbContexta i konfiguracija veze sa SQL Serverom.
builder.Services.AddDbContext<ExerciseManagerContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConn")));

// Registracija repozitorija - jedna instanca po HTTP zahtjevu.
builder.Services.AddScoped<IExerciseRepository, EfExerciseRepository>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
