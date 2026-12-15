using Mini_E_Learning.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Mini_E_Learning.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Course> Courses{ get; set; }
        public DbSet<Enrollment> Enrollments{ get; set; }
        public DbSet<FAQ> FAQS{ get; set; }
        public DbSet<Instructor_Request> Instructor_Requests{ get; set; }
        public DbSet<Lesson> Lessons{ get; set; }
        public DbSet<Review>Reviews { get; set; }
        public DbSet<WishListItem> WishListItems { get; set; }
        public DbSet<LessonMedia> LessonMedias { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Enrollment>()
                .HasKey(e => new { e.UserId, e.CourseId });

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId);

            modelBuilder.Entity<Enrollment>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(e => e.CourseId);

            
            modelBuilder.Entity<WishListItem>()
                .HasKey(w => new { w.UserId, w.CourseId });

            modelBuilder.Entity<WishListItem>()
                .HasOne(w => w.User)
                .WithMany()
                .HasForeignKey(w => w.UserId);

            modelBuilder.Entity<WishListItem>()
                .HasOne(w => w.Course)
                .WithMany(c => c.WishListItems)
                .HasForeignKey(w => w.CourseId);
        }

    }
}
