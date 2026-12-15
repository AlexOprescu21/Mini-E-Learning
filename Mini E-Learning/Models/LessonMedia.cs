using System.ComponentModel.DataAnnotations;
namespace Mini_E_Learning.Models
{
    public class LessonMedia
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string FileUrl { get; set; } = string.Empty;

        [Required]
        public string MediaType { get; set; } = string.Empty;

        [Required]
        public int LessonId { get; set;  }

        public virtual Lesson? Lesson{ get; set; }
    }
}
