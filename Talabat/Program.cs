using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Talabat.Api.Helper;
using Talabat.Application.Interfaces;
using Talabat.Infrastructure.Data;
using Talabat.Infrastructure.Repository;
using Windows.Media.Audio;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Talabat.Api.Errors;

public partial class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddDbContext<StoreContext>();
        //builder.Services.AddDbContext<AppIdentityDbContext>();
        builder.Services.AddDbContext<StoreContext>(options =>
       options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

        builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        //builder.Services.AddAutoMapper(typeof(MappingProfile));
        builder.Services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });
        // for server errors
        builder.Services.Configure<ApiBehaviorOptions>(options => options.InvalidModelStateResponseFactory = ActionContext =>
        {
            var errors = ActionContext.ModelState.Where(m => m.Value.Errors.Count > 0).
                                                    SelectMany(m => m.Value.Errors).
                                                    Select(e => e.ErrorMessage).ToArray();
            var responsemessage = new ApiValidationErrorResponse()
            {
                Errors = errors
            };
            return new BadRequestObjectResult(responsemessage);
        }

        );
        builder.Services.AddTransient<ProductPictureUrlResolver>();
        builder.Services.AddControllers();
        builder.Services.AddOpenApi();


        // Add services to the container.
        var app1 = builder.Build();

        // Create a scope
        using (var scope = app1.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            var loggerFactory = services.GetRequiredService<ILoggerFactory>();

            try
            {
                var context = services.GetRequiredService<StoreContext>();
                await context.Database.MigrateAsync();
                await StoreContextSeeding.SeedingAsync(context, loggerFactory);

                //var identityContext = services.GetRequiredService<AppIdentityDbContext>();
               // await identityContext.Database.MigrateAsync();

               // var userManager = services.GetRequiredService<UserManager<AppUser>>();
               // await AppIdentityDbContextSeed.SeedUsersAsync(userManager);
            }
            catch (Exception ex)
            {
                var logger = loggerFactory.CreateLogger<Program>();
                logger.LogError(ex, "An error occurred during migration.");
            }
        }
       
       
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
    
        //var app = builder.Build();
        // Configure the HTTP request pipeline.
        if (app1.Environment.IsDevelopment())
        {
            app1.MapOpenApi();
        }
        app1.UseHttpsRedirection();
        app1.UseRouting();
        app1.UseStaticFiles();
        app1.UseAuthorization();
        app1.MapControllers();
        app1.Run();
    }
}