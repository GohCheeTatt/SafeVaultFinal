var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Set webform.html as default
app.UseDefaultFiles(new DefaultFilesOptions
{
    DefaultFileNames = new List<string> { "webform.html" }
});
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// Optional: Keep your controller routes for API calls
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Submit}/{action=Index}/{id?}");

app.Run();
