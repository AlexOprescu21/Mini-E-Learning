using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace Mini_E_Learning.Models
{
    public class Enrollment
    {
        [Required]
        public string? UserId { get; set; }
        public virtual IdentityUser? User { get; set; }

        [Required]
        public int CourseId { get; set; }
        public virtual Course Course { get; set; } = null!;

        public DateTime DateEnrollment { get; set; }
    }
}
