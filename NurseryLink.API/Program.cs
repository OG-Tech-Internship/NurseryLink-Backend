using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NurseryLink.Application.Interfaces;
using NurseryLink.Application.Interfaces.Activity;
using NurseryLink.Application.Interfaces.Dashboard;
using NurseryLink.Application.Interfaces.Admin;
using NurseryLink.Application.Interfaces.Teacher;
using NurseryLink.Application.Interfaces.Student;
using NurseryLink.Application.Interfaces.Classes;
using NurseryLink.Application.Settings;
using NurseryLink.Domain.Constants;
using NurseryLink.Domain.Entities;
using NurseryLink.Infrastructure.Data;
using NurseryLink.Infrastructure.Services;
using NurseryLink.Infrastructure.Services.Admin;
using NurseryLink.Infrastructure.Services.Students;
using NurseryLink.Infrastructure.Services.Classes;

var builder = WebApplication.CreateBuilder(args);

// CORS - allow the React frontend (dev server) to call the API
const string FrontendCorsPolicy = "FrontendCorsPolicy";
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Enter: Bearer YOUR_TOKEN"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// DbContext
builder.Services.AddDbContext<NurseryLinkDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Identity
builder.Services.AddIdentity<Account, IdentityRole<int>>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<NurseryLinkDbContext>()
    .AddDefaultTokenProviders();

// JWT Settings
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>()!;

// JWT Authentication
builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret))
        };
    });

// Privilege-based authorization policies (one per Admin privilege)
builder.Services.AddAuthorization(options =>
{
    foreach (var privilege in PrivilegeNames.All)
    {
        options.AddPolicy(privilege, policy => policy.RequireClaim(PrivilegeNames.ClaimType, privilege));
    }
});

// Dependency Injection - Services
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IMealLogService, MealLogService>();
builder.Services.AddScoped<ITemperatureCheckService, TemperatureCheckService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<INotificationInboxService, NotificationInboxService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<ITeacherService, TeacherService>();
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<IClassService, ClassService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCors(FrontendCorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Seed Roles
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Account>>();
    var context = scope.ServiceProvider.GetRequiredService<NurseryLinkDbContext>();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

    // 1. Seed Roles
    string[] roles = { "Admin", "Teacher", "Parent" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole<int>(role));
        }
    }

    // 2. Seed Privileges
    var existingPrivilegeNames = await context.Privileges.Select(p => p.Name).ToListAsync();
    foreach (var privilegeName in PrivilegeNames.All.Except(existingPrivilegeNames))
    {
        context.Privileges.Add(new Privilege { Name = privilegeName });
    }
    await context.SaveChangesAsync();

    // 3. Seed Admin
    var adminExists = await context.Admins.AnyAsync();

    Account? defaultAdminAccount = null;

    if (!adminExists)
    {
        var adminSettings = config.GetSection("DefaultAdmin");
        var adminUserName = adminSettings["UserName"]!;

        var existingAccount = await userManager.FindByNameAsync(adminUserName);

        if (existingAccount == null)
        {
            var adminAccount = new Account
            {
                Name = adminSettings["Name"]!,
                UserName = adminUserName,
                Email = adminSettings["Email"]!,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(adminAccount, adminSettings["Password"]!);

            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminAccount, "Admin");

                context.Admins.Add(new Admin
                {
                    AccountId = adminAccount.Id,
                    CreatedByAdminId = null
                });

                await context.SaveChangesAsync();

                defaultAdminAccount = adminAccount;
            }
        }
    }

    // 4. The default Admin account always holds every privilege
    defaultAdminAccount ??= await context.Admins
        .Where(a => a.CreatedByAdminId == null)
        .OrderBy(a => a.AdminId)
        .Select(a => a.Account)
        .FirstOrDefaultAsync();

    if (defaultAdminAccount != null)
    {
        var heldPrivilegeIds = await context.AccountPrivileges
            .Where(ap => ap.AccountId == defaultAdminAccount.Id)
            .Select(ap => ap.PrivilegeId)
            .ToListAsync();

        var missingPrivileges = await context.Privileges
            .Where(p => !heldPrivilegeIds.Contains(p.PrivilegeId))
            .ToListAsync();

        foreach (var privilege in missingPrivileges)
        {
            context.AccountPrivileges.Add(new AccountPrivilege
            {
                AccountId = defaultAdminAccount.Id,
                PrivilegeId = privilege.PrivilegeId
            });
        }

        await context.SaveChangesAsync();
    }
}

app.Run();