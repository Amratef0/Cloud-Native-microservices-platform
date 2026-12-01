using Microsoft.EntityFrameworkCore;
using PaymentService.Data;
using PaymentService.Services;
using Prometheus;

var builder = WebApplication.CreateBuilder(args);

// Configure port 5003 binding
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(5003);
});

// Configure Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database configuration (Isolated DB)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=payments.db";
builder.Services.AddDbContext<PaymentDbContext>(options =>
    options.UseSqlite(connectionString));

// Register domain processor
builder.Services.AddScoped<IPaymentProcessor, MockPaymentProcessor>();

// CORS for cross-service / gateway access
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

var requests = Metrics.CreateCounter("http_requests_total", "Total HTTP requests",
    new CounterConfiguration { LabelNames = new[] { "method", "route", "status_code" } });
var duration = Metrics.CreateHistogram("http_request_duration_seconds", "HTTP request duration in seconds",
    new HistogramConfiguration { LabelNames = new[] { "method", "route", "status_code" } });

app.Use(async (ctx, next) =>
{
    var sw = System.Diagnostics.Stopwatch.StartNew();
    await next();
    sw.Stop();
    var route = (ctx.GetEndpoint() as RouteEndpoint)?.RoutePattern.RawText ?? ctx.Request.Path.Value ?? "";
    var labels = new[] { ctx.Request.Method, route, ctx.Response.StatusCode.ToString() };
    requests.WithLabels(labels).Inc();
    duration.WithLabels(labels).Observe(sw.Elapsed.TotalSeconds);
});

// Auto-migrate database schema on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PaymentDbContext>();
    db.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthorization();

// Health check endpoint for container probes
app.MapGet("/health", () => Results.Ok(new
{
    status = "healthy",
    service = "payment-service",
    port = 5003
}));

app.MapMetrics();
app.MapControllers();

app.Run();
