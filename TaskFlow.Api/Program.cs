using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Middlewares;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Interfaces.Repositories;
using TaskFlow.Application.Interfaces.Services;
using TaskFlow.Application.Services;
using TaskFlow.Application.Validators.Projects;
using TaskFlow.Application.Validators.Tasks;
using TaskFlow.Application.Validators.Users;
using TaskFlow.Infrastructure.Data;
using TaskFlow.Infrastructure.Repositories;

namespace TaskFlow.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<TaskFlowDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IProjectService, ProjectService>();
            builder.Services.AddScoped<ITaskItemService, TaskItemService>();

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            //builder.Services.AddScoped<IUserRepository, UserRepository>();
            //builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
            //builder.Services.AddScoped<ITaskItemRepository, TaskItemRepository>();

            builder.Services.AddValidatorsFromAssembly(typeof(CreateUserDtoValidator).Assembly);
            builder.Services.AddValidatorsFromAssembly(typeof(CreateProjectDtoValidator).Assembly);
            builder.Services.AddValidatorsFromAssembly(typeof(CreateTaskItemDtoValidator).Assembly);







            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseMiddleware<ExceptionMiddleware>();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
