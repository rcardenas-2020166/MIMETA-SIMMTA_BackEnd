using Microsoft.EntityFrameworkCore;
using MIMETAWebAPI.Application.Auth.Interface;
using MIMETAWebAPI.Application.Auth.Service;
using MIMETAWebAPI.Application.Catalogs.Interfaces;
using MIMETAWebAPI.Application.Catalogs.Service;
using MIMETAWebAPI.Application.CreditInversion.Interface;
using MIMETAWebAPI.Application.CreditInversion.Service;
using MIMETAWebAPI.Application.Navigation.Interface;
using MIMETAWebAPI.Application.Navigation.Service;
using MIMETAWebAPI.Application.QRCodes.Interfaces;
using MIMETAWebAPI.Application.QRCodes.Services;
using MIMETAWebAPI.Application.Security.Interfaces;
using MIMETAWebAPI.Application.Security.Services;
using MIMETAWebAPI.Application.Utils.Interfaces;
using MIMETAWebAPI.Application.Utils.Service;
using MIMETAWebAPI.Domain.Repository.Catalogs;
using MIMETAWebAPI.Domain.Repository.CreditInversion;
using MIMETAWebAPI.Domain.Repository.Navigation;
using MIMETAWebAPI.Domain.Repository.Auth;
using MIMETAWebAPI.Infraestructure.Catalogs.Repositories;
using MIMETAWebAPI.Infraestructure.CreditInversion.Repositories;
using MIMETAWebAPI.Infraestructure.Auth.Repositories;
using MIMETAWebAPI.Infraestructure.Persistence;
using MIMETAWebAPI.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication;
using MIMETAWebAPI.Infraestructure.Service.Email;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "MIMETA Web API", Version = "v1" });

    var jwtSecurityScheme = new OpenApiSecurityScheme
    {
        Scheme = "bearer",
        BearerFormat = "JWT",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Description = "Ingresa tu JWT: Bearer {token}",
        Reference = new OpenApiReference
        {
            Id = JwtBearerDefaults.AuthenticationScheme,
            Type = ReferenceType.SecurityScheme
        }
    };

    c.AddSecurityDefinition(jwtSecurityScheme.Reference.Id, jwtSecurityScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { jwtSecurityScheme, Array.Empty<string>() }
    });
});

// Cors //
builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("*")
             .AllowAnyHeader()
             .AllowAnyMethod();
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    )
);

// Catalogs //
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<IAgencyService, AgencyService>();
builder.Services.AddScoped<IAgencyRepository, AgencyRepository>();
builder.Services.AddScoped<IBankService, BankService>();
builder.Services.AddScoped<IBankRepository, BankRepository>();
builder.Services.AddScoped<IInstitutionDocumentRepository, InstitutionDocumentRepository>();
builder.Services.AddScoped<IInstitutionDocumentService, InstitutionDocumentService>();

builder.Services.AddScoped<IAuditLoginRepository, AuditLoginRepository>();
// Session Management //
builder.Services.AddScoped<IUserSessionRepository, UserSessionRepository>();
builder.Services.AddScoped<IUserSessionService, UserSessionService>();

// Utils //
builder.Services.AddScoped<IEmployeeCodeGenerator, EmployeeCodeGeneratorService>();
builder.Services.AddScoped<ICustomerCodeGenerator, CustomerCodeGeneratorService>();

// Access/Login
builder.Services.AddScoped<IAccessService, AccessService>();
builder.Services.AddScoped<IAccessRepository, AccessRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

// CreditInversion/Customer
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

// CreditInversion/Product
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();

// Security //
builder.Services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
// QRCODE //
builder.Services.AddScoped<IQRCodeService, QRCodeService>();

// Email //
builder.Services.AddScoped<IEmailService, EmailService>();

// JWT Authentication
var jwtKey = "SecretMIMETAWebAPI_2024_SeguraClaveLarga!";
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.Zero
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<SessionValidationMiddleware>();

app.MapControllers();
app.Run();
