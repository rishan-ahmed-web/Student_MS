using FluentValidation;
using StudentMS.Application.DTOs.Departments;

namespace StudentMS.Application.Validators;

public class UpdateDepartmentDtoValidator : AbstractValidator<UpdateDepartmentDto>
{
    public UpdateDepartmentDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Department name is required.")
            .MaximumLength(100);

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Department code is required.")
            .MaximumLength(10)
            .Matches(@"^[A-Za-z0-9\-]+$").WithMessage("Code can contain only letters, digits and hyphen.");
    }
}
