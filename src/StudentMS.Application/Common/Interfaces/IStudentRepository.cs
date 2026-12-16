using StudentMS.Application.DTOs.Students;
using StudentMS.Domain.Entities;

namespace StudentMS.Application.Common.Interfaces;

public interface IStudentRepository : IRepository<Student>
{
    /// <summary>Loads the student with Department, Enrollments and each enrollment's Course.</summary>
    Task<Student?> GetByIdWithDetailsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Search + sort + paging. Returns the page items and the total count of matches.</summary>
    Task<(IReadOnlyList<Student> Items, int TotalCount)> GetPagedAsync(
        StudentQueryParameters query, CancellationToken cancellationToken = default);

    Task<bool> EmailExistsAsync(string email, int? excludeStudentId, CancellationToken cancellationToken = default);

    Task<Enrollment?> GetEnrollmentAsync(int studentId, int courseId, CancellationToken cancellationToken = default);
}
