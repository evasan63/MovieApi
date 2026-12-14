using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;

using MovieApi.BackgroundServices;
using MovieApi.Extensions;
using MovieApi.Middleware;
using MovieCore.DomainContracts;
using MovieData.Data;
using MovieData.Repositories;
using MoviePresentation.Controllers;
using MovieService;
using MovieService.Contracts;

using Scalar.AspNetCore;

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

            // Add services to the container.
            builder.Services.AddControllers(options =>
            {
                options.ReturnHttpNotAcceptable = true;
            })
            .AddApplicationPart(typeof(ActorsController).Assembly)
            .AddApplicationPart(typeof(GenresController).Assembly)
            .AddApplicationPart(typeof(MoviesController).Assembly);

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // Lägg till Swagger
            builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen();

            // Skapar en instans per HTTP-request
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IServiceManager, ServiceManager>();

            builder.Services.AddProblemDetails();

            builder.Services.AddScoped<IReviewCleanupService,
                                       ReviewCleanupService>();

            builder.Services.AddHostedService<
                ReviewCleanupBackgroundService>();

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
                //app.UseSwagger();
                //app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.SeedData();

            app.Run();
        }
    }
}
