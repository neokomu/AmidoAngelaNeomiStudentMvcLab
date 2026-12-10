using System.ComponentModel.DataAnnotations;

namespace StudentMvcLab.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public List<Course> Courses { get; set; } = new();
    }
}
