using Dapsis.Data.Contexts;
using Dapsis.Domain.Entities;
using Dapsis.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Dapsis.Web.Controllers
{
    public class TeacherController : Controller
    {
        private readonly DapsisDbContext _context;

        public TeacherController(DapsisDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var teachers = await _context.Teachers
                .Include(t => t.CourseTeachers)
                    .ThenInclude(ct => ct.Course)
                .ToListAsync();

            return View(teachers);
        }


        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Teacher teacher)
        {
            if (ModelState.IsValid)
            {
                _context.Teachers.Add(teacher);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(teacher);
        }


        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null) return NotFound();

            return View(teacher);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Teacher teacher)
        {
            if (id != teacher.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(teacher);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(teacher);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null) return NotFound();

            return View(teacher);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher != null)
            {
                _context.Teachers.Remove(teacher);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> AssignCourses(int id)
        {
            var teacher = await _context.Teachers
                .Include(t => t.CourseTeachers)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (teacher == null) return NotFound();

            var model = new TeacherCourseAssignmentViewModel
            {
                TeacherId = teacher.Id,
                TeacherName = teacher.FullName,
                AllCourses = _context.Courses
                    .Select(c => new SelectListItem
                    {
                        Value = c.Id.ToString(),
                        Text = c.Title
                    }).ToList(),
                SelectedCourseIds = teacher.CourseTeachers.Select(ct => ct.CourseId).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignCourses(TeacherCourseAssignmentViewModel model)
        {
            var teacher = await _context.Teachers
                .Include(t => t.CourseTeachers)
                .FirstOrDefaultAsync(t => t.Id == model.TeacherId);

            if (teacher == null) return NotFound();

            // Önceki eşleşmeleri temizle
            teacher.CourseTeachers.Clear();

            // Yeni eşleşmeleri ekle
            foreach (var courseId in model.SelectedCourseIds)
            {
                teacher.CourseTeachers.Add(new CourseTeacher
                {
                    CourseId = courseId,
                    TeacherId = teacher.Id
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }



    }
}
