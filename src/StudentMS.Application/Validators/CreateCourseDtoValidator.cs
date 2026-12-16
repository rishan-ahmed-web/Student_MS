using FluentValidation;
using StudentMS.Application.DTOs.Courses;

namespace StudentMS.Application.Validators;

public class CreateCourseDtoValidator : AbstractValidator<CreateCourseDto>
{
    public CreateCourseDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Course title is required.")
            .MaximumLength(150);

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Course code is required.")
            .MaximumLength(20)
            .Matches(@"^[A-Za-z0-9\-]+$").WithMessage("Code can contain only letters, digits and hyphen.");

        RuleFor(x => x.Credit)
            .InclusiveBetween(1, 10).WithMessage("Credit must be between 1 and 10.");
    }
}
