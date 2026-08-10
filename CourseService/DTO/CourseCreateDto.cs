using System.ComponentModel.DataAnnotations;

namespace CourseService.DTOs
{
    public class CourseCreateDto
    {
        [Required]
        [StringLength(100)]
        public string CourseName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Instructor { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Department { get; set; } = string.Empty;

        [Range(1, 6)]
        public int CreditHours { get; set; }
    }
}