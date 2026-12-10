using System.ComponentModel.DataAnnotations;

namespace StudentMvcLab.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 120)]
        public int Age { get; set; }

        [Display(Name = "Program")]
        public string? Course { get; set; }

        public List<Enrollment> Enrollments { get; set; } = new();
    }
}
