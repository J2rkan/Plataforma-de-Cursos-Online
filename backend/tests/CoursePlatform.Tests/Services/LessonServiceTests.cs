using CoursePlatform.Application.DTOs.Lessons;
using CoursePlatform.Domain.Entities;
using CoursePlatform.Infrastructure.Persistence;
using CoursePlatform.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CoursePlatform.Tests.Services
{
    public class LessonServiceTests
    {
        private ApplicationDbContext GetDbContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;
            return new ApplicationDbContext(options);
        }

        [Fact]
        public async Task CreateLesson_WithUniqueOrder_ShouldSucceed()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            using var context = GetDbContext(dbName);
            var course = new Course { Title = "Test Course" };
            context.Courses.Add(course);
            await context.SaveChangesAsync();

            var service = new LessonService(context);
            var dto = new CreateLessonDto { CourseId = course.Id, Title = "Lesson 1", Order = 1 };

            // Act
            var result = await service.CreateAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Order);
        }

        [Fact]
        public async Task CreateLesson_WithDuplicateOrder_ShouldFail()
        {
            // Arrange
            var dbName = Guid.NewGuid().ToString();
            using var context = GetDbContext(dbName);
            var course = new Course { Title = "Test Course" };
            context.Courses.Add(course);
            context.Lessons.Add(new Lesson { CourseId = course.Id, Title = "Existing Lesson", Order = 1 });
            await context.SaveChangesAsync();

            var service = new LessonService(context);
            var dto = new CreateLessonDto { CourseId = course.Id, Title = "Duplicate Order Lesson", Order = 1 };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateAsync(dto));
        }
    }
}
