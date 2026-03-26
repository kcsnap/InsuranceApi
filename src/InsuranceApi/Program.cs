using System.Text;
using Asp.Versioning;
using FluentValidation;
using InsuranceApi.Authorization;
using InsuranceApi.Core.Interfaces;
using InsuranceApi.Core.Validators;
using InsuranceApi.Infrastructure.Repositories;
using InsuranceApi.Middleware;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

builder.Services.AddValidatorsFromAssemblyContaining<CreatePolicyRequestValidator>();

builder.Services.AddSingleton<IPolicyRepository, InMemoryPolicyRepository>();
builder.Services.AddSingleton<IClaimRepository, InMemoryClaimRepository>();
builder.Services.AddSingleton<IDriverRepository, InMemoryDriverRepository>();
builder.Services.AddSingleton<IVehicleRepository, InMemoryVehicleRepository>();
builder.Services.AddSingleton<ICustomerRepository, InMemoryCustomerRepository>();
builder.Services.AddSingleton<IPremiumRepository, InMemoryPremiumRepository>();
builder.Services.AddSingleton<ICoverageRepository, InMemoryCoverageRepository>();
builder.Services.AddSingleton<IEndorsementRepository, InMemoryEndorsementRepository>();
builder.Services.AddSingleton<IRenewalRepository, InMemoryRenewalRepository>();
builder.Services.AddSingleton<IAuditRepository, InMemoryAuditRepository>();

builder.Services.AddTransient<IClaimsTransformation, InsuranceClaimsTransformation>();

var jwtKey = builder.Configuration["Jwt:Key"] ?? "InsuranceApiDevSecretKey-ChangeInProduction-32chars!";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "InsuranceApi",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "InsuranceApiClients",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(InsurancePolicies.PolicyHolder, policy =>
        policy.RequireClaim(InsuranceClaims.Role,
            InsuranceClaims.RolePolicyHolder, InsuranceClaims.RoleClaimsAdjuster,
            InsuranceClaims.RoleUnderwriter, InsuranceClaims.RoleAdmin));

    options.AddPolicy(InsurancePolicies.ClaimsAdjuster, policy =>
        policy.RequireClaim(InsuranceClaims.Role,
            InsuranceClaims.RoleClaimsAdjuster, InsuranceClaims.RoleAdmin));

    options.AddPolicy(InsurancePolicies.Underwriter, policy =>
        policy.RequireClaim(InsuranceClaims.Role,
            InsuranceClaims.RoleUnderwriter, InsuranceClaims.RoleAdmin));

    options.AddPolicy(InsurancePolicies.AdminOnly, policy =>
        policy.RequireClaim(InsuranceClaims.Role, InsuranceClaims.RoleAdmin));
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Insurance API", Version = "v1" });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Enter your JWT token."
    });
    c.AddSecurityRequirement(_ => new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecuritySchemeReference("Bearer", null, null),
            []
        }
    });
    c.OperationFilter<DeprecatedOperationFilter>();
});

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<DeprecationHeaderMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }
