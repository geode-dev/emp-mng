using EmployeeManagement.Api.Data;
using EmployeeManagement.Api.Interfaces;
using EmployeeManagement.Api.Services;
using Microsoft.EntityFrameworkCore;


namespace EmployeeManagement.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();

            // DbContext
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

            // REGISTER SERVICES
            // Register DbContext [SCOPED]
            builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

            // Register EmployeeService [SCOPED]
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();

            // Register ProblemDetails
            builder.Services.AddProblemDetails();

            // Register Swagger services
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Reg. CORS Policy
            //builder.Services.AddCors(options =>
            //{
            //    options.AddPolicy("AllowFrontend", policy =>
            //    {
            //        policy
            //            .WithOrigins("http://localhost:3000")
            //            .AllowAnyHeader()
            //            .AllowAnyMethod();
            //    });
            //});

            var app = builder.Build();

            // MIDDLEWARES PIPELINE

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseExceptionHandler();

            app.UseHttpsRedirection();

            app.Use(async (context, next) =>
            {
                Console.WriteLine("Before controller");
                await next();
                Console.WriteLine("After controller");
            });

            /*
             * CORS middleware should be placed after routing (when explicitly using UseRouting) and before authorization.
             * With your minimal hosting setup, UseCors before MapControllers is appropriate.
             */
            //app.UseCors("AllowFrontend");

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
