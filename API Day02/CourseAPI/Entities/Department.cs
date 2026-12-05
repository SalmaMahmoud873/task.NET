
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CourseAPI.Entities
{
    public class Department
    {
        public int Id { get; set; }

        public string Name { get; set; }

        [JsonIgnore]
        public List<Course>? Courses { get; set; }

        [NotMapped]
        public int NumberOfCourses => Courses?.Count ?? 0;
    }
}
