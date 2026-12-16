using StudentMS.Application.Common.Models;
using StudentMS.Application.DTOs.Departments;

namespace StudentMS.Application.Services.Interfaces;

public interface IDepartmentService
{
    Task<IReadOnlyList<DepartmentDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Result<DepartmentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<int>> CreateAsync(CreateDepartmentDto dto, CancellationToken cancellationToken = default);
    Task<Result> UpdateAsync(UpdateDepartmentDto dto, CancellationToken cancellationToken = default);
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
