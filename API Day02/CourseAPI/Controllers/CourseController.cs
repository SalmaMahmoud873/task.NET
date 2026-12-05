using CourseAPI.Data.DbContexts;
using CourseAPI.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace CourseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly CourseDbContext context;

        public CourseController(CourseDbContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public IActionResult get()
        {
            List<Course> courses = context.Courses.ToList();

            if (courses.Count == 0)
            {
                return NotFound();
            }

            return Ok(courses);
        }
        [HttpDelete("{id:int}")]
        public IActionResult deleteCourse(int id)
        {
            Course course = context.Courses.FirstOrDefault(c => c.ID == id);

            if (course == null)
            {
                return NotFound();
            }

            context.Courses.Remove(course);
            context.SaveChanges();

            List<Course> courses = context.Courses.ToList();

            return Ok(courses);
        }


        [HttpPut("{id:int}")]
        public IActionResult updateCourse(int id, Course updatedCourse)
        {
            Course course = context.Courses.FirstOrDefault(c => c.ID == id);

            if (course == null)
            {
                return NotFound();
            }

            course.Crs_name = updatedCourse.Crs_name;
            course.Crs_desc = updatedCourse.Crs_desc;
            course.Duration = updatedCourse.Duration;

            context.SaveChanges();

            return Ok(course);
        }


        [HttpPost]
        public IActionResult addCourse(Course course)
        {
            context.Courses.Add(course);

            context.SaveChanges();

            return Ok(course);
        }

        [HttpGet("{id:int}")]
        public IActionResult getById(int id)
        {
            Course course = context.Courses.FirstOrDefault(c => c.ID == id);

            if (course == null)
            {
                return NotFound();
            }

            return Ok(course);
        }

        [HttpGet("ByName/{name}")]
        public IActionResult getByName(string name)
        {
            List<Course> courses = context.Courses
                .Where(c => c.Crs_name.Contains(name))
                .ToList();

            if (courses.Count == 0)
            {
                return NotFound();
            }

            return Ok(courses);
        }

    }
}
