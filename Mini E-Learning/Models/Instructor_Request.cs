using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace Mini_E_Learning.Models
{
    public class Instructor_Request
    {
        [Key]
        public int Id { get; set; }

        public string Status { get; set; } = string.Empty;

        [Required(ErrorMessage = "Motivația cererii este obligatorie")]
        [MinLength(10, ErrorMessage = "Motivația trebuie să aibă cel puțin 10 caractere")]
        [StringLength(500, ErrorMessage = "Motivația nu poate depăși 500 de caractere")]
        public string Content {  get; set; } = string.Empty;

        public DateTime Date {  get; set; }
        public string? UserId { get; set; }
        public virtual IdentityUser? User { get; set; }
    }
}
