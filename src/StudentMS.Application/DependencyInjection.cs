using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using StudentMS.Application.Common.Mappings;
using StudentMS.Application.Services;
using StudentMS.Application.Services.Interfaces;

namespace StudentMS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // AutoMapper: our profile
        services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

        // FluentValidation: finds every validator in this assembly
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        // Services
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<ICourseService, CourseService>();

        return services;
    }
}
