using System.ComponentModel.DataAnnotations;

namespace Mini_E_Learning.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public virtual ICollection<Course> Course { get; set; } = new List<Course>();
    }
}
