using Microsoft.EntityFrameworkCore;
using HealthChecks.NpgSql;

using Serilog;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;
using Prometheus;

using RecipesApi.Domain;
using RecipesApi.Persistence;

using MealHub.Contracts.Recipes;
using RecipesApi.Api.Mappers;
using Serilog.Enrichers;

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .Enrich.WithEnvironmentName()
    .Enrich.WithProcessId()
    .Enrich.WithThreadId()
    .Enrich.With<ActivityIdEnricher>() // <-- adds TraceId/SpanId if Activity current
    .WriteTo.Console(new Serilog.Formatting.Json.JsonFormatter())
    .CreateLogger();

// Npgsql DB spans
AppContext.SetSwitch("Npgsql.EnableActivitySource", true);

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .Enrich.With<ActivityIdEnricher>() // <-- adds TraceId/SpanId if Activity current
    .WriteTo.Console(new Serilog.Formatting.Json.JsonFormatter()));

builder.Services.AddCors(options =>
{
    options.AddPolicy("DevCors", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// -------------------------------
//  Service registration
// -------------------------------

// Adds endpoint metadata for Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var configuration = builder.Configuration;

var recipesConnString =
    configuration.GetConnectionString("RecipesDb")
    ?? configuration["ConnectionStrings:RecipesDb"]
    ?? configuration["ConnectionStrings__RecipesDb"]
    ?? throw new Exception("RecipesDb connection string not configured");

// Register EF Core DbContext for PostgreSQL
builder.Services.AddDbContext<RecipesDbContext>(options =>
    options.UseNpgsql(recipesConnString));

// after builder is created
builder.Services.AddHealthChecks()
    .AddNpgSql( // readiness: checks DB connectivity
        connectionString: builder.Configuration.GetConnectionString("RecipesDb")!,
        name: "postgres",
        tags: ["ready"]);

var serviceName = "planner-api"; // change per app
var resource = ResourceBuilder.CreateDefault().AddService(serviceName);

builder.Services.AddOpenTelemetry()
    .ConfigureResource(rb => rb.AddService(serviceName))
    .WithTracing(t => t
        .SetResourceBuilder(resource)
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddSource("Npgsql") // DB spans via Npgsql ActivitySource
        .AddOtlpExporter(o =>
        {
            o.Endpoint = new Uri(
                builder.Configuration["OTEL__EXPORTER__OTLP__ENDPOINT"]
                ?? "http://otel-collector:4317");
            o.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
        }))
    .WithMetrics(m => m
        .SetResourceBuilder(resource)
        .AddAspNetCoreInstrumentation()
        .AddHttpClientInstrumentation()
        .AddRuntimeInstrumentation()); // <-- stays here, metrics only

// -------------------------------
//  Build the app and configure middleware
// -------------------------------
var app = builder.Build();

app.UseRouting();

// Prometheus (prometheus-net) – exposes /metrics and standard HTTP metrics
app.UseHttpMetrics();
app.MapMetrics(); // GET /metrics

// keep your existing Swagger/health/etc. here


// Liveness: process is up
app.MapHealthChecks("/health/live");

// Readiness: all deps up (DB)
app.MapHealthChecks("/health/ready");

// Ensure DB is migrated/created on startup (dev convenience)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RecipesDbContext>();
    db.Database.Migrate();
}

// Swagger / OpenAPI only in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("DevCors");

// Optional root route for quick health check
app.MapGet("/", () => "Recipes API is running");

// -------------------------------
//  Recipes endpoints
// -------------------------------

var recipes = app.MapGroup("/recipes");

// Create new recipe
recipes.MapPost("/", async (CreateRecipeRequest req, RecipesDbContext db, CancellationToken ct) =>
{
    var entity = new Recipe
    {
        Name = req.Name,
        Tags = req.Tags?.ToArray() ?? [],
        Ingredients = [.. req.Ingredients.Select(i => new Ingredient
        {
            Name = i.Name,
            Quantity = i.Quantity,
            Unit = i.Unit
        })]
    };

    db.Recipes.Add(entity);
    await db.SaveChangesAsync(ct);

    return Results.Created($"/recipes/{entity.Id}", RecipeMappers.ToResponse(entity));
});

// List all recipes
recipes.MapGet("/", async (RecipesDbContext db, CancellationToken ct) =>
{
    var list = await db.Recipes
        .Include(r => r.Ingredients)
        .OrderBy(r => r.Name)
        .ToListAsync(ct);

    return Results.Ok(list.Select(RecipeMappers.ToResponse));
});

// Get a single recipe by Id
recipes.MapGet("/{id:guid}", async (Guid id, RecipesDbContext db, CancellationToken ct) =>
{
    var recipe = await db.Recipes
        .Include(r => r.Ingredients)
        .FirstOrDefaultAsync(r => r.Id == id, ct);

    return recipe is null
        ? Results.NotFound()
        : Results.Ok(RecipeMappers.ToResponse(recipe));
});

// -------------------------------
//  Run the app
// -------------------------------
app.Run();
