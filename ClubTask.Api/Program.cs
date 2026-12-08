using ClubTask.Application;
using ClubTask.Infrastructure;
using ClubTask.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Serilog;
using ClubTask.Api.Authentication;
using ClubTask.Application.Abstractions.Security;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog((_, logger) =>
    logger.ReadFrom.Configuration(builder.Configuration));

var connectionString = builder.Configuration.GetConnectionString("ClubTask");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Configure the ConnectionStrings:ClubTask setting.");
}

var applyMigrationsOnStartup =
    builder.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup");

var seedDemoData =
    builder.Environment.IsDevelopment() &&
    builder.Configuration.GetValue<bool>("Database:SeedDemoData");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentAccount, HttpCurrentAccount>();

var app = builder.Build();

if (applyMigrationsOnStartup)
{
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    app.Logger.LogInformation("Applying ClubTask database migrations.");

    await db.Database.MigrateAsync();

    app.Logger.LogInformation(
        "ClubTask database initialization completed. Demo seeding enabled: {SeedDemoData}",
        seedDemoData);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();

app.MapControllers();

await app.RunAsync();