using StudentMS.Application.Common.Models;
using StudentMS.Application.DTOs.Courses;

namespace StudentMS.Application.Services.Interfaces;

public interface ICourseService
{
    Task<IReadOnlyList<CourseDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<CourseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<int>> CreateAsync(CreateCourseDto dto, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(UpdateCourseDto dto, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
