using Course_Enrollment_System.Models;
using Microsoft.AspNetCore.Mvc;

namespace Course_Enrollment_System.Controllers
{
    public class CoursesController : Controller
    {
        public static readonly List<Course> Course = new List<Course>
    {
        new Course { CourseId=1, Title="Intro to Programming", Code="CS101", Credits=3, Instructor="Dr. Khan", IsOpen=true },
        new Course { CourseId=2, Title="Data Structures", Code="CS201", Credits=4, Instructor="Prof. Ali", IsOpen=true },
        new Course { CourseId=3, Title="Database Systems", Code="CS301", Credits=3, Instructor="Dr. Fatima", IsOpen=false },
        new Course { CourseId=4, Title="Operating Systems", Code="CS401", Credits=4, Instructor="Prof. Ahmed", IsOpen=true },
        new Course { CourseId=5, Title="Environmental Policy", Code="EN101", Credits=2, Instructor="Dr. Raza", IsOpen=false },
        new Course { CourseId=6, Title="Algorithms", Code="CS501", Credits=3, Instructor="Dr. Maheer", IsOpen=true }
    };

        public IActionResult Index() => View(Course);

        public IActionResult Details(string code)
        {
            var course = Course.FirstOrDefault(c => c.Code == code);
            if (course == null) return NotFound();
            return View(course);
        }
    }
}