using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Mini_E_Learning.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Image_Url { get; set; } = string.Empty;

        public int Available_Seats { get; set; }

        public string Level { get; set; } = string.Empty;

        public string  Status { get; set; }=string.Empty;

        public float AverageRating {  get; set; }

        public string AdminFeed_Back { get; set; } = string.Empty;

        public string? InstructorId { get; set; }
        public virtual IdentityUser? Instructor { get; set; }

        [Required(ErrorMessage = "Categoria este obligatorie")]
        public int? CategoryId { get; set; }
        public virtual Category Category { get; set; } = null!;

        public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
        public virtual ICollection<FAQ> FAQS { get; set; } = new List<FAQ>();

        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

        public virtual ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        public virtual ICollection<WishListItem> WishListItems { get; set; } = new List<WishListItem>();
    }
}
