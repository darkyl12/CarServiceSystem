
using CarService.Application.Interfaces;
using CarService.Application.Services;
using CarService.Domain.Entities;
using CarService.Domain.Interfaces;
using CarService.Infrastructure.Data;
using CarService.Infrastructure.Data;
using CarService.Infrastructure.Repositories;
using CarService.Infrastructure.Services;
using CarService.Infrastructure.Servicetodo;
using CarService.Infrastructure.Servicetodo;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Security.Claims;
using System.Text;
using System.Threading.RateLimiting;

public partial class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // ==========================================
        // 1. Database Configuration
        // ==========================================

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection")));

        // ==========================================
        // 2. Identity Configuration
        // ==========================================

        builder.Services
            .AddIdentity<User, IdentityRole<Guid>>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        // ==========================================
        // 3. JWT Authentication
        // ==========================================

        builder.Services
            .AddAuthentication(options =>
            { 
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],

                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(
                            builder.Configuration["Jwt:Key"]!))
                };

                
            });
        // ==========================================
        // x. rateLimiting
        // ==========================================

        builder.Services.AddRateLimiter(options =>
        {
            options.AddPolicy("AiPolicy", httpContext =>
            {
                var userId =
                    httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                    ?? httpContext.User.FindFirst("sub")?.Value;

                var partitionKey = userId is not null
                    ? $"user:{userId}"
                    : $"ip:{httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown"}";

                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey,
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 4,
                        Window = TimeSpan.FromHours(2),
                        QueueLimit = 0,
                        AutoReplenishment = true
                    });
            });

            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        });

        // ==========================================
        // 4. Authorization
        // ==========================================

        builder.Services.AddAuthorization(options =>
        {
            options.FallbackPolicy = options.DefaultPolicy;
        });

        // ==========================================
        // 5. Application Services
        // ==========================================
        builder.Services.AddScoped<IUnitOfWork,UnitOfWork>();
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<ITokenService, TokenService>();
        builder.Services.AddScoped<IEmailService, EmailService>();
        builder.Services.AddScoped<IProfileService, ProfileService>();
        builder.Services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        builder.Services.AddScoped<ICarService, CarServiceFuntions>();
        builder.Services.AddScoped<IServiceShop, CarService.Application.Services.ServiceShop>();
        builder.Services.AddScoped<IAvailabilityService,AvailabilityService>();
        builder.Services.AddScoped<IReviewService,ReviewService>();
        builder.Services.AddScoped<IBookingService, BookingService>();
        builder.Services.AddScoped<IServiceRecordService,CarService.Application.Services.ServiceRecordService>();
        builder.Services.AddScoped<INotificationService,CarService.Application.Services.NotificationService>();
        builder.Services.AddScoped<IAiProvider,OpenAiProvider>();
        builder.Services.AddScoped<IAiDiagnosticService, AiDiagnosticService>();

        // ==========================================
        // 6. Controllers
        // ==========================================

        builder.Services.AddControllers();

        // ==========================================
        // 7. Swagger Configuration
        // ==========================================

        builder.Services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Enter your JWT token."
            });

            options.AddSecurityRequirement(document =>
                new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
        });

        // ==========================================
        // 8. Build Application
        // ==========================================
        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
        builder.Services.AddProblemDetails();

        var app = builder.Build();
        using (var scope = app.Services.CreateScope())
        {
            await RoleSeeder.SeedRolesAsync(scope.ServiceProvider);
        }

        // ==========================================
        // 9. Middleware Configuration
        // ==========================================

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseExceptionHandler();
        app.UseAuthentication();
        app.UseRateLimiter();
        app.UseAuthorization();

        // ==========================================
        // 10. Map Controllers
        // ==========================================

        app.MapControllers();

        app.Run();
    }
}