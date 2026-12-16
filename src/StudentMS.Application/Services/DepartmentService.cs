using AutoMapper;
using FluentValidation;
using StudentMS.Application.Common.Extensions;
using StudentMS.Application.Common.Interfaces;
using StudentMS.Application.Common.Models;
using StudentMS.Application.DTOs.Departments;
using StudentMS.Application.Services.Interfaces;
using StudentMS.Domain.Entities;

namespace StudentMS.Application.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateDepartmentDto> _createValidator;
    private readonly IValidator<UpdateDepartmentDto> _updateValidator;

    public DepartmentService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IValidator<CreateDepartmentDto> createValidator,
        IValidator<UpdateDepartmentDto> updateValidator)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<IReadOnlyList<DepartmentDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var departments = await _unitOfWork.Departments.GetAllAsync(cancellationToken);
        return _mapper.Map<List<DepartmentDto>>(departments.OrderBy(d => d.Name));
    }

    public async Task<Result<DepartmentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var department = await _unitOfWork.Departments.GetByIdAsync(id, cancellationToken);
        if (department is null)
            return Result<DepartmentDto>.NotFound("Department was not found.");

        return Result<DepartmentDto>.Success(_mapper.Map<DepartmentDto>(department));
    }

    public async Task<Result<int>> CreateAsync(CreateDepartmentDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return Result<int>.Validation(validation.ToResultErrors());

        var code = dto.Code.Trim().ToUpperInvariant();
        if (await _unitOfWork.Departments.AnyAsync(d => d.Code == code, cancellationToken))
            return Result<int>.Conflict("A department with this code already exists.", nameof(dto.Code));

        var department = _mapper.Map<Department>(dto);
        department.Name = department.Name.Trim();
        department.Code = code;

        await _unitOfWork.Departments.AddAsync(department, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(department.Id);
    }

    public async Task<Result> UpdateAsync(UpdateDepartmentDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return Result.Validation(validation.ToResultErrors());

        var department = await _unitOfWork.Departments.GetByIdAsync(dto.Id, cancellationToken);
        if (department is null)
            return Result.NotFound("Department was not found.");

        var code = dto.Code.Trim().ToUpperInvariant();
        if (await _unitOfWork.Departments.AnyAsync(d => d.Code == code && d.Id != dto.Id, cancellationToken))
            return Result.Conflict("Another department already uses this code.", nameof(dto.Code));

        _mapper.Map(dto, department);
        department.Name = department.Name.Trim();
        department.Code = code;

        _unitOfWork.Departments.Update(department);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var department = await _unitOfWork.Departments.GetByIdAsync(id, cancellationToken);
        if (department is null)
            return Result.NotFound("Department was not found.");

        if (await _unitOfWork.Students.AnyAsync(s => s.DepartmentId == id, cancellationToken))
            return Result.Conflict("This department still has students, so it cannot be deleted.");

        department.IsDeleted = true;   // soft delete

        _unitOfWork.Departments.Update(department);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
