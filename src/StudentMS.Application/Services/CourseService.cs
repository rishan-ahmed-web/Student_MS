using AutoMapper;
using FluentValidation;
using StudentMS.Application.Common.Extensions;
using StudentMS.Application.Common.Interfaces;
using StudentMS.Application.Common.Models;
using StudentMS.Application.DTOs.Courses;
using StudentMS.Application.Services.Interfaces;
using StudentMS.Domain.Entities;

namespace StudentMS.Application.Services;

public class CourseService : ICourseService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateCourseDto> _createValidator;
    private readonly IValidator<UpdateCourseDto> _updateValidator;

    public CourseService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IValidator<CreateCourseDto> createValidator,
        IValidator<UpdateCourseDto> updateValidator)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<IReadOnlyList<CourseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var courses = await _unitOfWork.Courses.GetAllAsync(cancellationToken);
        return _mapper.Map<List<CourseDto>>(courses.OrderBy(c => c.Title));
    }

    public async Task<Result<CourseDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(id, cancellationToken);
        if (course is null)
            return Result<CourseDto>.NotFound("Course was not found.");

        return Result<CourseDto>.Success(_mapper.Map<CourseDto>(course));
    }

    public async Task<Result<int>> CreateAsync(CreateCourseDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await _createValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return Result<int>.Validation(validation.ToResultErrors());

        var code = dto.Code.Trim().ToUpperInvariant();
        if (await _unitOfWork.Courses.AnyAsync(c => c.Code == code, cancellationToken))
            return Result<int>.Conflict("A course with this code already exists.", nameof(dto.Code));

        var course = _mapper.Map<Course>(dto);
        course.Title = course.Title.Trim();
        course.Code = code;

        await _unitOfWork.Courses.AddAsync(course, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<int>.Success(course.Id);
    }

    public async Task<Result> UpdateAsync(UpdateCourseDto dto, CancellationToken cancellationToken = default)
    {
        var validation = await _updateValidator.ValidateAsync(dto, cancellationToken);
        if (!validation.IsValid)
            return Result.Validation(validation.ToResultErrors());

        var course = await _unitOfWork.Courses.GetByIdAsync(dto.Id, cancellationToken);
        if (course is null)
            return Result.NotFound("Course was not found.");

        var code = dto.Code.Trim().ToUpperInvariant();
        if (await _unitOfWork.Courses.AnyAsync(c => c.Code == code && c.Id != dto.Id, cancellationToken))
            return Result.Conflict("Another course already uses this code.", nameof(dto.Code));

        _mapper.Map(dto, course);
        course.Title = course.Title.Trim();
        course.Code = code;

        _unitOfWork.Courses.Update(course);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var course = await _unitOfWork.Courses.GetByIdAsync(id, cancellationToken);
        if (course is null)
            return Result.NotFound("Course was not found.");

        if (await _unitOfWork.Enrollments.AnyAsync(e => e.CourseId == id, cancellationToken))
            return Result.Conflict("Students are enrolled in this course, so it cannot be deleted.");

        course.IsDeleted = true;   // soft delete

        _unitOfWork.Courses.Update(course);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
