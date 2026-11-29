    using Microsoft.AspNetCore.Mvc.RazorPages;
    using Microsoft.EntityFrameworkCore;
using MusicLibrary.Persistence;
    var builder = WebApplication.CreateBuilder(args);
    builder.Services.AddRazorPages();
    builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(ProgramHelpers.ResolveConnectionString(builder.Configuration)));
    var app = builder.Build();
    if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Error"); app.UseHsts(); }
    app.UseStaticFiles();
    app.UseRouting();
    app.MapRazorPages();
    await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await MusicLibrary.Persistence.MusicDataSeeder.SeedAsync(db);
}
    var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
    app.Urls.Add($"http://0.0.0.0:{port}");
    app.Run();
