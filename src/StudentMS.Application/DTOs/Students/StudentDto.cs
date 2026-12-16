using StudentMS.Domain.Enums;

namespace StudentMS.Application.DTOs.Students;

/// <summary>Full student details (used by Details and Edit pages).</summary>
public class StudentDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string? Address { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public List<EnrollmentDto> Enrollments { get; set; } = new();
}
