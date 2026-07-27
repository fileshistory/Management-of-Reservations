using System.Text;
using FluentValidation;
using Mapster;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MOR.Application.Filters.Halls;
using MOR.Application.Filters.Halls.Interfaces;
using MOR.Application.Interfaces;
using MOR.Application.Interfaces.Data;
using MOR.Application.Services;
using MOR.Infrastructure;
using MOR.Infrastructure.Data;
using MOR.Infrastructure.Identity;
using MOR.Infrastructure.Identity.Models;
using MOR.Infrastructure.Mapping;
using MOR.Web.Filters;
using MOR.Web.Middlewares;

var builder = WebApplication.CreateBuilder(args);

TypeAdapterConfig.GlobalSettings.Scan(typeof(HallMappingConfig).Assembly);

// Add services to the container.
builder.Services.AddDbContext<IApplicationDbContext, ApplicationDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default"));
});

builder.Services
    .AddIdentity<ApplicationUser, ApplicationRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration.GetSection("Jwt:Secret").Value))
        };
    });

builder.Services.AddScoped<IHallFilter, HallCapacityFilter>();
builder.Services.AddScoped<IHallFilter, HallPageFilter>();
builder.Services.AddScoped<IHallFilter, HallDateTimeRangeFilter>();
builder.Services.AddScoped<IHallFilter, HallExtrasFilter>();

builder.Services.AddScoped<IHallService, HallService>();
builder.Services.AddScoped<IExtraService, ExtraService>();
builder.Services.AddScoped<IHallExtraSynchronizer, HallExtraSynchronizer>();
builder.Services.AddScoped<IPricingService, PricingService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IReportService, ReportService>();

builder.Services.AddScoped<JwtTokenService>();
builder.Services.AddScoped<IdentityService>();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddScoped<ValidationFilter>();

builder.Services.AddControllers(options =>
{
    options.Filters.AddService<ValidationFilter>();
});

builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Bearer {token}"
    });
    
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        { new OpenApiSecuritySchemeReference("Bearer", document), [] }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var seed = new Seed(
        scope.ServiceProvider.GetRequiredService<IApplicationDbContext>(),
        scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>(),
        scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>()
    );
    
    await seed.SeedRolesAsync();
    await seed.SeedSystemUsersAsync();

    if (app.Environment.IsDevelopment())
    {
        await seed.SeedTestDataAsync();
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseMiddleware<ErrorsHandlerMiddleware>();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();