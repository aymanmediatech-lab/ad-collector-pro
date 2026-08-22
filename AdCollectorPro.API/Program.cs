using System.Text.Json.Serialization;
using AdCollectorPro.API.Endpoints;
using AdCollectorPro.Application;
using AdCollectorPro.Infrastructure;
using AdCollectorPro.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

const string AngularDevCorsPolicy = "AngularDev";

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Serialize enums as strings (e.g. "Completed", not 2) -- keeps the public
// API contract self-documenting in Swagger and avoids every client needing
// its own numeric-code lookup table (project §17 -- no magic numbers).
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// CORS: only the Angular dev server origin, only in Development. A real
// deployment origin gets its own explicit policy when it exists -- never a
// wildcard (project §15).
builder.Services.AddCors(options =>
{
    options.AddPolicy(AngularDevCorsPolicy, policy =>
        policy.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// RFC 7807 ProblemDetails for unhandled exceptions and validation failures
// (project §7/§15 — never expose internal exceptions to callers).
builder.Services.AddProblemDetails();

// Application/Infrastructure composition (scoring service + options,
// DbContext, repositories, IAdDataProvider). Keeps this file thin per
// project §7.
builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseCors(AngularDevCorsPolicy);

    // Dev convenience only: apply pending EF Core migrations on startup so
    // the search pipeline is immediately testable end-to-end in Swagger.
    // Production deployments apply migrations explicitly (project §23).
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
}

app.UseHttpsRedirection();

app.MapSearchEndpoints();
app.MapAdEndpoints();

app.Run();
