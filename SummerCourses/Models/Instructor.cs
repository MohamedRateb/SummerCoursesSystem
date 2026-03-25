using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace SummerCourses.Models
{
    public class Instructor:IPerson
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Full Name is required. Please enter your full name.")]
        [MaxLength(40, ErrorMessage = "Full Name cannot exceed 40 characters.")]
        [MinLength(15, ErrorMessage = "Full Name must be at least 15 characters long.")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "Phone Number is required. Please enter your Phone Number.")]
        [MaxLength(11, ErrorMessage = "Phone number cannot exceed 11 digits.\r\n")]
        [MinLength(11, ErrorMessage = "Phone number must be exactly 11 digits.\r\n")]
        [Phone(ErrorMessage = "Please enter a valid phone number.\r\n")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Email is required. Please enter your email address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Date Of Birth is required. Please enter your Date Of Birth.")]
        [DisplayName("Date Of Birth")]
        public DateTime DateOfBirth { get; set; }
        [Required(ErrorMessage = "Gender is required. Please select your gender.")]
        public string Gender { get; set; }
        [DisplayName("Number Of Courses")]
        public int CoursesTaught { get; set; }
        [Required(ErrorMessage = "Salary is required. Please enter a salary between 5_000 and 50_000.")]
        [Range(5000,50000,ErrorMessage = "Salary must be between 5_000 and 50_000.")]
        public float Salary { get; set; }
        [Required(ErrorMessage = "Job Rank is required. Please select a job rank.")]
        public string JobRank { get; set; }
        [Required(ErrorMessage = "Department Id is required. Please enter the Department Id.")]
        [DisplayName("Department")]
        public int DepartmentId { get; set; }
        [ValidateNever]
        [NotMapped]
        public IFormFile? PhotoFile { get; set; }
        public string? PhotoPath { get; set; }
        [ValidateNever]
        public List<Course> Courses { get; set; }
        [ValidateNever]
        [DeleteBehavior(DeleteBehavior.NoAction)]
        public Department Department { get; set; }
    }
}
