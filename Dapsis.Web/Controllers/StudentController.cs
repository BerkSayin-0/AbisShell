using Dapsis.Data.Contexts;
using Dapsis.Domain.Entities;
using Dapsis.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;



namespace Dapsis.Web.Controllers
{
    public class StudentController : Controller
    {
        private readonly DapsisDbContext _context;

        public StudentController(DapsisDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var students = await _context.Students
                .Include(s => s.StudentCourses)
                    .ThenInclude(sc => sc.Course)
                .Include(s => s.StudentCourses)
                    .ThenInclude(sc => sc.Teacher) 
                .ToListAsync();

            return View(students);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseTeacherSelectionViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.Name) || string.IsNullOrWhiteSpace(model.SurName) || model.SelectedCourseTeacherPairs == null)
            {
                return BadRequest("Eksik bilgi gönderildi.");
            }

            var student = new Student
            {
                Name = model.Name,
                SurName = model.SurName,
                StudentCourses = new List<StudentCourse>()
            };

            foreach (var pair in model.SelectedCourseTeacherPairs)
            {
                var parts = pair.Split('-');
                if (parts.Length != 2) continue;

                int courseId = int.Parse(parts[0]);
                int teacherId = int.Parse(parts[1]);

                student.StudentCourses.Add(new StudentCourse
                {
                    CourseId = courseId,
                    TeacherId = teacherId,
                    Student = student
                });
            }

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public IActionResult Create()
        {
            var courses = _context.Courses
                .Include(c => c.CourseTeachers)
                    .ThenInclude(ct => ct.Teacher)
                .ToList();

            var model = new CourseTeacherSelectionViewModel
            {
                AvailableCourseTeachers = courses
                    .SelectMany(c => c.CourseTeachers.Select(ct => new SelectListItem
                    {
                        Text = $"{c.Title} - {ct.Teacher.FullName}",
                        Value = $"{ct.CourseId}-{ct.TeacherId}"
                    }))
                    .ToList()
            };

            return View(model);
        }






        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students
                .Include(s => s.StudentCourses)
                    .ThenInclude(sc => sc.Course)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null) return NotFound();

            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students
                .Include(s => s.StudentCourses)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var student = await _context.Students
                .Include(s => s.StudentCourses)
                .ThenInclude(sc => sc.Teacher)
                .Include(s => s.StudentCourses)
                .ThenInclude(sc => sc.Course)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null) return NotFound();

            var courses = _context.Courses
                .Include(c => c.CourseTeachers)
                    .ThenInclude(ct => ct.Teacher)
                .ToList();

            var viewModel = new CourseTeacherSelectionViewModel
            {
                Name = student.Name,
                SurName = student.SurName,
                SelectedCourseTeacherPairs = student.StudentCourses
                    .Select(sc => $"{sc.CourseId}-{sc.TeacherId}")
                    .ToList(),
                AvailableCourseTeachers = courses.SelectMany(c => c.CourseTeachers.Select(ct => new SelectListItem
                {
                    Text = $"{c.Title} - {ct.Teacher.FullName}",
                    Value = $"{ct.CourseId}-{ct.TeacherId}"
                })).ToList()
            };

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CourseTeacherSelectionViewModel model)
        {
            var student = await _context.Students
                .Include(s => s.StudentCourses)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null) return NotFound();

            student.Name = model.Name;
            student.SurName = model.SurName;
            student.StudentCourses.Clear();

            foreach (var pair in model.SelectedCourseTeacherPairs)
            {
                var parts = pair.Split('-');
                if (parts.Length != 2) continue;

                int courseId = int.Parse(parts[0]);
                int teacherId = int.Parse(parts[1]);

                student.StudentCourses.Add(new StudentCourse
                {
                    StudentId = student.Id,
                    CourseId = courseId,
                    TeacherId = teacherId
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    }
}
