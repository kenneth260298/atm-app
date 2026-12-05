using Atm.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Atm")
    ?? throw new InvalidOperationException("Connection string 'Atm' is not configured.");

builder.Services.AddDbContext<AtmDbContext>(options => options.UseMySQL(connectionString));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Convenience for local development only. In production, migrations would run
    // as a separate deployment step (SQL script or migration bundle).
    using (var scope = app.Services.CreateScope())
    {
        scope.ServiceProvider.GetRequiredService<AtmDbContext>().Database.Migrate();
    }

    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
