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

        builder.Services.AddDbContext<StoreContext>(options =>
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection")
            )
        );

        builder.Services.AddScoped(
            typeof(IGenericRepository<>),
            typeof(GenericRepository<>)
        );

        builder.Services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });

        builder.Services.AddTransient<ProductPictureUrlResolver>();

        builder.Services.AddControllers();

        // Swagger
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();


        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

        var app = builder.Build();
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseStaticFiles();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}