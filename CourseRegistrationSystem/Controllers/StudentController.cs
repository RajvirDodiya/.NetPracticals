using Microsoft.AspNetCore.Mvc;
using StudentCourseRegistrationSystem.Models;

namespace StudentCourseRegistrationSystem.Controllers
{
    public class StudentController : Controller
    {
        // In-memory list to store registered students (as per project specification)
        private static readonly List<Student> _students = new List<Student>
        {
            new Student
            {
                Id = 1,
                Name = "Aarav Sharma",
                Email = "aarav.sharma@marwadiuniversity.ac.in",
                Course = "B.Tech Computer Engineering",
                Semester = 5
            },
            new Student
            {
                Id = 2,
                Name = "Priya Patel",
                Email = "priya.patel@marwadiuniversity.ac.in",
                Course = "B.Tech Information Technology",
                Semester = 5
            }
        };

        // GET: /Student or /Student/Index
        // Displays list of all registered students
        public IActionResult Index()
        {
            return View(_students);
        }

        // GET: /Student/Create
        // Displays the empty student registration form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Student/Create
        // Handles form submission, performs validation, and adds student if valid
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Student student)
        {
            // Check for duplicate email
            if (!string.IsNullOrWhiteSpace(student.Email) && 
                _students.Any(s => s.Email.Equals(student.Email.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(nameof(student.Email), "Invalid Email! A student with this email address is already registered.");
            }

            if (ModelState.IsValid)
            {
                // Auto-generate unique ID
                student.Id = _students.Count > 0 ? _students.Max(s => s.Id) + 1 : 1;
                student.Name = student.Name.Trim();
                student.Email = student.Email.Trim();
                _students.Add(student);

                TempData["SuccessMessage"] = $"Student '{student.Name}' registered successfully!";
                return RedirectToAction(nameof(Index));
            }

            // If model validation fails, redisplay form with error messages
            return View(student);
        }

        // GET: /Student/Details/{id}
        // Displays full details of a specific student
        public IActionResult Details(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // GET: /Student/Edit/{id}
        // Displays form pre-populated with student data for editing
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: /Student/Edit/{id}
        // Saves updated student information
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Student student)
        {
            if (id != student.Id)
            {
                return BadRequest();
            }

            // Check for duplicate email across other students
            if (!string.IsNullOrWhiteSpace(student.Email) && 
                _students.Any(s => s.Id != student.Id && s.Email.Equals(student.Email.Trim(), StringComparison.OrdinalIgnoreCase)))
            {
                ModelState.AddModelError(nameof(student.Email), "Invalid Email! Another student is already registered with this email address.");
            }

            if (ModelState.IsValid)
            {
                var existingStudent = _students.FirstOrDefault(s => s.Id == id);
                if (existingStudent == null)
                {
                    return NotFound();
                }

                existingStudent.Name = student.Name.Trim();
                existingStudent.Email = student.Email.Trim();
                existingStudent.Course = student.Course;
                existingStudent.Semester = student.Semester;

                TempData["SuccessMessage"] = $"Student '{student.Name}' updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            return View(student);
        }

        // GET: /Student/Delete/{id}
        // Displays delete confirmation page
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: /Student/Delete/{id}
        // Deletes the student record from the in-memory list
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                _students.Remove(student);
                TempData["SuccessMessage"] = $"Student '{student.Name}' deleted successfully!";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
