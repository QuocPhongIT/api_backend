using NhomPT_codeAPI.Data;
using NhomPT_codeAPI.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using NhomPT_codeAPI.Helper;
using Microsoft.OpenApi.Models;
using static NhomPT_codeAPI.Helper.Encrypt.EncryptHelper;
using   NhomPT_codeAPI.Repositories.UserManagement;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Builder;
using NhomPT_codeAPI.Models;
using Microsoft.AspNetCore.Identity;


var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddScoped<GenerateAccessToken>();

// Add your DbContext and other services here
builder.Services.AddDbContext<DbWebApibt2part3Context>(options =>
{
    var encryptedConnectionString = builder.Configuration.GetConnectionString("myDbConnect");
    var decryptedConnectionString = DecryptHelper.Decrypt(encryptedConnectionString!, "NhomPT");
    options.UseSqlServer(decryptedConnectionString);
});
var myConnectString = builder.Configuration.GetConnectionString("myDbConnect");

// Cấu hình JWT
var secretkey = builder.Configuration["JwtSettings:Secretkey"];
var secretKeyBytes = Encoding.UTF8.GetBytes(secretkey);
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(option =>
{
    option.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
        ValidateLifetime = true,
        ValidateAudience = true,
        ValidAudience = builder.Configuration["JwtSettings:Audience"],
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(secretKeyBytes),
        ClockSkew = TimeSpan.Zero,
    };
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("EmployeeOnly", policy => policy.RequireRole("Employee"));
});


// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("Policy1", policy =>
    {
        policy.WithOrigins("https://localhost:7029", "http://localhost:5215")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});


builder.Services.AddHttpClient();

// Fixing the error “A possible object cycle was detected”
builder.Services.AddControllers().AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

// Register Services or Repositories
builder.Services.MyConfigureRepositoryService();
builder.Services.AddHttpContextAccessor();

// Các dịch vụ khác của bạn

// Swagger
builder.Services.AddMemoryCache();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter 'Bearer' [space] and then your token in the text input below."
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
                }
            },
            new string[] { }
        }
    });
});
var app = builder.Build();

app.UseRouting();

app.UseMiddleware<FixedWindowRateLimitMiddleware>(300, TimeSpan.FromMinutes(1));

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseHsts();
app.UseCors("Policy1");

app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

app.Run();
