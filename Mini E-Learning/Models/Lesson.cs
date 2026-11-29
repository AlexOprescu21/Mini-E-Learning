using System.ComponentModel.DataAnnotations;
namespace Mini_E_Learning.Models
{
    public class Lesson
    {
        [Key]
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public int OrderNumber { get; set; }

        public string Content {  get; set; } = string.Empty; 

        public string ImageUrl { get; set; }= string.Empty;

        public string VideoUrl { get; set; } = string.Empty;
        [Required]
        public int CourseId {  get; set; }

        public virtual Course Course { get; set; } = null!;
    }
}
