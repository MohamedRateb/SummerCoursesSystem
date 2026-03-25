using Microsoft.EntityFrameworkCore;
using SummerCourses.Models;

namespace SummerCourses.Data
{
    
    public class ApplicationDbContext : DbContext
    {
        
        public DbSet<Student> Students {  get; set; }
        public DbSet<Course> Courses {  get; set; }
        public DbSet<Instructor> Instructors {  get; set; }
        public DbSet<Department> Departments {  get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=mohamed-rateb\\MSSQLSERVER01;Database=SummerCourses;Trusted_Connection=True;TrustServerCertificate=True");

        }
    }
}
