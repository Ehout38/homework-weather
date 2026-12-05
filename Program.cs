var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews().AddRazorOptions(options =>
{
    options.ViewLocationFormats.Clear();
    options.ViewLocationFormats.Add("/{0}.cshtml");
});
var app = builder.Build();
app.UseExceptionHandler("/Home/Error");
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
