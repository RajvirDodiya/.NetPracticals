using System.ComponentModel.DataAnnotations;

namespace StudentCourseRegistrationSystem.Models
{
    public class Student
    {
        [Display(Name = "Student ID")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Student Name is required.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Invalid Name! Name must be between 2 and 50 characters.")]
        [RegularExpression(@"^[a-zA-Z\s\.]+$", ErrorMessage = "Invalid Name! Name should only contain letters and spaces.")]
        [Display(Name = "Full Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email Address is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email! Please enter a valid email address (e.g., student@example.com).")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Invalid Course! Please select a course.")]
        [StringLength(50, ErrorMessage = "Course name cannot exceed 50 characters.")]
        [Display(Name = "Course Name")]
        public string Course { get; set; } = string.Empty;

        [Required(ErrorMessage = "Semester is required.")]
        [Range(1, 8, ErrorMessage = "Invalid Semester! Semester must be between 1 and 8.")]
        [Display(Name = "Semester")]
        public int? Semester { get; set; }
    }
}
