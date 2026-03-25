using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace SummerCourses.Models
{
    public class Student : IPerson
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Full Name is required. Please enter your full name.")]
        [MaxLength(40,ErrorMessage = "Full Name cannot exceed 40 characters.")]
        [MinLength(15,ErrorMessage = "Full Name must be at least 15 characters long.")]
        public string FullName { get; set; }
        [Required(ErrorMessage = "Phone Number is required. Please enter your Phone Number.")]
        [MaxLength(11, ErrorMessage = "Phone number cannot exceed 11 digits.\r\n")]
        [MinLength(11, ErrorMessage = "Phone number must be exactly 11 digits.\r\n")]
        [Phone(ErrorMessage = "Please enter a valid phone number.\r\n")]
        public string Phone { get; set; }
        [Required(ErrorMessage = "Email is required. Please enter your email address.")]
        [EmailAddress(ErrorMessage= "Please enter a valid email address.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Date Of Birth is required. Please enter your Date Of Birth.")]
        [DisplayName("Date Of Birth")]
        public DateTime DateOfBirth { get; set; }
        [Required(ErrorMessage = "Gender is required. Please select your gender.")]
        public string Gender { get; set; }
        [Required(ErrorMessage = "Level is required. Please select Your Level.")]
        public string Level { get; set; }
        [Required(ErrorMessage = "Score is required. Please enter a score between 0 and 100.")]
        [Range(0,100,ErrorMessage = "Score must be between 0 and 100.")]
        public double Score { get; set; }
        public string? PhotoPath { get; set; }
        [ValidateNever]
        [NotMapped]
        public IFormFile? PhotoFile { get; set; }
        [DisplayName("Course")]
        [Required(ErrorMessage = "Course Id is required. Please enter the Course Id.")]
        public int CourseId { get; set; }
        [ValidateNever]
        [DeleteBehavior(DeleteBehavior.NoAction)]
        public Course Course { get; set; }
    }
}
