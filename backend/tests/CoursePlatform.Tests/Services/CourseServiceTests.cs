using CoursePlatform.Application.DTOs.Courses;
using CoursePlatform.Domain.Entities;
using CoursePlatform.Domain.Enums;
using CoursePlatform.Infrastructure.Persistence;
using CoursePlatform.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CoursePlatform.Tests.Services
{
    public class CourseServiceTests
    {
        private ApplicationDbContext GetDbContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task PublishCourse_WithLessons_ShouldSucceed()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            using var context = GetDbContext(dbName);
            var course = new Course { Title = "Test Course", Status = CourseStatus.Draft };
            context.Courses.Add(course);
            context.Lessons.Add(new Lesson { CourseId = course.Id, Title = "Lesson 1", Order = 1 });
            await context.SaveChangesAsync();

            var service = new CourseService(context);

            // Act
            var result = await service.PublishAsync(course.Id);

            // Assert
            Assert.True(result);
            var updatedCourse = await context.Courses.FindAsync(course.Id);
            Assert.Equal(CourseStatus.Published, updatedCourse!.Status);
        }

        [Fact]
        public async Task PublishCourse_WithoutLessons_ShouldFail()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            using var context = GetDbContext(dbName);
            var course = new Course { Title = "Empty Course", Status = CourseStatus.Draft };
            context.Courses.Add(course);
            await context.SaveChangesAsync();

            var service = new CourseService(context);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.PublishAsync(course.Id));
        }

        [Fact]
        public async Task DeleteCourse_ShouldBeSoftDelete()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            using var context = GetDbContext(dbName);
            var course = new Course { Title = "To Delete", Status = CourseStatus.Draft };
            context.Courses.Add(course);
            await context.SaveChangesAsync();

            var service = new CourseService(context);

            // Act
            var result = await service.DeleteAsync(course.Id);

            // Assert
            Assert.True(result);
            
            // Check direct database access (should ignore query filter if IgnoreQueryFilters used, 
            // but normally FindAsync respects filters? No, FindAsync ignores global filters for key lookup in some versions, 
            // but let's check with IgnoreQueryFilters to be sure it's strictly soft deleted)
            
            var deletedCourse = await context.Courses.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == course.Id);
            Assert.NotNull(deletedCourse);
            Assert.True(deletedCourse!.IsDeleted);

            // Check via service (which uses standard access with filter)
            var notFound = await service.GetByIdAsync(course.Id);
            Assert.Null(notFound);
        }
    }
}
