using Microsoft.EntityFrameworkCore;

using Serilog;
using Serilog.Enrichers;

using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;

using Prometheus;

using PlannerApi.Infrastructure.Recipes;
using PlannerApi.Domain;
using PlannerApi.Persistence;
using PlannerApi.Utils;
using PlannerApi.Api.Mappers;

using MealHub.Contracts.Planner;
using MealHub.Contracts.Shared;
using MealHub.Contracts.Recipes;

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
            .AllowAnyOrigin()   // allow any site to call us (fine for dev)
            .AllowAnyMethod()   // GET, POST, etc.
            .AllowAnyHeader();  // custom headers like Content-Type
    });
});

// -------------------------------
//  Service registration
// -------------------------------

// Adds endpoint metadata for Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var configuration = builder.Configuration;

// 1. Planner DB connection string
// We try multiple keys so it works in both local dev and docker.
var plannerConnString =
    configuration.GetConnectionString("PlannerDb")
    ?? configuration["ConnectionStrings:PlannerDb"]
    ?? configuration["ConnectionStrings__PlannerDb"]
    ?? throw new Exception("PlannerDb connection string not configured");

// 2. Recipes service base URL
var recipesBaseUrl =
    configuration["Services:Recipes:BaseUrl"]
    ?? configuration["Services__Recipes__BaseUrl"]
    ?? throw new Exception("Recipes service URL not configured");

// Register EF Core DbContext for PostgreSQL
builder.Services.AddDbContext<PlannerDbContext>(options =>
    options.UseNpgsql(plannerConnString));

builder.Services.AddHttpClient<IRecipesClient, RecipesClient>(client =>
{
    client.BaseAddress = new Uri(recipesBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
});

// after builder is created
builder.Services.AddHealthChecks()
    .AddNpgSql( // readiness: checks DB connectivity
        connectionString: builder.Configuration.GetConnectionString("PlannerDb")!,
        name: "postgres",
        tags: new[] { "ready" });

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
    var db = scope.ServiceProvider.GetRequiredService<PlannerDbContext>();
    db.Database.Migrate();
}

// Swagger / OpenAPI only in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("DevCors");

var plans = app.MapGroup("/plans");

// POST /plans    body: { "weekOf": "2025-10-27" }
plans.MapPost("/", async (SetMealsRequest req, PlannerDbContext db, CancellationToken ct) =>
{
    // 1. Parse weekOf from request (string -> DateOnly)
    if (!DateOnly.TryParse(req.WeekOf, out var weekDate))
    {
        return Results.BadRequest("Invalid weekOf format. Expected yyyy-MM-dd.");
    }

    // If you normalize to Monday or similar, do it here. Otherwise just use the parsed date.
    var normalizedWeek = weekDate; 

    // 2. Try to load an existing plan for that week (including Meals)
    var existing = await db.WeeklyPlans
        .Include(p => p.Meals)
        .FirstOrDefaultAsync(p => p.WeekOf == normalizedWeek, ct);

    var isNew = false;
    WeeklyPlan plan;

    if (existing is null)
    {
        // 3a. Create new plan
        plan = new WeeklyPlan
        {
            Id = Guid.NewGuid(),
            WeekOf = normalizedWeek,
            Meals = new List<PlannedMeal>()
        };
        db.WeeklyPlans.Add(plan);
        isNew = true;
    }
    else
    {
        // 3b. Reuse existing plan
        plan = existing;
        // Clear existing meals so we fully replace them
        plan.Meals.Clear();
    }

    // 4. Copy meals from request body into the plan
    //    (this is the part that wasn't actually happening in your current code)
    if (req.Meals != null)
    {
        foreach (var m in req.Meals)
        {
            // Convert incoming "slot" to your domain enum
            // Case A: if m.Slot is already MealSlot, just use m.Slot
            // Case B: if m.Slot is int, cast it: (MealSlot)m.Slot
            // Case C: if m.Slot is string, parse it

            var slotEnum = m.Slot is MealSlot mealSlotEnum
                ? mealSlotEnum
                : (MealSlot)m.Slot; // <- adjust this line to match your actual type

            plan.Meals.Add(new PlannedMeal
            {
                Day = m.Day,
                Slot = slotEnum,
                RecipeId = m.RecipeId,
                Notes = m.Notes ?? string.Empty
                // WeeklyPlanId will be handled by EF because we're adding to plan.Meals
            });
        }
    }

    // optional: if you store "Notes" at the plan level and req has it
    // plan.Notes = req.Notes;

    // 5. Save
    await db.SaveChangesAsync(ct);

    // 6. Reload with meals to ensure we return the fresh state
    var saved = await db.WeeklyPlans
        .Include(p => p.Meals)
        .FirstAsync(p => p.Id == plan.Id, ct);

    // 7. Map domain -> contract
    var responseDto = saved.ToResponse(); // <- your PlanMappers extension

    // 8. Return correct status code
    if (isNew)
    {
        // 201 with Location header
        return Results.Created($"/plans/{saved.Id}", responseDto);
    }
    else
    {
        // 200
        return Results.Ok(responseDto);
    }
})
.WithSummary("Create or replace a weekly plan (idempotent by weekOf).")
.Produces<PlanResponse>(201)
.Produces<PlanResponse>(200)
.Produces(400);

