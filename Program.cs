using Microsoft.EntityFrameworkCore;
using Voicila_Cristian_Lab2.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AddPageRoute("/Categories/Index", "Views/Categories/Index/{id:int?}");
    options.Conventions.AddPageRoute("/Publishers/Index", "PublisherPages/Index/{id:int?}");
    options.Conventions.AddPageRoute("/Books/Index", "");
    options.Conventions.AddPageRoute("/Books/Index", "/BookPages");
});
builder.Services.AddDbContext<Voicila_Cristian_Lab2Context>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("LabDatabase")
        ?? builder.Configuration.GetConnectionString("Voicila_Cristian_Lab2Context")));

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

if (args.Contains("--migrate"))
{
    using var scope = app.Services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<Voicila_Cristian_Lab2Context>().Database.MigrateAsync();
    return;
}

app.UseRouting();
app.UseAuthorization();
app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();
app.Run();

