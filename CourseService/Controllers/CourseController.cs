using CourseService.DTOs;
using CourseService.Services;
using Microsoft.AspNetCore.Mvc;

namespace CourseService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        // GET: api/Course
        [HttpGet]
        public IActionResult GetCourses()
        {
            var courses = _courseService.GetAllCourses();

            return Ok(new
            {
                success = true,
                count = courses.Count,
                data = courses
            });
        }

        // GET: api/Course/1
        [HttpGet("{id}")]
        public IActionResult GetCourseById(int id)
        {
            var course = _courseService.GetCourseById(id);

            if (course == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Course not found."
                });
            }

            return Ok(new
            {
                success = true,
                data = course
            });
        }

        // POST: api/Course
        [HttpPost]
        public IActionResult CreateCourse(CourseCreateDto dto)
        {
            var course = _courseService.CreateCourse(dto);

            return CreatedAtAction(
                nameof(GetCourseById),
                new { id = course.Id },
                new
                {
                    success = true,
                    message = "Course created successfully.",
                    data = course
                });
        }

        // PUT: api/Course/1
        [HttpPut("{id}")]
        public IActionResult UpdateCourse(int id, CourseUpdateDto dto)
        {
            var course = _courseService.UpdateCourse(id, dto);

            if (course == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Course not found."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Course updated successfully.",
                data = course
            });
        }

        // DELETE: api/Course/1
        [HttpDelete("{id}")]
        public IActionResult DeleteCourse(int id)
        {
            var deleted = _courseService.DeleteCourse(id);

            if (!deleted)
            {
                return NotFound(new
                {
                    success = false,
                    message = "Course not found."
                });
            }

            return Ok(new
            {
                success = true,
                message = "Course deleted successfully."
            });
        }
    }
}