// GET /plans/{id}
plans.MapGet("/{id:guid}", async (Guid id, PlannerDbContext db, CancellationToken ct) =>
{
    var plan = await db.WeeklyPlans
        .Include(p => p.Meals)
        .FirstOrDefaultAsync(p => p.Id == id, ct);

    return plan is null
        ? Results.NotFound()
        : Results.Ok(PlanMappers.ToResponse(plan));
})
.WithSummary("Get a plan by id")
.Produces<PlanResponse>(200)
.Produces(404);

plans.MapGet("/weekof", async (string? weekOf, PlannerDbContext db, CancellationToken ct) =>
{
    if (string.IsNullOrWhiteSpace(weekOf))
        return Results.BadRequest("weekOf query parameter is required (yyyy-MM-dd)");

    if (!DateHelpers.TryParseIsoDate(weekOf, out var week))
        return Results.BadRequest("weekOf must be yyyy-MM-dd");

    var normalized = DateHelpers.NormalizeToMonday(week);

    var plan = await db.WeeklyPlans
        .Include(p => p.Meals)
        .FirstOrDefaultAsync(p => p.WeekOf == normalized, ct);

    return plan is null
        ? Results.NotFound()
        : Results.Ok(PlanMappers.ToResponse(plan));
})
.WithSummary("Get a plan by week start (yyyy-MM-dd)")
.Produces<PlanResponse>(200)
.Produces(400)
.Produces(404);

plans.MapPut("/{id:guid}/meals", async (Guid id, SetMealsRequest req, PlannerDbContext db, CancellationToken ct) =>
{
    var plan = await db.WeeklyPlans
        .Include(p => p.Meals)
        .FirstOrDefaultAsync(p => p.Id == id, ct);

    if (plan is null) return Results.NotFound();

    // basic validation
    foreach (var m in req.Meals)
    {
        if (m.Day < 0 || m.Day > 6)
            return Results.BadRequest("Day must be 0..6");
        if (!Enum.IsDefined(typeof(MealSlot), m.Slot))
            return Results.BadRequest("Slot must be one of Breakfast|Lunch|Dinner|Snack");
        if (m.RecipeId == Guid.Empty)
            return Results.BadRequest("RecipeId must be a non-empty GUID");
    }

    // Replace strategy: clear then add new
    plan.Meals.Clear();
    foreach (var m in req.Meals)
    {
        plan.Meals.Add(new PlannedMeal
        {
            Day = m.Day,
            Slot = m.Slot,
            RecipeId = m.RecipeId,
            Notes = m.Notes
        });
    }

    await db.SaveChangesAsync(ct);

    // reload and return
    var updated = await db.WeeklyPlans.Include(p => p.Meals).FirstAsync(p => p.Id == id, ct);
    //return Results.Ok(PlanResponse.FromEntity(updated));
     return Results.Ok(PlanMappers.ToResponse(updated));
})
.WithSummary("Replace all meals for a plan")
.Produces<PlanResponse>(200)
.Produces(400)
.Produces(404);

plans.MapGet("/{id:guid}/recipes", async (
    Guid id,
    PlannerDbContext db,
    IRecipesClient recipesClient,
    CancellationToken ct) =>
{
    // 1. Load the plan including meals
    var plan = await db.WeeklyPlans
        .Include(p => p.Meals)
        .FirstOrDefaultAsync(p => p.Id == id, ct);

    if (plan is null)
    {
        return Results.NotFound();
    }

    // 2. Collect distinct recipe IDs from the plan
    var recipeIds = plan.Meals
        .Select(m => m.RecipeId)
        .Where(g => g != Guid.Empty)
        .Distinct()
        .ToList();

    if (recipeIds.Count == 0)
    {
        // No recipes in this plan (maybe it's a brand new empty plan)
        return Results.Ok(Array.Empty<RecipeResponse>());
    }

    // 3. Ask recipes-api for each one
    var map = await recipesClient.GetRecipesAsync(recipeIds, ct);

    // 4. Return them in a predictable order (by Name, then by Id)
    var ordered = map.Values
        .OrderBy(r => r.Name)
        .ThenBy(r => r.Id)
        .ToList();

    return Results.Ok(ordered);
})
.WithSummary("Get full recipe details for all recipes referenced by this plan")
.Produces<IEnumerable<RecipeResponse>>(200)
.Produces(404);

plans.MapGet("/", async (
    PlannerDbContext db,
    CancellationToken ct
) =>
{
    // Pull recent plans, newest first.
    // You can tweak the order and Take() to taste.
    var plans = await db.WeeklyPlans
        .OrderByDescending(p => p.WeekOf)
        .Select(p => new WeeklyPlanDto
        {
            Id = p.Id,
            WeekOf = p.WeekOf,
            Meals = p.Meals
                .Select(m => new MealDto
                {
                    RecipeId = m.RecipeId,
                    Day = (int)m.Day,   // if Day is an enum, cast to int
                    Slot = m.Slot, // if Slot is an enum, cast to int
                    Notes = m.Notes ?? string.Empty
                })
                .ToList()
        })
        .ToListAsync(ct);

    return Results.Ok(plans);
});

// -------------------------------
//  Run the app
// -------------------------------
app.Run();
