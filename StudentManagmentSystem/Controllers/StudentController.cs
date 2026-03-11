using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Controllers
{
    public class StudentController : Controller
    {
        private readonly StudentDbContext _context;

        public StudentController(StudentDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            LoadDepartments();

            var students = _context.Students
                           .Include(s => s.Department)
                           .ToList();

            return View(students);
        }
        public IActionResult Create()
        {
            ViewBag.Departments = _context.Departments.ToList();
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Add(student);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }
            ViewBag.Departments = _context.Departments.ToList();

            return View(student);
        }
        public IActionResult Details(int id)
        {
            if (id <= 0)
            {
                return BadRequest();
            }

            var student = _context.Students
                            .Include(s => s.Department)
                            .FirstOrDefault(s => s.StudentId == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }
        public ActionResult<Student> GetStudent(int id)
        {
            var student = _context.Students.Find(id);

            if (student == null)
            {
                return NotFound();
            }

            return student;
        }
        public JsonResult JsonData()
        {
            var students = _context.Students.ToList();
            return Json(students);
        }
        public ContentResult Message()
        {
            return Content("Student registered successfully");
        }
        public IActionResult RedirectToDepartment()
        {
            return Redirect("/Department/Index");
        }
        public IActionResult Edit(int id)
        {
            var student = _context.Students
                            .FirstOrDefault(s => s.StudentId == id);

            if (student == null)
            {
                return NotFound();
            }

            ViewBag.Departments = _context.Departments.ToList();

            return View(student);
        }
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Students.Update(student);
                _context.SaveChanges();

                return RedirectToAction("Index");
            }

            ViewBag.Departments = _context.Departments.ToList();
            return View(student);
        }
        public IActionResult Delete(int id)
        {
            var student = _context.Students
                            .FirstOrDefault(s => s.StudentId == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _context.Students.Find(id);

            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult Search(string name)
        {
            LoadDepartments();

            var students = _context.Students
                .Include(s => s.Department)
                .Where(s => string.IsNullOrEmpty(name) || s.Name.Contains(name))
                .ToList();

            return View("Index", students);
        }
        public IActionResult FilterByDepartment(int departmentId)
        {
            LoadDepartments();

            var students = _context.Students
                .Include(s => s.Department)
                .Where(s => s.DepartmentId == departmentId)
                .ToList();

            return View("Index", students);
        }
        private void LoadDepartments()
        {
            ViewBag.Departments = _context.Departments.ToList();
        }

    }
}