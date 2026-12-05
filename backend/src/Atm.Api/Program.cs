using System.Text.Json.Serialization;
using Atm.Api.Data;
using Atm.Api.Errors;
using Atm.Api.Services;
using Microsoft.EntityFrameworkCore;

const string FrontendCorsPolicy = "Frontend";

var builder = WebApplication.CreateBuilder(args);

// Persistence and application services
var connectionString = builder.Configuration.GetConnectionString("Atm")
    ?? throw new InvalidOperationException("Connection string 'Atm' is not configured.");

builder.Services.AddDbContext<AtmDbContext>(options => options.UseMySQL(connectionString));
builder.Services.AddScoped<IAccountService, AccountService>();

// HTTP API
builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddOpenApi();

// The OpenAPI generator reads these (not the MVC ones above), so enums are documented as strings too.
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Only the configured frontend origin(s) can call the API from a browser.
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options =>
    options.AddPolicy(FrontendCorsPolicy, policy =>
        policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    // Convenience for local development only. In production, migrations would run
    // as a separate deployment step (SQL script or migration bundle).
    using (var scope = app.Services.CreateScope())
    {
        scope.ServiceProvider.GetRequiredService<AtmDbContext>().Database.Migrate();
    }

    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "ATM API"));
}

app.UseCors(FrontendCorsPolicy);

app.MapControllers();

app.Run();
