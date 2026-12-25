using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using RecipeAuth.Data;
using RecipeAuth.Helpers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        // თუ cookie-ში მითითებული მომხმარებელი ბაზაში აღარ არსებობს (მაგ. ბაზა თავიდან შეიქმნა),
        // cookie უქმდება და მომხმარებელი Login-ზე გადადის
        options.Events.OnValidatePrincipal = async context =>
        {
            var userId = context.Principal?.GetUserId() ?? 0;
            var db = context.HttpContext.RequestServices.GetRequiredService<AppDbContext>();

            if (userId == 0 || !await db.Users.AnyAsync(u => u.Id == userId))
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
        };
    });

var app = builder.Build();

// ბაზა და ცხრილები ავტომატურად შეიქმნება პირველ გაშვებაზე
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    try
    {
        DbSeeder.Seed(db);
    }
    catch (Microsoft.Data.SqlClient.SqlException ex) when (ex.Number == 208)
    {
        throw new InvalidOperationException(
            "ბაზა უკვე არსებობს ძველი სტრუქტურით (Recipes ცხრილი არ არის). " +
            "წაშალე ბაზა (Visual Studio -> View -> SQL Server Object Explorer -> ბაზაზე მარჯვენა ღილაკი -> Delete) " +
            "და გაუშვი პროექტი თავიდან.", ex);
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
