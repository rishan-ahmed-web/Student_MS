using AutoMapper;
using StudentMS.Application.DTOs.Courses;
using StudentMS.Application.DTOs.Departments;
using StudentMS.Application.DTOs.Students;
using StudentMS.Domain.Common;
using StudentMS.Domain.Entities;
using StudentMS.Domain.Rules;

namespace StudentMS.Application.Common.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ---------- Student ----------
        IgnoreBaseFields(CreateMap<CreateStudentDto, Student>())
            .ForMember(d => d.Department, o => o.Ignore())
            .ForMember(d => d.Enrollments, o => o.Ignore());

        IgnoreBaseFields(CreateMap<UpdateStudentDto, Student>())
            .ForMember(d => d.Department, o => o.Ignore())
            .ForMember(d => d.Enrollments, o => o.Ignore());

        // DepartmentName is filled automatically from Department.Name (flattening).
        CreateMap<Student, StudentDto>();
        CreateMap<Student, StudentListDto>();

        // CourseTitle / CourseCode / CourseCredit are flattened from Course.
        CreateMap<Enrollment, EnrollmentDto>()
            .ForMember(d => d.Grade, o => o.MapFrom(s =>
                s.Grade.HasValue ? GradeCalculator.ToDisplayText(s.Grade.Value) : null));

        // ---------- Department ----------
        IgnoreBaseFields(CreateMap<CreateDepartmentDto, Department>())
            .ForMember(d => d.Students, o => o.Ignore());

        IgnoreBaseFields(CreateMap<UpdateDepartmentDto, Department>())
            .ForMember(d => d.Students, o => o.Ignore());

        CreateMap<Department, DepartmentDto>();

        // ---------- Course ----------
        IgnoreBaseFields(CreateMap<CreateCourseDto, Course>())
            .ForMember(d => d.Enrollments, o => o.Ignore());

        IgnoreBaseFields(CreateMap<UpdateCourseDto, Course>())
            .ForMember(d => d.Enrollments, o => o.Ignore());

        CreateMap<Course, CourseDto>();
    }

    /// <summary>Id, CreatedAt, UpdatedAt, IsDeleted are never set from a DTO.</summary>
    private static IMappingExpression<TSource, TDestination> IgnoreBaseFields<TSource, TDestination>(
        IMappingExpression<TSource, TDestination> map) where TDestination : BaseEntity
    {
        return map
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAt, o => o.Ignore())
            .ForMember(d => d.UpdatedAt, o => o.Ignore())
            .ForMember(d => d.IsDeleted, o => o.Ignore());
    }
}
