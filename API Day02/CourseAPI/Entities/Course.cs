using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CourseAPI.Entities
{
    public class Course
    {
        public int ID { get; set; }

        public string? Crs_name { get; set; }

        public string? Crs_desc { get; set; }

        public int? Duration { get; set; }

        [ForeignKey("Department")]
        public int DepartmentId { get; set; }

        [JsonIgnore]
        public Department? Department { get; set; }
    }
}
