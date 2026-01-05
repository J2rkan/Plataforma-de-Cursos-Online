using CoursePlatform.Domain.Common;
using CoursePlatform.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CoursePlatform.Infrastructure.Persistence
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }
        public DbSet<Lesson> Lessons { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure global query filter for soft delete
            builder.Entity<Course>().HasQueryFilter(e => !e.IsDeleted);
            builder.Entity<Lesson>().HasQueryFilter(e => !e.IsDeleted);

            // Apply configurations for entities
            builder.Entity<Course>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            });

            builder.Entity<Lesson>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                
                // Ensure unique order per course is handled in business logic, 
                // but we can add an index here for performance
                entity.HasIndex(e => new { e.CourseId, e.Order }).IsUnique(false); // Unique validation is business rule
            });
        }
    }
}
