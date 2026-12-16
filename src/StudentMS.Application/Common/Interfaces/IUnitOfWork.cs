using StudentMS.Domain.Entities;

namespace StudentMS.Application.Common.Interfaces;

public interface IUnitOfWork
{
    IStudentRepository Students { get; }
    IRepository<Department> Departments { get; }
    IRepository<Course> Courses { get; }
    IRepository<Enrollment> Enrollments { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
