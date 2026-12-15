using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Mini_E_Learning.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage ="Titlul cursului este camp obligatoriu!")]
        [MinLength(3,ErrorMessage ="Titlul trebuie sa aiba cel putin 3 caractere")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Descrierea cursului este camp obligatoriu!")]
        [MinLength(10, ErrorMessage = "Descrierea trebuie sa aiba cel putin 10 caractere")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage ="Imaginea este obligatorie!")]
        public string Image_Url { get; set; } = string.Empty;

        [Required(ErrorMessage ="Numarul de locuri este camp obligatoriu")]
        [Range(1, int.MaxValue, ErrorMessage = "Nivelul trebuie sa fie un numar intreg mai mare decat 0")]
        public int Available_Seats { get; set; }

        [Required(ErrorMessage = "Nivelul este camp obligatoriu")]
        public string Level { get; set; } = string.Empty;

        public string  Status { get; set; }=string.Empty;

        [NotMapped]
        public float AverageRating => Reviews != null && Reviews.Any()
         ? (float)Math.Round(Reviews.Average(r => r.Rating), 2)
        : 5f;

        public string AdminFeed_Back { get; set; } = string.Empty;

        public string? InstructorId { get; set; }
        public virtual IdentityUser? Instructor { get; set; }

        [Required(ErrorMessage = "Categoria este obligatorie")]
        public int? CategoryId { get; set; }
        public virtual Category? Category { get; set; }

        [NotMapped]
        public IEnumerable<SelectListItem> Categ { get; set; } = Enumerable.Empty<SelectListItem>();

        public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
        public virtual ICollection<FAQ> FAQS { get; set; } = new List<FAQ>();

        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        public virtual ICollection<WishListItem> WishListItems { get; set; } = new List<WishListItem>();
    }
}
