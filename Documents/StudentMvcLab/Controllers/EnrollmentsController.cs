using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentMvcLab.Data;
using StudentMvcLab.Models;

namespace StudentMvcLab.Controllers
{
    public class EnrollmentsController : Controller
    {
        private readonly AppDbContext _context;
        public EnrollmentsController(AppDbContext context) => _context = context;

        public async Task<IActionResult> Index()
            => View(await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course).ThenInclude(c => c!.Department)
                .ToListAsync());

        private async Task LoadLists(int? studentId = null, int? courseId = null)
        {
            ViewBag.Students = new SelectList(await _context.Students.ToListAsync(), "Id", "Name", studentId);
            ViewBag.Courses = new SelectList(await _context.Courses.ToListAsync(), "Id", "Title", courseId);
        }

        public async Task<IActionResult> Create()
        {
            await LoadLists();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("StudentId,CourseId")] Enrollment enrollment)
        {
            if (!ModelState.IsValid)
            {
                await LoadLists(enrollment.StudentId, enrollment.CourseId);
                return View(enrollment);
            }
            _context.Add(enrollment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null) return NotFound();
            await LoadLists(enrollment.StudentId, enrollment.CourseId);
            return View(enrollment);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StudentId,CourseId")] Enrollment enrollment)
        {
            if (id != enrollment.Id) return NotFound();
            if (!ModelState.IsValid)
            {
                await LoadLists(enrollment.StudentId, enrollment.CourseId);
                return View(enrollment);
            }
            _context.Update(enrollment);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var enrollment = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == id);
            return enrollment == null ? NotFound() : View(enrollment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment != null)
            {
                _context.Enrollments.Remove(enrollment);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
