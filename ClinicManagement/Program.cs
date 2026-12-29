
using ClinicManagement.Contexts;
using ClinicManagement.Exeptions;
using ClinicManagement.Profiles;
using ClinicManagement.Repository.Classes;
using ClinicManagement.Repository.Interfaces;
using ClinicManagement.Services.Classes;
using ClinicManagement.Services.Interfaces;
using ClinicManagement.Validator.Patients;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagement
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            #region Services

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            //builder.Services.AddOpenApi();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<ClinicDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            builder.Services.AddAutoMapper(config =>
            {
                config.AddProfile(new MappingProfile());
            });

            builder.Services.AddScoped(typeof(IGenaricRepository<>), typeof(GenaricRepository<>));
            builder.Services.AddScoped<IClinicService, ClinicService>();
            builder.Services.AddScoped < IClinicRepository,ClinicRepository>();
            builder.Services.AddScoped<IDoctorService, DoctorService>();
            builder.Services.AddScoped<IDoctorRepository, DoctorRepository>();
            builder.Services.AddScoped<IPatientService, PatientService>();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>().AddProblemDetails();

            builder.Services.AddValidatorsFromAssemblyContaining<CreatePatientDtoValidator>();//Enable DI for All Validator classes at the current assembly
            builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            builder.Services.AddScoped<IAppointmentService, AppointmentService>();
            #endregion

            #region  MiddleWares

            var app = builder.Build();

            await app.MigrateAndSeedAsync();
            // Configure the HTTP request pipeline.
            app.UseExceptionHandler();
            if (app.Environment.IsDevelopment())
            {
                //    app.MapOpenApi();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
            #endregion
        }
    }
}
