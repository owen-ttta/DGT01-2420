using System.Text;
using InventoryApi.Data;
using InventoryApi.Models;
using InventoryApi.Services;
using InventoryApi.Storage;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// ช่วยให้คำสั่ง dotnet ef migrations / database update อ่านค่าจาก appsettings.Development.json และ user-secrets ได้เสมอ
if (EF.IsDesignTime)
{
    builder.Configuration
        .AddJsonFile("appsettings.Development.json", optional: true)
        .AddUserSecrets<Program>(optional: true)
        .AddEnvironmentVariables();
}

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Missing ConnectionStrings:DefaultConnection.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
builder.Services.AddScoped<JwtTokenService>();

builder.Services.AddScoped<IFileStorage, LocalFileStorage>();
builder.Services.AddScoped<AttachmentService>();

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Missing Jwt:Key configuration.");
var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("Missing Jwt:Issuer configuration.");
var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("Missing Jwt:Audience configuration.");

// ใช้ JwtBearerDefaults.AuthenticationScheme เป็น DefaultScheme ครอบคลุมทั้ง Authenticate, Challenge (401) และ Forbid (403)
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // ปิดการแปลงชื่อ claim อัตโนมัติ เพื่อให้ User.FindFirstValue("sub") และ role อ่านได้ตรงตัว
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            NameClaimType = "unique_name",
            RoleClaimType = "role",
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ManageInventory", policy =>
        policy.RequireRole("Admin", "Staff"));
});

var app = builder.Build();

if (!EF.IsDesignTime)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<AppUser>>();
    await db.Database.MigrateAsync();
    await DbInitializer.SeedAsync(db, hasher);
}

// ลำดับ Middleware สำคัญมาก: Authentication ต้องมาก่อน Authorization เสมอ
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.Run();
