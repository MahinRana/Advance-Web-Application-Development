using System.ComponentModel.DataAnnotations;

namespace Course_Enrollment_System.Models
{
    public class EnrolmentApplication
    {
        [Display(Name = "Application ID")]
        public int ApplicationId { get; set; }

        [Required, StringLength(80, MinimumLength = 3)]
        [Display(Name = "Student Name")]
        public string StudentName { get; set; }

        [Required, EmailAddress]
        [Display(Name = "Student Email")]
        public string StudentEmail { get; set; }

        [Required, RegularExpression(@"STU\d{5}")]
        [Display(Name = "Student ID")]
        public string StudentId { get; set; }

        [Required]
        [Display(Name = "Course Code")]
        public string CourseCode { get; set; }

        [Required, DataType(DataType.Date)]
        [Display(Name = "Preferred Start Date")]
        public DateTime PreferredStartDate { get; set; }

        [Required]
        [Display(Name = "Study Mode")]
        public string StudyMode { get; set; }

        [Required, StringLength(500, MinimumLength = 50)]
        [Display(Name = "Personal Statement")]
        public string PersonalStatement { get; set; }

        [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to the terms.")]
        [Display(Name = "Agreed to Terms")]
        public bool AgreedToTerms { get; set; }
    }
}
