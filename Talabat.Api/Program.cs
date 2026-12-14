using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Talabat.Application;
using Talabat.Infrastructure;
using Talabat.Infrastructure.Data.Contexts;
using Serilog;
namespace Talabat.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {

            Log.Logger = new LoggerConfiguration()
             .MinimumLevel.Information()
              .WriteTo.Console()
              .WriteTo.File(
                 "Logs/log-.txt",
                rollingInterval: RollingInterval.Day)
              .CreateLogger(); 
            // cofiguring serilog.

            var builder = WebApplication.CreateBuilder(args);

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
            builder.Services.AddSerilog();
            builder.Services.AddApplicationServices();
            builder.Services.AddInfrastructureServices(builder.Configuration);

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
            // for health checks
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
            //============================

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseHttpsRedirection();
            app.UseCors("AllowFrontend");
            app.UseAuthorization();

            app.UseSerilogRequestLogging();
            app.MapControllers();

            app.Run();
        }
    }
}
