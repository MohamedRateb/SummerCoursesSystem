using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SummerCourses.Models
{
    public class Department
    {
        public int Id { get; set; }
        [Required(ErrorMessage= "Department Name is required. Please enter the department name.")]
        [DisplayName("Department Name")]
        public string Name { get; set; }
        [Display(Name= "Description")]
        public string? Description { get; set; }
        [Required(ErrorMessage = "Teaching Mode is required. Please select the teaching mode.")]
        [Display(Name = "Teaching Mode")]
        public string TeachingMode { get; set; }
        [DisplayName("Notes")]
        public string? Notes { get; set; }
        [DisplayName("Number of Instructors")]
        public int InstructorsTaught { get; set; }
        [ValidateNever]
        public List<Instructor> Instructors { get; set; }
    }
}
