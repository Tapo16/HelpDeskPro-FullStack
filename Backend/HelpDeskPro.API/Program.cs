
using HelpDeskPro.Core.DTOs.Auth;
using HelpDeskPro.Core.Entities;
using HelpDeskPro.Core.Interfaces;
using HelpDeskPro.Infrastructure.Data;
using HelpDeskPro.Infrastructure.Repositories;
using HelpDeskPro.Infrastructure.Services;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// 1. DATABASE CONFIGURATION
// ==========================================

builder.Services.AddDbContext<ApplicationDbContext>(
    options =>
        options.UseNpgsql(
            builder.Configuration.GetConnectionString("DefaultConnection")
        )
);

// ==========================================
// 2. DEPENDENCY INJECTION
// ==========================================

builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

// ==========================================
// 3. CONTROLLER AND SWAGGER CONFIGURATION
// ==========================================

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    // Define JWT Bearer authentication
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token."
    });

    // Apply Bearer authentication requirement
    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

// ==========================================
// 4. JWT SETTINGS CONFIGURATION
// ==========================================

builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("JwtSettings")
);

var jwtSettings = builder.Configuration
    .GetSection("JwtSettings")
    .Get<JwtSettings>()
    ?? throw new InvalidOperationException(
        "JWT settings are missing from configuration."
    );

// Validate JWT settings
if (string.IsNullOrWhiteSpace(jwtSettings.SecretKey))
{
    throw new InvalidOperationException(
        "JWT signing key is missing."
    );
}

if (string.IsNullOrWhiteSpace(jwtSettings.Issuer) ||
    string.IsNullOrWhiteSpace(jwtSettings.Audience) ||
    jwtSettings.ExpiryMinutes <= 0)
{
    throw new InvalidOperationException(
        "JWT issuer, audience, or expiry configuration is invalid."
    );
}

// Create JWT signing key
var signingKey = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(jwtSettings.SecretKey)
);

// ==========================================
// 5. JWT BEARER AUTHENTICATION
// ==========================================

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                // Validate token issuer
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,

                // Validate token audience
                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,

                // Validate token expiration
                ValidateLifetime = true,

                // Validate token signature
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = signingKey,

                // No additional expiration tolerance
                ClockSkew = TimeSpan.Zero,

                // Map JWT claims
                NameClaimType = ClaimTypes.Name,
                RoleClaimType = ClaimTypes.Role
            };
    });

// ==========================================
// 6. AUTHORIZATION
// ==========================================

builder.Services.AddAuthorization();

// ==========================================
// 7. BUILD APPLICATION
// ==========================================

var app = builder.Build();

// ==========================================
// 8. HTTP REQUEST PIPELINE
// ==========================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Authentication must execute before Authorization
app.UseAuthentication();

app.UseAuthorization();

// Map API Controllers
app.MapControllers();

// Run Application
app.Run();
