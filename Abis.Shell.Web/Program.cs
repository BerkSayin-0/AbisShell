using Abis.Shell.Data;
using Abis.Shell.Data.Interfaces;
using Abis.Shell.Data.Repositories;
using Abis.Shell.DbSetup;
using Abis.Shell.Web.Helpers;
using Abis.Shell.Web.Helpers.Interfaces;
using Abis.Shell.Web.Middleware;
using Abis.Shell.Web.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Repositories & Services
builder.Services.AddScoped<ICountryRepository, CountryRepository>();
builder.Services.AddScoped<IUniversityRepository, UniversityRepository>();
builder.Services.AddScoped<ITenantRepository, TenantRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserResetTokenRepository, UserResetTokenRepository>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddScoped<IUniversityJobRepository, UniversityJobRepository>();
builder.Services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

// MVC + Razor + FluentValidation (ESKÝ API)
builder.Services
    .AddControllersWithViews(options =>
    {
        // Non-nullable referans tipler için otomatik [Required] üretimini kapat
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    })
    .AddFluentValidation(fv =>
    {
        // Bu assembly’deki TÜM validator’larý kaydet
        fv.RegisterValidatorsFromAssemblyContaining<RegisterViewModelValidator>();
        // FluentValidation çalýþtýktan sonra MVC’nin varsayýlan doðrulamasýný KOÞTURMA
        fv.RunDefaultMvcValidationAfterFluentValidationExecutes = false;
    })
    .AddRazorRuntimeCompilation();

// DbContext
builder.Services.AddDbContext<AbisDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var token = context.Request.Cookies["AbisShell.AuthToken"];
            if (!string.IsNullOrEmpty(token)) context.Token = token;
            return Task.CompletedTask;
        }
    };
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),
        RoleClaimType = ClaimTypes.Role
    };
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// (Opsiyonel) TR yerelleþtirme
var loc = new RequestLocalizationOptions()
    .SetDefaultCulture("tr-TR")
    .AddSupportedCultures("tr-TR")
    .AddSupportedUICultures("tr-TR");
app.UseRequestLocalization(loc);

// Seed
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AbisDbContext>();
    DbSeeder.SeedCountriesAndUniversities(context);
    DbSeeder.SeedAdminUser(context);
}

// Middleware
app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseMiddleware<JwtCookieAuthenticationMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

// Routes
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
