using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MovieApi.BackgroundServices;
using MovieApi.Extensions;
using MovieApi.Middleware;
using MovieApi.OpenApi;
using MovieCore.DomainContracts;
using MovieData.Data;
using MovieData.Identity;
using MovieData.Repositories;
using MoviePresentation.Controllers;
using MovieService;
using MovieService.Contracts;
using Scalar.AspNetCore;
using System.Reflection;
using System.Security.Claims;

namespace MovieApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("MovieApiContext") ?? 
                throw new InvalidOperationException("Connection string 'MovieApiContext' not found.");

            builder.Services.AddDbContext<MovieApiContext>(options => options.UseSqlServer(connectionString));

            // Configure Identity services with custom options
            builder.Services
                .AddIdentityCore<ApplicationUser>(options =>
                {
                    options.Password.RequiredLength = 6;
                    options.Password.RequireDigit = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireNonAlphanumeric = true;

                    options.User.RequireUniqueEmail = true;

                    options.Lockout.AllowedForNewUsers = true;
                    options.Lockout.MaxFailedAccessAttempts = 5;

                    options.Lockout.DefaultLockoutTimeSpan =
                        TimeSpan.FromMinutes(15);
                })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<MovieApiContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders();

            // Add services to the container.
            builder.Services.AddControllers(options =>
            {
                options.ReturnHttpNotAcceptable = true;
            })
            .AddApplicationPart(typeof(ActorsController).Assembly)
            .AddApplicationPart(typeof(GenresController).Assembly)
            .AddApplicationPart(typeof(MoviesController).Assembly);

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi("v1", options =>
            {
                options.ShouldInclude = description =>
                    description.GroupName is null or "v1";

                options.AddDocumentTransformer<
                    BearerSecuritySchemeTransformer>();

                options.AddOperationTransformer<
                    BearerSecurityOperationTransformer>();
            });

            builder.Services.AddOpenApi("v2", options =>
            {
                options.ShouldInclude = description =>
                    description.GroupName == "v2";
                options.AddDocumentTransformer<
                    BearerSecuritySchemeTransformer>();

                options.AddOperationTransformer<
                    BearerSecurityOperationTransformer>();
            });

            // Lägg till Swagger
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(options => {
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"; 
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                options.IncludeXmlComments(xmlPath);
            });

            builder.Services.AddScoped<IAuthService, AuthService>();

            var jwtKey = builder.Configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT key is missing.");

            builder.Services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme =
                        JwtBearerDefaults.AuthenticationScheme;

                    options.DefaultChallengeScheme =
                        JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.MapInboundClaims = false;

                    options.TokenValidationParameters =
                        new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidateAudience = true,
                            ValidateLifetime = true,
                            ValidateIssuerSigningKey = true,

                            ValidIssuer =
                                builder.Configuration["Jwt:Issuer"],

                            ValidAudience =
                                builder.Configuration["Jwt:Audience"],

                            IssuerSigningKey =
                                new SymmetricSecurityKey(
                                    Convert.FromBase64String(jwtKey)),

                            NameClaimType = ClaimTypes.Name,
                            RoleClaimType = ClaimTypes.Role,

                            ClockSkew = TimeSpan.Zero
                        };
                });

            builder.Services.AddAuthorization();

            // Skapar en instans per HTTP-request
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IServiceManager, ServiceManager>();

            builder.Services.AddProblemDetails();

            builder.Services.AddScoped<IReviewCleanupService,
                                       ReviewCleanupService>();

            builder.Services.AddHostedService<
                ReviewCleanupBackgroundService>();

            builder.Services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);	// anger att standardversionen är v1.0.
                options.AssumeDefaultVersionWhenUnspecified = true;	// gör att anrop utan angiven version använder standardversionen.

                options.ReportApiVersions = true;	    // gör att API: t skickar versionsinformation i responsheaders.
            })
            .AddMvc()                                   // Aktiverar versionering för controllers
            .AddApiExplorer(options =>                  // Med AddApiExplorer(...) kan Swagger hitta och gruppera varje version korrekt.
            {
                options.GroupNameFormat = "'v'VVV";     // hur versionsgruppen ska heta.
                options.SubstituteApiVersionInUrl = true;   // ersätt version-placeholdern i URL:en med riktig version.
            });					                 		// Tillsammans gör de att Swagger kan visa v1 och v2 snyggt och separat.


            builder.Services.AddSwaggerGen(options =>       // Om du vill visa flera API-versioner i Swagger behöver
                                                            // varje version få ett eget dokument, till exempel v1 och v2. 
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Products API",
                    Version = "v1"
                });

                options.SwaggerDoc("v2", new OpenApiInfo
                {
                    Title = "Products API",
                    Version = "v2"
                });
            });

            var app = builder.Build();


            app.UseMiddleware<ExceptionMiddleware>();

            app.UseStatusCodePages(async statusContext =>
            {
                var context = statusContext.HttpContext;
                var statusCode = context.Response.StatusCode;

                var problemDetails = new ProblemDetails
                {
                    Status = statusCode,

                    Title = ReasonPhrases.GetReasonPhrase(statusCode),

                    Detail = statusCode switch
                    {
                        400 => "The request is invalid.",
                        401 => "Authentication is required.",
                        403 => "Access is forbidden.",
                        404 => "The requested resource was not found.",
                        405 => "The HTTP method is not supported.",
                        406 => "The requested response format is not supported.",
                        415 => "The request content type is not supported.",
                        500 => "An unexpected error occurred.",
                        _ => "The request could not be completed."
                    },

                    Instance = context.Request.Path
                };

                problemDetails.Extensions["traceId"] =
                    context.TraceIdentifier;

                await context.Response.WriteAsJsonAsync(
                    problemDetails,
                    options: null,
                    contentType: "application/problem+json",
                    cancellationToken: context.RequestAborted);
            });

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();

                // Aktivera Swagger
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/openapi/v1.json",
                                            "Movie API v1.0");
                    options.SwaggerEndpoint("/openapi/v2.json",
                                            "Movie API v2.0");
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapControllers();

            app.SeedData();

            IdentitySeeder.SeedRolesAsync(app.Services)
                          .GetAwaiter()
                          .GetResult();

            app.Run();
        }
    }
}
