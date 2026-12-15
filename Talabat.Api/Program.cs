using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.RateLimiting;
using Serilog;
using System.Threading.RateLimiting;
using Talabat.Application;
using Talabat.Infrastructure;
using Talabat.Infrastructure.Data.Contexts;
using Scalar.AspNetCore;
namespace Talabat.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            #region Usingserilog
            Log.Logger = new LoggerConfiguration()
             .MinimumLevel.Information()
              .WriteTo.Console()
              .WriteTo.File(
                 "Logs/log-.txt",
                rollingInterval: RollingInterval.Day)
              .CreateLogger();
            // cofiguring serilog.
            #endregion

            var builder = WebApplication.CreateBuilder(args);
            #region RateLimiting
            // Applting Rate Limiting to the application
            builder.Services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter("FixedPolicy", limiterOptions =>
                {
                    limiterOptions.PermitLimit = 5;

                    limiterOptions.Window = TimeSpan.FromMinutes(1);

                    limiterOptions.QueueLimit = 0;

                    limiterOptions.QueueProcessingOrder =
                        QueueProcessingOrder.OldestFirst;
                });

                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            });
            #endregion
            #region CORS
            //----------------------------------------Handling the CORS issue for future front-end development, allowing requests from the specified origin.-----------
            //builder.Services.AddCors(options =>
            //{
            //    options.AddPolicy("AllowFrontend", policy =>
            //    {
            //        policy
            //            .WithOrigins("http://localhost:3000")  // Replace with your frontend URL 
            //            .AllowAnyHeader()
            //            .AllowAnyMethod();
            //    });
            //});
            // ---------------------------------------------------------------------------------------------------------------------------------------
            #endregion
            builder.Services.AddSerilog();
            builder.Services.AddApplicationServices();
            builder.Services.AddInfrastructureServices(builder.Configuration);

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
            #region Healthchecks
            //===========================
            app.MapHealthChecks("/health");

            app.MapHealthChecks("/health/live", new HealthCheckOptions
            {
                Predicate = _ => false
            });

            app.MapHealthChecks("/health/ready", new HealthCheckOptions
            {
                Predicate = check => check.Tags.Contains("ready")
            });
            #endregion
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint(
                        "/openapi/v1.json",
                        "Talabat API v1");
                });
            }
            app.UseSwaggerUI();
            app.UseHttpsRedirection();
            app.UseCors("AllowFrontend");
            app.UseAuthorization();
            app.UseRateLimiter();
            app.UseSerilogRequestLogging();
            app.MapControllers();

            app.Run();
        }
    }
}
