using Conference.Web.Components;
using Conference.Web.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

builder.Services.AddControllersWithViews();
builder.Services.AddRazorComponents();   // Blazor in static SSR, accanto a MVC
builder.Services.AddDbContext<ConferenceDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Conference")));
builder.Services.AddQuickGridEntityFrameworkAdapter();   // QuickGrid esegue le query EF Core in modo asincrono

// Session in memoria per "La mia agenda" (timeout di inattività di 20 minuti).
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

var app = builder.Build();

// Database SQLite creato e popolato con i dati di seed al primo avvio.
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<ConferenceDbContext>().Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found");
app.UseHttpsRedirection();
app.UseRouting();

app.UseSession();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// Le pagine @page: stessa pipeline, stesso routing dei controller.
app.MapRazorComponents<App>();

app.Run();
