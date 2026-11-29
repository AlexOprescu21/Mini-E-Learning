using System.ComponentModel.DataAnnotations;
namespace Mini_E_Learning.Models
{
    public class FAQ
    {
        [Key]
        public int Id { get; set; }

        public string Question { get; set; } = string.Empty;

        public string Answer { get; set; } = string.Empty;

        [Required]
        public int CourseId {  get; set; }
        public virtual Course Course { get; set; } = null!;
    }
}
