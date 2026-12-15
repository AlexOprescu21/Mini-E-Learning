using System.ComponentModel.DataAnnotations;
namespace Mini_E_Learning.Models
{
    public class Lesson
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Titlul unei lectii este obligatoriu")]
        [MinLength(3, ErrorMessage = "Titlul trebuie sa aiba cel putin 3 caractere")]
        public string Title { get; set; } = string.Empty;

        public int OrderNumber { get; set; }
        [Required(ErrorMessage = "Continutul unei lectii este obligatoriu")]
        [MinLength(100, ErrorMessage = "Continutul trebuie sa aiba cel putin 100 caractere")]
        public string Content {  get; set; } = string.Empty; 

        [Required]
        public int CourseId {  get; set; }
        public virtual Course? Course { get; set; }
        public virtual ICollection<LessonMedia>? MediaFiles { get; set; }
    }
}
