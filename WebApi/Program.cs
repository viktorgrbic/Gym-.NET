using System.Text;
using Domain.Interfaces;
using FluentValidation;
using Infrastructure.Data;
using Infrastructure.Repositories;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using WebApi.Behaviors;
using WebApi.Middleware;
using WebApi.Services;
using System.ClientModel;
using Microsoft.Extensions.AI;
using OpenAI;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TeretanaContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TeretanaDb")));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});
builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

// NOVO: Identity (nalozi i uloge u istoj bazi)
builder.Services.AddIdentityCore<IdentityUser>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.User.RequireUniqueEmail = true;
})
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<TeretanaContext>();

// NOVO: JWT autentifikacija
var jwtKljuc = builder.Configuration["Jwt:Kljuc"]
    ?? throw new InvalidOperationException("Jwt:Kljuc nije podešen u user-secrets.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Izdavac"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Publika"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKljuc))
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddScoped<JwtTokenService>();

// AI asistent preko OpenAI-kompatibilnog API-ja (Groq)
var aiKljuc = builder.Configuration["Ai:ApiKey"]
    ?? throw new InvalidOperationException("Ai:ApiKey nije podešen u user-secrets.");

var openAiKlijent = new OpenAIClient(
    new ApiKeyCredential(aiKljuc),
    new OpenAIClientOptions { Endpoint = new Uri(builder.Configuration["Ai:Endpoint"]!) });

builder.Services.AddChatClient(openAiKlijent.GetChatClient(builder.Configuration["Ai:Model"]!).AsIChatClient())
    .UseFunctionInvocation();


///////////

builder.Services.AddScoped<AsistentService>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

// NOVO: uloge i početni nalozi pri pokretanju
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    var lozinka = builder.Configuration["PocetniNalozi:Lozinka"]
        ?? throw new InvalidOperationException("PocetniNalozi:Lozinka nije podešena u user-secrets.");

    await IdentitySeed.NapuniAsync(roleManager, userManager, lozinka);
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();   // NOVO: ko si? (čita i proverava token)
app.UseAuthorization();    // smeš li? ([Authorize])

app.MapControllers();

app.Run();
