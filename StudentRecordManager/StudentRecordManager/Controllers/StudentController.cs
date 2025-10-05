using Microsoft.AspNetCore.Mvc;
using StudentRecordManager.Data;
using StudentRecordManager.Models;
using Microsoft.EntityFrameworkCore;

namespace StudentRecordManager.Controllers
{
    public class StudentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Student/Index
        public async Task<IActionResult> Index()
        {
            try
            {
                var students = await _context.Students
                    .OrderBy(s => s.StudentId)
                    .ToListAsync();

                return View(students);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error retrieving students: {ex.Message}";
                return View(new List<Student>());
            }
        }

        // GET: Student/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(m => m.StudentId == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }
    }
}