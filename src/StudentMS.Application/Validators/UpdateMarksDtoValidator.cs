using FluentValidation;
using StudentMS.Application.DTOs.Students;
using StudentMS.Domain.Rules;

namespace StudentMS.Application.Validators;

public class UpdateMarksDtoValidator : AbstractValidator<UpdateMarksDto>
{
    public UpdateMarksDtoValidator()
    {
        RuleFor(x => x.StudentId).GreaterThan(0);
        RuleFor(x => x.CourseId).GreaterThan(0);

        RuleFor(x => x.Marks)
            .InclusiveBetween(GradeCalculator.MinMarks, GradeCalculator.MaxMarks)
            .WithMessage("Marks must be between 0 and 100.");
    }
}
