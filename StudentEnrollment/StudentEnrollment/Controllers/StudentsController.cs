using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using StudentEnrollment.Models;

namespace StudentEnrollment.Controllers
{
    public class StudentsController : Controller
    {
        private StudentEnrollmentContext db = new StudentEnrollmentContext();

        // GET: Students
        public ActionResult Index(string searchString, string courseFilter, int? yearFilter)
        {
            var students = db.Students.Include(s => s.Enrollments.Select(e => e.Course));

            if (!String.IsNullOrEmpty(searchString))
            {
                students = students.Where(s => s.FirstName.Contains(searchString) 
                                          || s.LastName.Contains(searchString));
            }

            if (!String.IsNullOrEmpty(courseFilter))
            {
                students = students.Where(s => s.Enrollments.Any(e => e.Course.CourseCode == courseFilter));
            }

            if (yearFilter.HasValue)
            {
                students = students.Where(s => s.EnrollmentYear == yearFilter.Value);
            }

            ViewBag.Courses = new SelectList(db.Courses, "CourseCode", "CourseCode");
            ViewBag.Years = new SelectList(db.Students.Select(s => s.EnrollmentYear).Distinct());

            return View(students.ToList());
        }

        // GET: Students/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Include(s => s.Enrollments.Select(e => e.Course))
                                       .FirstOrDefault(s => s.StudentId == id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        // GET: Students/Create
        public ActionResult Create()
        {
            ViewBag.Courses = new MultiSelectList(db.Courses, "CourseId", "CourseName");
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "FirstName,LastName,Email,Phone,EnrollmentYear")] Student student, int[] selectedCourses)
        {
            if (ModelState.IsValid)
            {
                student.CreatedDate = DateTime.Now;
                db.Students.Add(student);
                db.SaveChanges();

                if (selectedCourses != null)
                {
                    foreach (var courseId in selectedCourses)
                    {
                        db.Enrollments.Add(new Enrollment
                        {
                            StudentId = student.StudentId,
                            CourseId = courseId,
                            EnrollmentDate = DateTime.Now,
                            Status = "Active"
                        });
                    }
                    db.SaveChanges();
                }

                return RedirectToAction("Index");
            }

            ViewBag.Courses = new MultiSelectList(db.Courses, "CourseId", "CourseName");
            return View(student);
        }

        // GET: Students/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Include(s => s.Enrollments)
                                       .FirstOrDefault(s => s.StudentId == id);
            if (student == null)
            {
                return HttpNotFound();
            }

            ViewBag.Courses = new MultiSelectList(db.Courses, "CourseId", "CourseName", 
                                                student.Enrollments.Select(e => e.CourseId));
            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "StudentId,FirstName,LastName,Email,Phone,EnrollmentYear,CreatedDate")] Student student, int[] selectedCourses)
        {
            if (ModelState.IsValid)
            {
                var existingStudent = db.Students.Include(s => s.Enrollments)
                                               .FirstOrDefault(s => s.StudentId == student.StudentId);

                if (existingStudent != null)
                {
                    db.Entry(existingStudent).CurrentValues.SetValues(student);

                    // Remove unselected enrollments
                    foreach (var enrollment in existingStudent.Enrollments.ToList())
                    {
                        if (selectedCourses == null || !selectedCourses.Contains(enrollment.CourseId))
                        {
                            db.Enrollments.Remove(enrollment);
                        }
                    }

                    // Add new enrollments
                    if (selectedCourses != null)
                    {
                        foreach (var courseId in selectedCourses)
                        {
                            if (!existingStudent.Enrollments.Any(e => e.CourseId == courseId))
                            {
                                db.Enrollments.Add(new Enrollment
                                {
                                    StudentId = student.StudentId,
                                    CourseId = courseId,
                                    EnrollmentDate = DateTime.Now,
                                    Status = "Active"
                                });
                            }
                        }
                    }

                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }

            ViewBag.Courses = new MultiSelectList(db.Courses, "CourseId", "CourseName", selectedCourses);
            return View(student);
        }

        // GET: Students/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Include(s => s.Enrollments.Select(e => e.Course))
                                       .FirstOrDefault(s => s.StudentId == id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Student student = db.Students.Find(id);
            db.Students.Remove(student);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}