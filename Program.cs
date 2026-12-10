using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using JournalSys.Data;
using JournalSys.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages(options =>
{   
    options.Conventions.AuthorizeFolder("/Lege", "KunLege");
    options.Conventions.AuthorizeFolder("/Receptionist", "KunSekretaer");
    options.Conventions.AuthorizeFolder("/Admin", "KunAdmin");
    options.Conventions.AllowAnonymousToPage("/Login");
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Klinikk", p => p.RequireRole("Lege", "Sekretaer", "Admin"));
    options.AddPolicy("KunAdmin", p => p.RequireRole("Admin"));
    options.AddPolicy("KunLege", p => p.RequireRole("Lege", "Admin"));
    options.AddPolicy("KunSekretaer", p => p.RequireRole("Sekretaer", "Admin"));
});

builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/Index";

        static bool ErApi(PathString path) =>
            path.StartsWithSegments("/patients") ||
            path.StartsWithSegments("/doctors") ||
            path.StartsWithSegments("/appointments") ||
            path.StartsWithSegments("/labtests") ||
            path.StartsWithSegments("/labtesttypes") ||
            path.StartsWithSegments("/notes") ||
            path.StartsWithSegments("/history") ||
            path.StartsWithSegments("/assignments") ||
            path.StartsWithSegments("/submissions") ||
            path.StartsWithSegments("/users");

        options.Events.OnRedirectToLogin = context =>
        {
                if(ErApi(context.Request.Path))
                {
                context.Response.StatusCode = 401;
                return Task.CompletedTask;
                }
            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
        
        options.Events.OnRedirectToAccessDenied = context =>
        {
            if (ErApi(context.Request.Path))
            {
                context.Response.StatusCode = 403;
                return Task.CompletedTask;
            }
            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
    });
    

builder.Services.AddControllers();

var dbSti = builder.Configuration["JOURNAL_DB_PATH"] ?? "journal.db";

builder.Services.AddDbContext<JournalDbContext>(options =>
    options.UseSqlite($"Data Source={dbSti}"));

builder.Services.AddScoped<JournalSys.Services.HistoryService>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<JournalSys.Services.PatientAccess>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<JournalDbContext>();
    db.Database.EnsureCreated();

    if (!db.LabTestTypes.Any())
    {
        db.LabTestTypes.AddRange(
            new JournalSys.Models.LabTestType { Navn = "Blodprøve", Beskrivelse = "Generell blodprøve" },
            new JournalSys.Models.LabTestType { Navn = "Urinprøve", Beskrivelse = "Urinanalyse" },
            new JournalSys.Models.LabTestType { Navn = "EKG", Beskrivelse = "Hjerterytme" }
        );
        db.SaveChanges();
    }

    if (!db.Users.Any())
    {
        var hasher = new PasswordHasher<User>();

        void LagBruker(string navn, string passord, string rolle)
        {
            var u = new User { Brukernavn = navn, Rolle = rolle };
            u.PassordHash = hasher.HashPassword(u, passord);
            db.Users.Add(u);
        }

        if (app.Environment.IsDevelopment())
        {
            LagBruker("admin", "Admin1234!", "Admin");
            LagBruker("lege", "Lege1234!", "Lege");
            LagBruker("Sekretaer", "Sekr1234!", "Sekretaer");
        }
        else
        {
            var adminPassord = Environment.GetEnvironmentVariable("PASSORD");
            if (!string.IsNullOrEmpty(adminPassord))
            {
                LagBruker("admin", adminPassord, "Admin");
            }
        }

        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
    .WithStaticAssets();

app.MapControllers();

app.Run();