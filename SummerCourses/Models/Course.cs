using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.EntityFrameworkCore;

namespace SummerCourses.Models
{
    public class Course
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Course Name is required. Please enter the course name.")]
        public string Name { get; set; }
        public string? Description { get; set; }
        [Required(ErrorMessage = "Course Level is required. Please select the course level.")]
        [DisplayName("Course Level")]
        public string CourseLevel { get; set; }
        [Required(ErrorMessage = "Course Duration is required. Please  the Duration.")]
        
        public int Duration { get; set; }
        [DisplayName("Number Of Students")]
        public int? StudentsTaught { get; set; }
        [Required(ErrorMessage = "Instructor Id is required. Please Select the Instructor .")]
        [DisplayName("Instructor")]
        public int? InstructorId { get; set; }
        [ValidateNever]
        public List<Student> Students { get; set; }
        [ValidateNever]
        [DeleteBehavior(DeleteBehavior.NoAction)]
        public Instructor Instructor { get; set; }
    }
}
