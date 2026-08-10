namespace CourseService.DTOs
{
    public class CourseResponseDto
    {
        public int Id { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string Instructor { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int CreditHours { get; set; }
        public bool IsActive { get; set; }
    }
}