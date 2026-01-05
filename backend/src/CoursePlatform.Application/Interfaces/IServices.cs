using CoursePlatform.Application.DTOs.Courses;
using CoursePlatform.Application.DTOs.Lessons;

namespace CoursePlatform.Application.Interfaces
{
    public interface ICourseService
    {
        Task<PagedResult<CourseDto>> SearchAsync(CourseSearchRequest request);
        Task<CourseDto?> GetByIdAsync(Guid id);
        Task<CourseDto> CreateAsync(CreateCourseDto dto);
        Task<CourseDto?> UpdateAsync(Guid id, UpdateCourseDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> PublishAsync(Guid id);
        Task<bool> UnpublishAsync(Guid id);
        Task<CourseSummaryDto?> GetSummaryAsync(Guid id);
    }

    public interface ILessonService
    {
        Task<IEnumerable<LessonDto>> GetByCourseIdAsync(Guid courseId);
        Task<LessonDto?> GetByIdAsync(Guid id);
        Task<LessonDto> CreateAsync(CreateLessonDto dto);
        Task<LessonDto?> UpdateAsync(Guid id, UpdateLessonDto dto);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ReorderAsync(Guid id, int newOrder);
    }
}
