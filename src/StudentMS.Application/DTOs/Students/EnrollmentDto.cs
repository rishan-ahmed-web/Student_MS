namespace StudentMS.Application.DTOs.Students;

public class EnrollmentDto
{
    public int CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public string CourseCode { get; set; } = string.Empty;
    public int CourseCredit { get; set; }
    public decimal? Marks { get; set; }

    /// <summary>Display text such as "A+", or null if marks are not entered yet.</summary>
    public string? Grade { get; set; }
}
