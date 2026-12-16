namespace StudentMS.Application.DTOs.Students;

public class UpdateMarksDto
{
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public decimal Marks { get; set; }
}
