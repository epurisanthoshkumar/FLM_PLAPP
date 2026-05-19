using FLM_PLAPP.Models;
using Microsoft.EntityFrameworkCore;
using FLM_PLAPP.Controllers;
using Microsoft.Extensions.Http;

namespace FLM_PLAPP
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddDbContext<PlappContext>(options => {

                options.UseSqlServer("Data Source=localhost;Initial Catalog=PLAPP;Integrated Security=True;Encrypt=False;Trust Server Certificate=true;");

            });

                        builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddHttpClient();

                        builder.Services.AddSwaggerGen();

            var app = builder.Build();

                        if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
};

            // Configure the HTTP request pipeline.

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

                        

            app.Run();
        }
    }
}
