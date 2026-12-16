using FluentValidation;
using StudentMS.Application.DTOs.Students;

namespace StudentMS.Application.Validators;

/// <summary>Rules shared by Create and Update student validators.</summary>
public abstract class StudentInputValidator<T> : AbstractValidator<T> where T : StudentInputDto
{
    protected StudentInputValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Enter a valid email address.")
            .MaximumLength(150);

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Phone is required.")
            .Matches(@"^\+?[0-9]{10,15}$").WithMessage("Phone must be 10-15 digits (optional leading +).");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Date of birth is required.")
            .LessThan(_ => DateTime.Today).WithMessage("Date of birth must be in the past.")
            .GreaterThan(new DateTime(1950, 1, 1)).WithMessage("Date of birth is not valid.");

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Select a valid gender.");

        RuleFor(x => x.Address)
            .MaximumLength(250);

        RuleFor(x => x.EnrollmentDate)
            .NotEmpty().WithMessage("Enrollment date is required.")
            .LessThanOrEqualTo(_ => DateTime.Today).WithMessage("Enrollment date cannot be in the future.");

        RuleFor(x => x.DepartmentId)
            .GreaterThan(0).WithMessage("Please select a department.");
    }
}
