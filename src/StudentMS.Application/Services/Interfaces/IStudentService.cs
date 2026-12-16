using StudentMS.Application.Common.Models;
using StudentMS.Application.DTOs.Students;

namespace StudentMS.Application.Services.Interfaces;

public interface IStudentService
{
    /// <summary>Creates a student and returns the new student Id.</summary>
    Task<Result<int>> CreateAsync(CreateStudentDto dto, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(UpdateStudentDto dto, CancellationToken cancellationToken = default);

    /// <summary>Soft delete: the row stays in the database with IsDeleted = true.</summary>
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<StudentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<StudentListDto>>> GetPagedAsync(
        StudentQueryParameters query, CancellationToken cancellationToken = default);
    Task<Result> UpdateMarksAsync(UpdateMarksDto dto, CancellationToken cancellationToken = default);
}
