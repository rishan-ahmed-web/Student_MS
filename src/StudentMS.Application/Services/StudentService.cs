using AutoMapper;
using FluentValidation;
using StudentMS.Application.Common.Extensions;
using StudentMS.Application.Common.Interfaces;
using StudentMS.Application.Common.Models;
using StudentMS.Application.DTOs.Students;
using StudentMS.Application.Services.Interfaces;
using StudentMS.Domain.Entities;

namespace StudentMS.Application.Services;

public class StudentService : IStudentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateStudentDto> _createValidator;
    private readonly IValidator<UpdateStudentDto> _updateValidator;
    private readonly IValidator<UpdateMarksDto> _marksValidator;

    public StudentService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IValidator<CreateStudentDto> createValidator,
        IValidator<UpdateStudentDto> updateValidator,
        IValidator<UpdateMarksDto> marksValidator)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _marksValidator = marksValidator;
    }

    public async Task<Result<int>> CreateAsync(CreateStudentDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return Result<int>.Validation(validation.ToResultErrors());

        if (!await _unitOfWork.Departments.AnyAsync(d => d.Id == dto.DepartmentId, cancellationToken))
            return Result<int>.NotFound("Selected department was not found.", nameof(dto.DepartmentId));

        var email = NormalizeEmail(dto.Email);
        if (await _unitOfWork.Students.EmailExistsAsync(email, null, cancellationToken))
            return Result<int>.Conflict("A student with this email already exists.", nameof(dto.Email));

        var student = _mapper.Map<Student>(dto);
        Normalize(student);

        await _unitOfWork.Students.AddAsync(student, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(student.Id);
    }

    public async Task<Result> UpdateAsync(UpdateStudentDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return Result.Validation(validation.ToResultErrors());

        var student = await _unitOfWork.Students.GetByIdAsync(dto.Id, cancellationToken);
        if (student is null)
            return Result.NotFound("Student was not found.");

        if (!await _unitOfWork.Departments.AnyAsync(d => d.Id == dto.DepartmentId, cancellationToken))
            return Result.NotFound("Selected department was not found.", nameof(dto.DepartmentId));

        var email = NormalizeEmail(dto.Email);
        if (await _unitOfWork.Students.EmailExistsAsync(email, dto.Id, cancellationToken))
            return Result.Conflict("Another student already uses this email.", nameof(dto.Email));

        _mapper.Map(dto, student);
        Normalize(student);

        _unitOfWork.Students.Update(student);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var student = await _unitOfWork.Students.GetByIdAsync(id, cancellationToken);
        if (student is null)
            return Result.NotFound("Student was not found.");

        student.IsDeleted = true;   // soft delete

        _unitOfWork.Students.Update(student);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<StudentDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var student = await _unitOfWork.Students.GetByIdWithDetailsAsync(id, cancellationToken);
        if (student is null)
            return Result<StudentDto>.NotFound("Student was not found.");

        return Result<StudentDto>.Success(_mapper.Map<StudentDto>(student));
    }

    public async Task<Result<PagedResult<StudentListDto>>> GetPagedAsync(
        StudentQueryParameters query, CancellationToken cancellationToken = default)
    {
        // Make sure paging values are safe, whatever the browser sends.
        query.PageNumber = Math.Max(1, query.PageNumber);
        query.PageSize = Math.Clamp(query.PageSize, 1, StudentQueryParameters.MaxPageSize);
        query.SearchTerm = string.IsNullOrWhiteSpace(query.SearchTerm) ? null : query.SearchTerm.Trim();

        var (items, totalCount) = await _unitOfWork.Students.GetPagedAsync(query, cancellationToken);

        var dtos = _mapper.Map<List<StudentListDto>>(items);
        var paged = new PagedResult<StudentListDto>(dtos, totalCount, query.PageNumber, query.PageSize);

        return Result<PagedResult<StudentListDto>>.Success(paged);
    }

    public async Task<Result> UpdateMarksAsync(UpdateMarksDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await _marksValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return Result.Validation(validation.ToResultErrors());

        var enrollment = await _unitOfWork.Students.GetEnrollmentAsync(dto.StudentId, dto.CourseId, cancellationToken);
        if (enrollment is null)
            return Result.NotFound("This student is not enrolled in the selected course.");

        enrollment.AssignMarks(dto.Marks);   // domain rule calculates the grade

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static void Normalize(Student student)
    {
        student.FullName = student.FullName.Trim();
        student.Email = NormalizeEmail(student.Email);
        student.Phone = student.Phone.Trim();
        student.Address = string.IsNullOrWhiteSpace(student.Address) ? null : student.Address.Trim();
    }
}
