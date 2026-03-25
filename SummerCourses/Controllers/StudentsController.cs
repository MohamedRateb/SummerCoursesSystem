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
    public class StudentsController : Controller
    {
        /*private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }*/
        ApplicationDbContext _context=new ApplicationDbContext();
        IWebHostEnvironment webHostEnvironment;

        public string? Null { get; private set; }

        public StudentsController(IWebHostEnvironment webHostEnvironment)
        {
            this.webHostEnvironment = webHostEnvironment;
        }

        // GET: Students
        public async Task<IActionResult> Index(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                var applicationDbContext = _context.Students.Include(i => i.Course);
                return View(await applicationDbContext.ToListAsync());
            }
            else
            {
                var applicationDbContext = _context.Students.Include(i => i.Course).Where(oo => oo.FullName.Contains(search) || oo.Course.Name.Contains(search));
                ViewBag.searchBag = search;
                return View(await applicationDbContext.ToListAsync());
            }
        }

        // GET: Students/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .Include(s => s.Course)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            ViewBag.Course = new SelectList(_context.Courses, "Id", "Name");
            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "CourseLevel");
            return View();
        }

        // POST: Students/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create( Student student)
        {
            if (student.DateOfBirth.AddYears(18) > DateTime.Now)
            {
                ModelState.AddModelError("DateOfBirth", "Under 18 Years Old");
            }
            if (ModelState.IsValid)
            {
                if (student.PhotoFile == null)
                {
                    student.PhotoPath = "/Photos/No_Image_Available.png";
                }
                else
                {
                    Guid imgGuid = Guid.NewGuid();
                    string photoExtension = Path.GetExtension(student.PhotoFile.FileName);
                    string photoName = imgGuid + photoExtension;
                    student.PhotoPath = "/Photos/Students/" + photoName;
                    string photoFullPath = webHostEnvironment.WebRootPath + student.PhotoPath;

                    FileStream fileStream = new FileStream(photoFullPath, FileMode.Create);
                    student.PhotoFile.CopyTo(fileStream);
                    fileStream.Dispose();

                }
                _context.Add(student);
                _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Course = new SelectList(_context.Courses, "Id", "Name");
            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "CourseLevel", student.CourseId);
            return View(student);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "Name", student.CourseId);
            return View(student);
        }

        // POST: Students/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    Student existingStudent = _context.Students.AsNoTracking().Include(pp => pp.Course).FirstOrDefault(oo=>oo.Id==student.Id);
                    if (student.PhotoFile == null)
                    {
                        student.PhotoPath = existingStudent.PhotoPath;
                        
                    }
                    else
                    {
                        if (existingStudent.PhotoPath != "/Photos/No_Image_Available.png" && existingStudent.PhotoPath != Null)
                        {
                            string oldPhotoFullPath = webHostEnvironment.WebRootPath + existingStudent.PhotoPath;
                            System.IO.File.Delete(oldPhotoFullPath);
                        }
                            Guid imgGuid = Guid.NewGuid();
                            string photoExtension = Path.GetExtension(student.PhotoFile.FileName);
                            string photoName = imgGuid + photoExtension;
                            student.PhotoPath = "/Photos/Students/" + photoName;
                            string photoFullPath = webHostEnvironment.WebRootPath + student.PhotoPath;

                            FileStream fileStream = new FileStream(photoFullPath, FileMode.Create);
                            student.PhotoFile.CopyTo(fileStream);
                            fileStream.Dispose();


                        
                    }
                    _context.Update(student);
                 await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.Id))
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
            ViewData["CourseId"] = new SelectList(_context.Courses, "Id", "CourseLevel", student.CourseId);
            return View(student);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .Include(s => s.Course)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.Include(mo=>mo.Course).FirstOrDefaultAsync(oc=>oc.Id==id);          
            if (!student.PhotoPath.Contains("/Photos/No_Image_Available.png"))
            {
                string photoFullPath = webHostEnvironment.WebRootPath + student.PhotoPath;
                if (System.IO.File.Exists(photoFullPath))
                {
                    System.IO.File.Delete(photoFullPath);
                }
            }

            if (student != null)
            {
                _context.Students.Remove(student);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.Id == id);
        }
    }
}
