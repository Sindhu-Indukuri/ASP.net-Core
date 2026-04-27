var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

//  attribute routing
//app.MapControllers();
// ✅ Custom route
app.MapControllerRoute(
    name: "shop",
    pattern: "shop/{action}/{id?}",
    defaults: new { controller = "Product" }
);

// ✅ Default route (keep this)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

app.Run();