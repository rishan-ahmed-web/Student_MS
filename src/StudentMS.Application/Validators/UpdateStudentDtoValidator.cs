using FluentValidation;
using StudentMS.Application.DTOs.Students;

namespace StudentMS.Application.Validators;

public class UpdateStudentDtoValidator : StudentInputValidator<UpdateStudentDto>
{
    public UpdateStudentDtoValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
