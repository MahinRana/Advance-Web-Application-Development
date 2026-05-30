using System.ComponentModel.DataAnnotations;

namespace Course_Enrollment_System.Models
{
    public class Course
    {
        [Display(Name = "Course ID")]
        public int CourseId { get; set; }

        [Required, StringLength(120, MinimumLength = 5)]
        [Display(Name = "Course Title")]
        public string Title { get; set; }

        [Required, RegularExpression(@"[A-Z]{2,4}\d{3}")]
        [Display(Name = "Course Code")]
        public string Code { get; set; }

        [Required, Range(1, 6)]
        [Display(Name = "Credits")]
        public int Credits { get; set; }

        [Required, StringLength(80)]
        [Display(Name = "Instructor")]
        public string Instructor { get; set; }

        [Display(Name = "Open for Enrolment")]
        public bool IsOpen { get; set; }
    }
}
