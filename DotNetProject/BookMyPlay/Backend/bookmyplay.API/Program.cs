using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.FileProviders;
using Microsoft.EntityFrameworkCore;
using BookMyPlay.API.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using bookmyplay.API.Interfaces;
using bookmyplay.API.Repositories;
using bookmyplay.API.Helpers;
using bookmyplay.API.Services;
using bookmyplay.API.Models;
using bookmyplay.API.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Read connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");
}

// Register ApplicationDbContext with Pomelo MySQL provider using the default connection string
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString),
    mysqlOptions => mysqlOptions.EnableRetryOnFailure()));

// Register CORS policy to support the React frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactFrontend", policy =>
    {
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() 
            ?? new[] { "http://localhost:3000", "http://13.205.249.172", "http://13.205.249.172:3000" };
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// Register repositories in dependency injection
builder.Services.AddScoped(typeof(IRepository<>), typeof(RepositoryBase<>));
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IVenueRepository, VenueRepository>();
builder.Services.AddScoped<IBookingRepository, BookingRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ICouponRepository, CouponRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<ISlotRepository, SlotRepository>();
builder.Services.AddScoped<ISportCategoryRequestRepository, SportCategoryRequestRepository>();
builder.Services.AddScoped<ISubscriptionPlanRepository, SubscriptionPlanRepository>();
builder.Services.AddScoped<IVendorSubscriptionRepository, VendorSubscriptionRepository>();
builder.Services.AddScoped<IAboutSettingsRepository, AboutSettingsRepository>();
builder.Services.AddScoped<IContactSettingsRepository, ContactSettingsRepository>();

// Register helper services
builder.Services.AddSingleton<IPasswordEncoder, BCryptPasswordEncoder>();
builder.Services.AddHttpClient();

// Register JWT Service
builder.Services.AddScoped<IJwtService, JwtService>();

// Register JWT authentication scheme in ASP.NET Core
var jwtSettings = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSettings.GetValue<string>("Key") ?? "SuperSecretKeyForBookMyPlayASPNetCoreAPIAuthTokenServiceSecured2026!";
var key = Encoding.UTF8.GetBytes(secretKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // set to true in production
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.GetValue<string>("Issuer") ?? "bookmyplay-api",
        ValidateAudience = true,
        ValidAudience = jwtSettings.GetValue<string>("Audience") ?? "bookmyplay-app",
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// Register application services
builder.Services.AddScoped<IAIService, AIService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<ISlotService, SlotService>();
builder.Services.AddScoped<ISportCategoryRequestService, SportCategoryRequestService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IVendorService, VendorService>();
builder.Services.AddScoped<IVenueService, VenueService>();

// Register background task hosted service
builder.Services.AddHostedService<SubscriptionScheduler>();

// Add controllers and Swagger with JWT Bearer settings
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString;
    });

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(e => e.Value.Errors.Count > 0)
            .ToDictionary(
                kvp => kvp.Key,
                kvp => kvp.Value.Errors.Select(x => x.ErrorMessage).ToArray()
            );

        return new BadRequestObjectResult(new
        {
            status = 400,
            error = "Bad Request",
            message = "Validation failed",
            errors = errors,
            timestamp = DateTime.UtcNow
        });
    };
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "BookMyPlay API", Version = "v1" });
    
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header
            },
            new List<string>()
        }
    });
});

var app = builder.Build();

// 1. Global Exception Middleware
app.UseMiddleware<GlobalExceptionMiddleware>();

// 2. Request Logging Middleware
app.Use(async (context, next) =>
{
    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("HTTP {Method} {Path} requested", context.Request.Method, context.Request.Path);
    await next();
});

// 3. Static Files serving for uploaded assets
var profilesPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "profiles");
if (!Directory.Exists(profilesPath))
{
    Directory.CreateDirectory(profilesPath);
}
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(profilesPath),
    RequestPath = "/uploads/profiles"
});

var venuesPath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "venues");
if (!Directory.Exists(venuesPath))
{
    Directory.CreateDirectory(venuesPath);
}
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(venuesPath),
    RequestPath = "/uploads/venues"
});

// Enable Swagger (kept enabled)
app.UseSwagger();
app.UseSwaggerUI();

// CORS middleware MUST be executed before Authentication and routing
app.UseCors("AllowReactFrontend");

app.UseHttpsRedirection();

// Enable standard authentication and authorization
app.UseAuthentication();
app.UseAuthorization();

// Map controllers
app.MapControllers();

// Seed default administrator account on startup
using (var scope = app.Services.CreateScope())
{
    try
    {
        var userRepository = scope.ServiceProvider.GetRequiredService<IUserRepository>();
        var passwordEncoder = scope.ServiceProvider.GetRequiredService<IPasswordEncoder>();
        
        var adminEmail = "sanketlavand123@gmail.com";
        var existingAdmin = await userRepository.FindByEmailAsync(adminEmail);
        if (existingAdmin == null)
        {
            var admin = new User
            {
                FullName = "Sanket Lavand",
                Email = adminEmail,
                Phone = "9529562932",
                Password = passwordEncoder.Encode("Sanket@123"),
                Role = "ADMIN",
                IsBlocked = false
            };
            await userRepository.AddAsync(admin);
            Console.WriteLine("Permanent administrator account created successfully.");
        }
        else
        {
            Console.WriteLine("Permanent administrator account already exists.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error occurred seeding administrator: {ex.Message}");
    }
}

app.Run();