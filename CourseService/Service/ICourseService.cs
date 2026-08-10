using CourseService.DTOs;

namespace CourseService.Services
{
    public interface ICourseService
    {
        List<CourseResponseDto> GetAllCourses();

        CourseResponseDto? GetCourseById(int id);

        CourseResponseDto CreateCourse(CourseCreateDto dto);

        CourseResponseDto? UpdateCourse(int id, CourseUpdateDto dto);

        bool DeleteCourse(int id);
    }
}