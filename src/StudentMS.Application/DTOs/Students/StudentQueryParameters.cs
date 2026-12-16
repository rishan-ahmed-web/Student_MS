namespace StudentMS.Application.DTOs.Students;

public class StudentQueryParameters
{
    public const int MaxPageSize = 100;

    public string? SearchTerm { get; set; }
    public StudentSortBy SortBy { get; set; } = StudentSortBy.FullName;
    public bool SortDescending { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
