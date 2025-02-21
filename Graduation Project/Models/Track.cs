using System.ComponentModel.DataAnnotations;

namespace Graduation_Project.Models
{
    public class Track
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<CourseTrack> CourseTracks { get; set; }
        
    }
}
