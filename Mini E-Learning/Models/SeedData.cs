using Microsoft.EntityFrameworkCore;
using Mini_E_Learning.Data;
using Microsoft.AspNetCore.Identity;

namespace Mini_E_Learning.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
             serviceProvider.GetRequiredService
             <DbContextOptions<ApplicationDbContext>>()))
            {
                if (context.Roles.Any())
                {
                    return;
                }
                context.Roles.AddRange(
                    new IdentityRole { Id = "862fdde2-b929-4724-8df1-5096fb6829f0", Name = "Admin", NormalizedName = "Admin".ToUpper() },
                    new IdentityRole { Id = "862fdde2-b929-4724-8df1-5096fb6829f1", Name = "Instructor", NormalizedName = "Instructor".ToUpper() },
                    new IdentityRole { Id = "862fdde2-b929-4724-8df1-5096fb6829f2", Name = "Student", NormalizedName = "Student".ToUpper() }
                    );

                var hasher = new PasswordHasher<IdentityUser>();

                context.Users.AddRange(
                new IdentityUser
                {
                    Id = "3ad31a46-8684-4492-94ff-29bf2a699ba0",
                    UserName = "admin@test.com",
                    EmailConfirmed = true,
                    NormalizedEmail = "ADMIN@TEST.COM",
                    Email = "admin@test.com",
                    NormalizedUserName = "ADMIN@TEST.COM",
                    PasswordHash = hasher.HashPassword(null!, "Admin1!")
                },
                new IdentityUser
                {
                    Id = "3ad31a46-8684-4492-94ff-29bf2a699ba1",
                    UserName = "instructor@test.com",
                    EmailConfirmed = true,
                    NormalizedEmail = "INSTRUCTOR@TEST.COM",
                    Email = "instructor@test.com",
                    NormalizedUserName = "INSTRUCTOR@TEST.COM",
                    PasswordHash = hasher.HashPassword(null!, "Instructor1!")
                },
                new IdentityUser
                {
                    Id = "3ad31a46-8684-4492-94ff-29bf2a699ba2",
                    UserName = "student@test.com",
                    EmailConfirmed = true,
                    NormalizedEmail = "STUDENT@TEST.COM",
                    Email = "student@test.com",
                    NormalizedUserName = "STUDENT@TEST.COM",
                    PasswordHash = hasher.HashPassword(null!, "Student1!")
                }
                );

                context.UserRoles.AddRange(
                new IdentityUserRole<string>
                {
                    RoleId = "862fdde2-b929-4724-8df1-5096fb6829f0",
                    UserId = "3ad31a46-8684-4492-94ff-29bf2a699ba0"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "862fdde2-b929-4724-8df1-5096fb6829f1",
                    UserId = "3ad31a46-8684-4492-94ff-29bf2a699ba1"
                },
                new IdentityUserRole<string>
                {
                    RoleId = "862fdde2-b929-4724-8df1-5096fb6829f2",
                    UserId = "3ad31a46-8684-4492-94ff-29bf2a699ba2"
                }
               );

                context.SaveChanges();
            }
        }
    }
}
