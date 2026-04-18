using Application.Interfaces;
using Domain.Interface;
using Infrastructure.BackgroundServices;
using Infrastructure.Data;
using Infrastructure.Identity;
using Infrastructure.Repositories;
using Infrastructure.Services;
using Infrastructure.Services.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Application.Behaviors;
using Application.Mappings;
using FluentValidation;
using MediatR;
using Microsoft.OpenApi;
using WebAPI.DTO;

var builder = WebApplication.CreateBuilder(args);

// 1. Загружаем настройки JWT один раз
var jwtSettings = builder.Configuration.GetSection("JwtSettings").Get<JwtSettings>();
if (jwtSettings == null) throw new InvalidOperationException("JwtSettings not configured");
if (string.IsNullOrWhiteSpace(jwtSettings.Issuer)) throw new InvalidOperationException("JwtSettings.Issuer is missing");
if (string.IsNullOrWhiteSpace(jwtSettings.Audience)) throw new InvalidOperationException("JwtSettings.Audience is missing");
// Регистрируем JwtSettings в DI (для доступа через IOptions)
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("JwtSettings"));

// 2. Создаём ключ и настройки валидации
byte[] keyBytes = Convert.FromBase64String(jwtSettings.Secret);
var securityKey = new SymmetricSecurityKey(keyBytes);
var signingCredentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha384);
var tokenValidationParameters = new TokenValidationParameters
{
    ValidateIssuerSigningKey = true,
    IssuerSigningKey = securityKey,
    ValidateIssuer = true,
    ValidIssuer = jwtSettings.Issuer,
    ValidateAudience = true,
    ValidAudience = jwtSettings.Audience,
    ValidateLifetime = true,
    ClockSkew = TimeSpan.FromMinutes(5),
    ValidAlgorithms = [SecurityAlgorithms.HmacSha384]
};

// Регистрируем зависимости для JwtTokenService (Singleton)
builder.Services.AddSingleton(securityKey);
builder.Services.AddSingleton(signingCredentials);
builder.Services.AddSingleton(tokenValidationParameters);
builder.Services.AddSingleton<JwtSecurityTokenHandler>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

// 3. Добавляем аутентификацию JwtBearer (используем те же параметры)
builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = tokenValidationParameters;
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                Console.WriteLine($"Authentication failed: {context.Exception.Message}");
                return Task.CompletedTask;
            }
        };
    });

// 4. Добавляем остальные сервисы
builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();


// 5. Swagger с поддержкой JWT
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Your API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Description = "Please enter JWT with Bearer into field",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT"
    });

    c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", doc)] =
            [..Array.Empty<string>()]
    });
});

// 6. База данных и Identity
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUnitOfWork, AppDbContext>();

// Репозитории
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IRatingRepository, RatingRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

// HttpContext и CurrentUser
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

// Identity
builder.Services.AddIdentity<AppUser, IdentityRole<Guid>>(options =>
    {
        options.Password.RequireDigit = false;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Фоновая очистка токенов
builder.Services.AddHostedService<TokenCleanupService>();

// MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateMovieDto).Assembly));
builder.Services.AddAutoMapper(cfg => { }, typeof(MappingProfile).Assembly);
builder.Services.AddValidatorsFromAssembly(typeof(CreateMovieDto).Assembly);
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// 7. Построение приложения
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();