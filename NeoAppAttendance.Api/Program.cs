using Microsoft.EntityFrameworkCore;
using NeoAppAttendance.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// Register SQL Server database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => new
{
    Application = "Neo App Attendance API",
    Status = "Running"
});

app.Run();
