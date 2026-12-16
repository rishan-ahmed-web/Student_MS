using FluentValidation.Results;
using StudentMS.Application.Common.Models;

namespace StudentMS.Application.Common.Extensions;

public static class ValidationResultExtensions
{
    public static IReadOnlyList<ResultError> ToResultErrors(this ValidationResult validationResult) =>
        validationResult.Errors
            .Select(e => new ResultError(e.PropertyName, e.ErrorMessage))
            .ToList();
}
