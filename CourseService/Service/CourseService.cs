using CourseService.DTOs;
using CourseService.Models;

namespace CourseService.Services
{
    public class CourseService : ICourseService
    {
        private static readonly List<Course> Courses = new()
        {
            new Course
            {
                Id = 1,
                CourseName = "Object Oriented Programming",
                Instructor = "Dr. Ahmed Khan",
                Department = "Computer Science",
                CreditHours = 3,
                IsActive = true
            },
            new Course
            {
                Id = 2,
                CourseName = "Database Systems",
                Instructor = "Dr. Sara Ahmed",
                Department = "Software Engineering",
                CreditHours = 3,
                IsActive = true
            }
        };

        private static int _nextId = 3;

        public List<CourseResponseDto> GetAllCourses()
        {
            return Courses.Select(MapToResponse).ToList();
        }

        public CourseResponseDto? GetCourseById(int id)
        {
            var course = Courses.FirstOrDefault(c => c.Id == id);

            return course == null ? null : MapToResponse(course);
        }

        public CourseResponseDto CreateCourse(CourseCreateDto dto)
        {
            var course = new Course
            {
                Id = _nextId++,
                CourseName = dto.CourseName,
                Instructor = dto.Instructor,
                Department = dto.Department,
                CreditHours = dto.CreditHours,
                IsActive = true
            };

            Courses.Add(course);

            return MapToResponse(course);
        }

        public CourseResponseDto? UpdateCourse(int id, CourseUpdateDto dto)
        {
            var course = Courses.FirstOrDefault(c => c.Id == id);

            if (course == null)
                return null;

            course.CourseName = dto.CourseName;
            course.Instructor = dto.Instructor;
            course.Department = dto.Department;
            course.CreditHours = dto.CreditHours;
            course.IsActive = dto.IsActive;

            return MapToResponse(course);
        }

        public bool DeleteCourse(int id)
        {
            var course = Courses.FirstOrDefault(c => c.Id == id);

            if (course == null)
                return false;

            Courses.Remove(course);

            return true;
        }

        private static CourseResponseDto MapToResponse(Course course)
        {
            return new CourseResponseDto
            {
                Id = course.Id,
                CourseName = course.CourseName,
                Instructor = course.Instructor,
                Department = course.Department,
                CreditHours = course.CreditHours,
                IsActive = course.IsActive
            };
        }
    }
}