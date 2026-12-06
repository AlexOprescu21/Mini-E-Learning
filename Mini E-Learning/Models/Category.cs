using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Mini_E_Learning.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Numele categoriei este obligatoriu")]
        [StringLength(50, ErrorMessage = "Numele categoriei nu poate depasi 50 de caractere")]
        public string Name { get; set; } = string.Empty;

        public virtual ICollection<Course> Course { get; set; } = new List<Course>();
    }
}
