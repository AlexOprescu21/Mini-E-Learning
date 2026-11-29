using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace Mini_E_Learning.Models
{
    public class Review
    {
        [Key]
        public int Id { get; set; }

        public string Text { get; set; } = string.Empty;

        public int Rating { get; set; }

        public string? UserId { get; set; }
        public virtual IdentityUser? User { get; set; }

        public int CourseId {  get; set; }
        public virtual Course Course { get; set; } = null!;
    }
}
