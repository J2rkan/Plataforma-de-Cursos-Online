using CoursePlatform.Application.DTOs.Courses;
using CoursePlatform.Application.Interfaces;
using CoursePlatform.Domain.Entities;
using CoursePlatform.Domain.Enums;
using CoursePlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoursePlatform.Infrastructure.Services
{
    public class CourseService : ICourseService
    {
        private readonly ApplicationDbContext _context;

        public CourseService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<CourseDto>> SearchAsync(CourseSearchRequest request)
        {
            var query = _context.Courses.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Query))
            {
                query = query.Where(c => c.Title.Contains(request.Query));
            }

            if (request.Status.HasValue)
            {
                query = query.Where(c => c.Status == request.Status.Value);
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(c => c.CreatedAt)
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(c => new CourseDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Status = c.Status,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt
                })
                .ToListAsync();

            return new PagedResult<CourseDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize
            };
        }

        public async Task<CourseDto?> GetByIdAsync(Guid id)
        {
            var course = await _context.Courses.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null) return null;

            return new CourseDto
            {
                Id = course.Id,
                Title = course.Title,
                Status = course.Status,
                CreatedAt = course.CreatedAt,
                UpdatedAt = course.UpdatedAt
            };
        }

        public async Task<CourseDto> CreateAsync(CreateCourseDto dto)
        {
            var course = new Course
            {
                Title = dto.Title,
                Status = CourseStatus.Draft,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return new CourseDto
            {
                Id = course.Id,
                Title = course.Title,
                Status = course.Status,
                CreatedAt = course.CreatedAt,
                UpdatedAt = course.UpdatedAt
            };
        }

        public async Task<CourseDto?> UpdateAsync(Guid id, UpdateCourseDto dto)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return null;

            course.Title = dto.Title;
            course.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new CourseDto
            {
                Id = course.Id,
                Title = course.Title,
                Status = course.Status,
                CreatedAt = course.CreatedAt,
                UpdatedAt = course.UpdatedAt
            };
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return false;

            course.IsDeleted = true;
            course.UpdatedAt = DateTime.UtcNow;
            
            // Also soft delete lessons? Requirements don't explicitly say cascade soft delete, 
            // but it's good practice. For now, following spec: "Eliminar curso (soft delete)"
            
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> PublishAsync(Guid id)
        {
            var course = await _context.Courses
                .Include(c => c.Lessons)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null) return false;

            // Business Rule: A course can only be published if it has at least one active (non-deleted) lesson.
            if (!course.Lessons.Any(l => !l.IsDeleted))
            {
                throw new InvalidOperationException("Cannot publish a course without lessons.");
            }

            course.Status = CourseStatus.Published;
            course.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UnpublishAsync(Guid id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return false;

            course.Status = CourseStatus.Draft;
            course.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<CourseSummaryDto?> GetSummaryAsync(Guid id)
        {
            var course = await _context.Courses
                .Include(c => c.Lessons)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null) return null;

            return new CourseSummaryDto
            {
                Id = course.Id,
                Title = course.Title,
                Status = course.Status,
                TotalLessons = course.Lessons.Count(l => !l.IsDeleted),
                UpdatedAt = course.UpdatedAt
            };
        }
    }
}
