using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StreamLicenseManager.Data;
using StreamLicenseManager.Models;
using StreamLicenseManager.Services;
using System;
using System.ComponentModel;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// --- DB Context ---
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// --- Identity ---
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.MaxFailedAccessAttempts = 5;
});

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
});

// --- JWT ---
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings["Secret"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
})
.AddCookie()
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
    };
});

// --- DI Services ---
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IEmailSender, EmailSender>();
builder.Services.AddScoped<ILicenseGeneration, LicenseGeneration>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IProductService, ProductService>();

// --- MVC ---
builder.Services.AddControllersWithViews();

var app = builder.Build();

// --- Error Handling ---
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
else
{
    app.UseDeveloperExceptionPage();
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
//Minimal Api 

app.MapGet("/license/{key}", async (string key, ApplicationDbContext db) =>
{
    var license = await db.StreamsLicenseRecord.FirstOrDefaultAsync(l => l.LicenseKey == key);

    if (license == null)
        return Results.NotFound("Invalid license key.");

    if (!File.Exists(license.LicenseFilePath))
        return Results.Problem("License file not found on server.");

    var fileBytes = await File.ReadAllBytesAsync(license.LicenseFilePath);
    var base64File = Convert.ToBase64String(fileBytes);
    var fileName = Path.GetFileName(license.LicenseFilePath);

    var result = new
    {
        LicenseKey = license.LicenseKey,
        AllowedUsers = license.NumberOfUsers,
        AllowedAdmins = license.NumberOfAdmins,
        ExpirationDate = license.LicenseExpirationDate,
        LicenseFileName = fileName,
        LicenseFileContentBase64 = base64File
    };

    return Results.Ok(result);
});

app.MapPost("/api/licenseupload/{licenseId}", async (string licenseId, ApplicationDbContext context) =>
{
    var streamsLicense = await context.StreamsLicenseRecord.Where(f => f.LicenseKey == licenseId).FirstOrDefaultAsync();

    if (streamsLicense == null)
    {
        return Results.NotFound("License not found.");
    }

    var fileName = Path.GetFileName(streamsLicense.LicenseFile);

    // توليف المسار الصحيح الذي يحتوي على الملف
    var licensePath = streamsLicense.LicenseFilePath;

    if (!File.Exists(licensePath))
    {
        return Results.Problem($"License file not found on disk at path: {licensePath}");
    }
    //var licensePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "licenses", streamsLicense.LicenseFile);

    //if (!File.Exists(licensePath))
    //{
    //    return Results.Problem($"License file not found on disk at path: {licensePath}");
    //}


    try
    {
        var licenseText = await File.ReadAllTextAsync(licensePath);
        var json = JsonSerializer.Deserialize<Dictionary<string, string>>(licenseText);

        if (json == null || !json.ContainsKey("LicenseData"))
        {
            return Results.Problem("Invalid license file format.");
        }

        var encrypted = json["LicenseData"];
        var license = EncryptionHelper.Decrypt<LicenseInfo>(encrypted);
     
        return Results.Ok(license);
    }
    catch (Exception ex)
    {
        return Results.Problem($"Error reading license: {ex.Message}");
    }
});



app.Run();
