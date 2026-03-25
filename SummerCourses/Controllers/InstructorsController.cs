using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SummerCourses.Data;
using SummerCourses.Models;

namespace SummerCourses.Controllers
{
    public class InstructorsController : Controller
    {
        ApplicationDbContext _context = new ApplicationDbContext();
        // Replace this line:

        // With this corrected line:
        IWebHostEnvironment webHostEnvironment;
        public InstructorsController(IWebHostEnvironment webHostEnvironment)
        {
            this.webHostEnvironment = webHostEnvironment;
        }
        /*
                public InstructorsController(ApplicationDbContext context)
                {
                    _context = context;
                }
        */
        // GET: InstructorsTaught
        public async Task<IActionResult> Index(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                var applicationDbContext = _context.Instructors.Include(i => i.Department);
                return View(await applicationDbContext.ToListAsync());
            }else
            {
                var applicationDbContext = _context.Instructors.Include(i => i.Department).Where(oo=>oo.FullName.Contains(search) || oo.Department.Name.Contains(search));
                ViewBag.searchBag = search;
                return View(await applicationDbContext.ToListAsync()); 
            }
        }

        // GET: InstructorsTaught/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var instructor = await _context.Instructors
                .Include(i => i.Department)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (instructor == null)
            {
                return NotFound();
            }

            return View(instructor);
        }

        // GET: InstructorsTaught/Create
        public IActionResult Create()
        {
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name");
            return View();
        }

        // POST: InstructorsTaught/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FullName,Phone,Email,DateOfBirth,Gender,CoursesTaught,Salary,JobRank,DepartmentId,PhotoFile")] Instructor instructor)
        {
            if (instructor.DateOfBirth.AddYears(18) > DateTime.Now)
            {
                ModelState.AddModelError("DateOfBirth", "Under 18 Years Old");
            }

            if (ModelState.IsValid)
            {
                if (instructor.PhotoFile == null)
                {
                    instructor.PhotoPath = "/Photos/No_Image_Available.png";
                }
                else
                {
                    Guid imgGuid = Guid.NewGuid();
                    string photoExtension = Path.GetExtension(instructor.PhotoFile.FileName);
                    string photoName = imgGuid + photoExtension;
                    instructor.PhotoPath = "/Photos/Instructors/" + photoName;
                    string photoFullPath = webHostEnvironment.WebRootPath + instructor.PhotoPath;

                    FileStream fileStream = new FileStream(photoFullPath, FileMode.Create);
                    instructor.PhotoFile.CopyTo(fileStream);
                    fileStream.Dispose();

                }

                /*  Department department = _context.Departments.Include(oo => oo.InstructorsTaught).FirstOrDefault(oc => oc.Id == instructor.DepartmentId);

                      department.InstructorsTaught = department.InstructorsTaught.Count + 1;
  */
                _context.Add(instructor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", instructor.DepartmentId);
            return View(instructor);
        }

        // GET: InstructorsTaught/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var instructor = await _context.Instructors.FindAsync(id);
            if (instructor == null)
            {
                return NotFound();
            }
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", instructor.DepartmentId);
            /*            ViewData["jobRank"] = new SelectList(_context.InstructorsTaught, "JobRank", "JobRank", instructor.JobRank);
            */
            return View(instructor);
        }

        // POST: InstructorsTaught/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Instructor instructor)
        {

            if (instructor.DateOfBirth.AddYears(18) > DateTime.Now)
            {
                ModelState.AddModelError("DateOfBirth", "Under 18 Years Old");
            }

            if (ModelState.IsValid)
            {
                Instructor existingInstructor = _context.Instructors.AsNoTracking().FirstOrDefault(x => x.Id == instructor.Id);

                try
                {
                    if (instructor.PhotoFile == null)
                    {
                        instructor.PhotoPath = existingInstructor.PhotoPath;
                        // هنا بنسخدم نفس الصورة فى حالة عدم اضافة صورة جديدة 
                        // كمان بنعمل حاجة اسمها NoTracking() علشان ميحصلش تضارب بين القيم
                        // 
                    }
                    else
                    {
                        if (existingInstructor.PhotoPath != "/Photos/No_Image_Available.png")
                        {
                            string oldPhotoFullPath = webHostEnvironment.WebRootPath + existingInstructor.PhotoPath;
                            System.IO.File.Delete(oldPhotoFullPath);
                            Guid imgGuid = Guid.NewGuid();
                            string photoExtension = Path.GetExtension(instructor.PhotoFile.FileName);
                            string photoName = imgGuid + photoExtension;
                            instructor.PhotoPath = "/Photos/Instructors/" + photoName;
                            string photoFullPath = webHostEnvironment.WebRootPath + instructor.PhotoPath;

                            FileStream fileStream = new FileStream(photoFullPath, FileMode.Create);
                                instructor.PhotoFile.CopyTo(fileStream);
                                fileStream.Dispose();
                            

                        }
                    }
                    _context.Update(instructor);
                    _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InstructorExists(instructor.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["DepartmentId"] = new SelectList(_context.Departments, "Id", "Name", instructor.DepartmentId);
            return View(instructor);
        }

        // GET: InstructorsTaught/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var instructor = await _context.Instructors
                .Include(i => i.Department)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (instructor == null)
            {
                return NotFound();
            }

            return View(instructor);
        }

        // POST: InstructorsTaught/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var instructor = await _context.Instructors
                  .Include(i => i.Department)
                  .Include(oc=>oc.Courses).FirstOrDefaultAsync(op=>op.Id==id);
            if (instructor.Courses.Any())
            {
                ModelState.AddModelError("", "Cannot delete this instructor because they are assigned to courses.");
                return View(instructor);
            }
            if (!instructor.PhotoPath.Contains("/Photos/No_Image_Available.png"))
            {
                string photoFullPath = webHostEnvironment.WebRootPath + instructor.PhotoPath;
                if (System.IO.File.Exists(photoFullPath))
                {
                    System.IO.File.Delete(photoFullPath);
                }
            }

            if (instructor != null)
            {
                _context.Instructors.Remove(instructor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InstructorExists(int id)
        {
            return _context.Instructors.Any(e => e.Id == id);
        }
    }
}
