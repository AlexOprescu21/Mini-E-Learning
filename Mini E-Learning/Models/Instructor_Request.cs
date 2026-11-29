using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace Mini_E_Learning.Models
{
    public class Instructor_Request
    {
        [Key]
        public int Id { get; set; }

        public int Status { get; set; }

        public DateTime Date {  get; set; }
        public string? UserId { get; set; }
        public virtual IdentityUser? User { get; set; }
    }
}
