using CourseAPI.Data.DbContexts;
using CourseAPI.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using CourseAPI.Dtos;

namespace CourseAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly CourseDbContext context;

        public DepartmentController(CourseDbContext context)
        {
            this.context = context;
        }

        [HttpGet("Count")]
        public IActionResult GetDepartmentCount()
        {
            List<Department> departments = context.Departments
                .Include(d => d.Courses)
                .ToList();

            return Ok(departments);
        }


        [HttpGet("CountDTO")]
        public IActionResult GetDepartmentCountDTO()
        {
            List<Department> departments = context.Departments
                .Include(d => d.Courses)
                .ToList();

            List<DepartmentDetailsDTO> result =
                new List<DepartmentDetailsDTO>();

            foreach (var item in departments)
            {
                DepartmentDetailsDTO departmentDTO =
                    new DepartmentDetailsDTO()
                    {
                        DepartmentName = item.Name,
                        NumberOfCourses = item.Courses.Count
                    };

                result.Add(departmentDTO);
            }

            return Ok(result);
        }


        [HttpPost]
        public IActionResult AddDepartment(Department department)
        {
            context.Departments.Add(department);
            context.SaveChanges();

            return Ok(department);
        }

    }
}
