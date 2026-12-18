using System.ComponentModel.DataAnnotations;

namespace StudentMvcApp.Models;

public class Student
{
    public int StudentID { get; set; }

    [Required(ErrorMessage = "StudentNumber required")]
    public string StudentNumber { get; set; } = "";

    [Required(ErrorMessage = "FullName required")]
    public string FullName { get; set; } = "";

    public bool IsActive { get; set; } = true;
}