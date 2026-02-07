using System.ComponentModel.DataAnnotations;

namespace StudentSystem.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        public string CourseCode { get; set; } = string.Empty;

        [Required]
        public string CourseTitle { get; set; } = string.Empty;

        public int CreditUnit { get; set; }

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
