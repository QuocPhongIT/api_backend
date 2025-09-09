using _1721031008_BT1_4.Data;
using _1721031008_BT1_4.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using _1721031008_BT1_4.Helper;
using Microsoft.OpenApi.Models;
using static _1721031008_BT1_4.Helper.Encrypt.EncryptHelper;
using _1721031008_BT1_4.Repositories.Second_Approach;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Builder;
using _1721031008_BT1_4.Models;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddScoped<GenerateAccessToken>();

// Add your DbContext and other services here
builder.Services.AddDbContext<ApiteachingContext>(options =>
{
    var encryptedConnectionString = builder.Configuration.GetConnectionString("myDbConnect");
    var decryptedConnectionString = DecryptHelper.Decrypt(encryptedConnectionString!, "Phong");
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
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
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

builder.Services.AddControllers(options =>
{
    options.Filters.Add<MyActionFilter>(); // Add the filter globally
});

builder.Services.AddHttpClient();

builder.Services.AddScoped<IConsumeApi, ConsumeApi>(); // Đăng ký DI cho ConsumeApi
// Fixing the error “A possible object cycle was detected”
builder.Services.AddControllers().AddJsonOptions(x => x.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

// Register Services or Repositories
builder.Services.MyConfigureRepositoryService();
builder.Services.AddHttpClient();
builder.Services.AddScoped<IConsumeApi, ConsumeApi>();

// Swagger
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


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
}
app.UseMiddleware<XSSProtectionMiddleware>();

app.UseHttpsRedirection();
app.UseHsts();
app.UseCors("Policy1");

app.UseAuthentication(); 
app.UseAuthorization();

// app.UseMiddleware<ApiResponseMiddleware>(); // Uncomment nếu cần

app.MapControllers();

app.Run();
