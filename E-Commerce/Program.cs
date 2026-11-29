
using Domain.Contract;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Persistence.Data.Dbcontext;
using Persistence.ImplementInterface;
using Persistence.ImplementInterface.Repositiory;
using ServiceAbstraction.Services;
using ServiceImplementation;
using ServiceImplementation.MappingProfile;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Text.Json;

namespace E_Commerce
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

           
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
           
            builder.Services.AddInfrastructureServices(builder.Configuration);
            builder.Services.AddApplicationService();
            builder.Services.AddSwaggerServices();
            builder.Services.AddWebApplicationServices();
            builder.Services.AddJWTService(builder.Configuration);

            var app = builder.Build();
            using var scope=app.Services.CreateScope();
            var obj = scope.ServiceProvider.GetRequiredService<IDataSeeding>();
            obj.DataSeed();
            obj.IdentityDataSeed();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(p => {
                    p.ConfigObject = new ConfigObject()
                    {
                        DisplayRequestDuration = true
                    };
                    p.DocumentTitle = "E-Commerce API";
                    p.JsonSerializerOptions = new JsonSerializerOptions()
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    };
                    p.DocExpansion(DocExpansion.None);
                    p.EnablePersistAuthorization();
                    p.EnableFilter();

                });
            }
            app.AddMiddlewareServices();
            app.AddPipelineServices();

            app.MapControllers();

            app.Run();
        }
    }
}
