namespace StudentMS.Application.Common.Models;

public enum ErrorType
{
    None = 0,
    Validation = 1,
    NotFound = 2,
    Conflict = 3
}

/// <summary>One error. Field is the property name (empty for general errors).</summary>
public sealed record ResultError(string Field, string Message);

/// <summary>Result for operations that return no value.</summary>
public sealed class Result
{
    private Result(bool isSuccess, ErrorType errorType, IReadOnlyList<ResultError> errors)
    {
        IsSuccess = isSuccess;
        ErrorType = errorType;
        Errors = errors;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public ErrorType ErrorType { get; }
    public IReadOnlyList<ResultError> Errors { get; }
    public string ErrorMessage => string.Join(" ", Errors.Select(e => e.Message));

    public static Result Success() =>
        new(true, ErrorType.None, Array.Empty<ResultError>());

    public static Result Validation(IReadOnlyList<ResultError> errors) =>
        new(false, ErrorType.Validation, errors);

    public static Result NotFound(string message, string field = "") =>
        new(false, ErrorType.NotFound, new[] { new ResultError(field, message) });

    public static Result Conflict(string message, string field = "") =>
        new(false, ErrorType.Conflict, new[] { new ResultError(field, message) });
}

/// <summary>Result for operations that return a value.</summary>
public sealed class Result<T>
{
    private Result(bool isSuccess, T? value, ErrorType errorType, IReadOnlyList<ResultError> errors)
    {
        IsSuccess = isSuccess;
        Value = value;
        ErrorType = errorType;
        Errors = errors;
    }

    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public T? Value { get; }
    public ErrorType ErrorType { get; }
    public IReadOnlyList<ResultError> Errors { get; }
    public string ErrorMessage => string.Join(" ", Errors.Select(e => e.Message));

    public static Result<T> Success(T value) =>
        new(true, value, ErrorType.None, Array.Empty<ResultError>());

    public static Result<T> Validation(IReadOnlyList<ResultError> errors) =>
        new(false, default, ErrorType.Validation, errors);

    public static Result<T> NotFound(string message, string field = "") =>
        new(false, default, ErrorType.NotFound, new[] { new ResultError(field, message) });

    public static Result<T> Conflict(string message, string field = "") =>
        new(false, default, ErrorType.Conflict, new[] { new ResultError(field, message) });
}
