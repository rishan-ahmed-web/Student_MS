using StudentMS.Domain.Enums;

namespace StudentMS.Application.DTOs.Students;

/// <summary>Fields shared by the Create and Update student forms.</summary>
public abstract class StudentInputDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string? Address { get; set; }
    public DateTime EnrollmentDate { get; set; }
    public int DepartmentId { get; set; }
}
