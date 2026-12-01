using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Security.Claims;
using System.Text;
using WebAPI_Project.Configurations;
using WebAPI_Project.Middlewares;
namespace WebAPI_Project
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddOptions<JwtSettings>()
                .Bind(builder.Configuration.GetSection("JWT"))
                .ValidateDataAnnotations()
                .ValidateOnStart();

            builder.Services.AddControllers()
                .ConfigureApiBehaviorOptions(options =>
            {
                // Disable automatic model state validation to allow custom handling of validation errors
                options.SuppressModelStateInvalidFilter = true;
            });

            builder.Services.AddDbContext<ITIContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.Lockout.MaxFailedAccessAttempts = 3;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(2);
                options.Lockout.AllowedForNewUsers = true;
            }).AddEntityFrameworkStores<ITIContext>();

            #region=====================================Configure JWT authentication=============================================
            builder.Services.AddAuthentication(options =>
            {
                // Set the default authentication scheme to JWT Bearer,
                // which means that application will look for a JWT token in incoming requests Header
                // in "Authorization" key with "Bearer" prefix to authenticate the user.
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                // Set the default challenge scheme to JWT Bearer,
                // which means that if the user is not authenticated, the application will challenge the user to
                // provide a valid JWT token and don't redirect to login page for web application. 
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                // Configure the JWT Bearer options to validate the token and its claims

                options.MapInboundClaims = false; // Disable automatic mapping of claims to Microsoft-specific claim types

                // Save the token in the "Request Context" AuthenticationProperties after
                // a successful authentication to allow access to it later if needed.
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    NameClaimType = ClaimTypes.Name, // Specify the claim type to use for the user's name (e.g., "name" claim)
                    RoleClaimType = ClaimTypes.Role, // Specify the claim type to use for the user's role (e.g., "role" claim)

                    ValidateIssuer = true,
                    ValidIssuer = builder.Configuration["JWT:Issuer"],
                    
                    ValidateAudience = true,
                    ValidAudience = builder.Configuration["JWT:Audience"],
                    
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero,
                    
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:SecretKey"] ?? ""))
                };
            });
            #endregion==================================================================================

            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();

            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });
            #region==================================== Swagger ==============================================
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            // 1. إضافة خدمات Swagger القديمة المعتادة
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    In = ParameterLocation.Header,
                    Description = "Enter 'Bearer' [space] and then your valid token in the text input below.\r\n\r\nExample: \"Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9\""
                });

                options.AddSecurityRequirement(document =>
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
                    });
            });
            #endregion==================================================================================

            var app = builder.Build();
            //------------------------------------- Configure the HTTP request pipeline --------------------------------------
            // Add the custom exception handling middleware to the request pipeline

            app.UseMiddleware<ExceptionHandlingMiddleware>();

            if (!app.Environment.IsDevelopment())
            {
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                // 2. تشغيل واجهة Swagger
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseCors("AllowAll");

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
