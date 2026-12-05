using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.students;

public class CreateStudentDto
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;
    [Required, Phone, StringLength(50)]
    public string Phone { get; set; } = string.Empty;
    [Required, StringLength(100, MinimumLength = 1)]
    public string GroupName { get; set; } = string.Empty;
    [Required]
    public DateOnly? BirthDate { get; set; }
}
