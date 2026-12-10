using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

using MovieApi.BackgroundServices;
using MovieApi.Extensions;
using MovieApi.ExceptionHandlers;
using MovieCore.DomainContracts;
using MovieData.Data;
using MovieData.Repositories;
using MovieService.Contracts;
using MovieService;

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
            builder.Services.AddControllers();

            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            // Lägg till Swagger
            builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen();

            // Skapar en instans per HTTP-request
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddScoped<IServiceManager, ServiceManager>();

            builder.Services.AddProblemDetails();

            builder.Services.AddExceptionHandler<BusinessExceptionHandler>();

            builder.Services.AddScoped<IReviewCleanupService,
                                       ReviewCleanupService>();

            builder.Services.AddHostedService<
                ReviewCleanupBackgroundService>();

            var app = builder.Build();

            app.UseExceptionHandler();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                //app.MapOpenApi();
                //app.MapScalarApiReference();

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
