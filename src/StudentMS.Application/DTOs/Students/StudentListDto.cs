using StudentMS.Domain.Enums;

namespace StudentMS.Application.DTOs.Students;

/// <summary>Light version of a student for the list table.</summary>
public class StudentListDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public Gender Gender { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public DateTime EnrollmentDate { get; set; }
}
