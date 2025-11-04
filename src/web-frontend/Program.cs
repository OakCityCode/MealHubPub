using WebFrontend.Components;
using WebFrontend.Services;

using Serilog;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;
using Prometheus;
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

// get planner base url from config/env
var plannerBaseUrl =
    builder.Configuration["Services:Planner:BaseUrl"]
    ?? builder.Configuration["Services__Planner__BaseUrl"]
    ?? "http://localhost:5043"; // fallback for local dev

// register HttpClient using that base URL
builder.Services.AddHttpClient<IPlannerClient, PlannerClient>(client =>
{
    client.BaseAddress = new Uri(plannerBaseUrl);
});

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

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

var app = builder.Build();

app.UseRouting();

// Prometheus (prometheus-net) – exposes /metrics and standard HTTP metrics
app.UseHttpMetrics();
app.MapMetrics(); // GET /metrics

// keep your existing Swagger/health/etc. here

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
