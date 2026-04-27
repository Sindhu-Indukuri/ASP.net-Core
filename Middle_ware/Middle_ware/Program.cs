using Middle_ware.Middle;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseMiddleware<LoggingMiddleware>();
app.UseMiddleware<AuthMiddleware>();

app.MapGet("/", () => " Public Home Page");

app.MapGet("/secure", () => " Welcome Admin! Secure Page");

app.Run();