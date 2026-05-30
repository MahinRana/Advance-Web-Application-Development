using Course_Enrollment_System.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Course_Enrollment_System.Controllers
{
    public class EnrolmentController : Controller
    {
        private static readonly List<Course> Courses = CoursesController.Course;

        [HttpGet]
        public IActionResult Apply(string courseCode)
        {
            var model = new EnrolmentApplication { CourseCode = courseCode };
            ViewBag.StudyModes = new SelectList(new[] { "Full-Time", "Part-Time", "Online" });
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Apply(EnrolmentApplication application)
        {
            if (!Courses.Any(c => c.Code == application.CourseCode))
                ModelState.AddModelError("CourseCode", "Selected course does not exist.");

            if (application.PreferredStartDate < DateTime.Today)
                ModelState.AddModelError("PreferredStartDate", "Start date cannot be in the past.");

            if (ModelState.IsValid)
            {
                var courseTitle = Courses.First(c => c.Code == application.CourseCode).Title;
                TempData["StudentName"] = application.StudentName;
                TempData["CourseTitle"] = courseTitle;
                return RedirectToAction("Confirmation");
            }

            ViewBag.StudyModes = new SelectList(new[] { "Full-Time", "Part-Time", "Online" });
            return View(application);
        }

        public IActionResult Confirmation()
        {
            ViewBag.StudentName = TempData["StudentName"];
            ViewBag.CourseTitle = TempData["CourseTitle"];
            return View();
        }
    }

}
