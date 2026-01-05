using CoursePlatform.Application.DTOs.Lessons;
using CoursePlatform.Application.Interfaces;
using CoursePlatform.Domain.Entities;
using CoursePlatform.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CoursePlatform.Infrastructure.Services
{
    public class LessonService : ILessonService
    {
        private readonly ApplicationDbContext _context;

        public LessonService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<LessonDto>> GetByCourseIdAsync(Guid courseId)
        {
            return await _context.Lessons
                .AsNoTracking()
                .Where(l => l.CourseId == courseId)
                .OrderBy(l => l.Order)
                .Select(l => new LessonDto
                {
                    Id = l.Id,
                    CourseId = l.CourseId,
                    Title = l.Title,
                    Order = l.Order,
                    CreatedAt = l.CreatedAt,
                    UpdatedAt = l.UpdatedAt
                })
                .ToListAsync();
        }

        public async Task<LessonDto?> GetByIdAsync(Guid id)
        {
            var lesson = await _context.Lessons.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id);
            if (lesson == null) return null;

            return new LessonDto
            {
                Id = lesson.Id,
                CourseId = lesson.CourseId,
                Title = lesson.Title,
                Order = lesson.Order,
                CreatedAt = lesson.CreatedAt,
                UpdatedAt = lesson.UpdatedAt
            };
        }

        public async Task<LessonDto> CreateAsync(CreateLessonDto dto)
        {
            // Business Rule: Validate unique order if passed explicitly, 
            // or just ensure we don't break uniqueness. 
            // The request allows passing order. We should check if strict uniqueness is required by API caller 
            // or if we auto-assign order. 
            // Assesment says: "El campo Order de las lecciones debe ser único dentro del mismo curso"
            // "CreateLesson_WithDuplicateOrder_ShouldFail" test implies we should check and fail.

            var exists = await _context.Lessons
                .AnyAsync(l => l.CourseId == dto.CourseId && l.Order == dto.Order);

            if (exists)
            {
                throw new InvalidOperationException($"A lesson with order {dto.Order} already exists in this course.");
            }

            var lesson = new Lesson
            {
                CourseId = dto.CourseId,
                Title = dto.Title,
                Order = dto.Order,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync();

            return new LessonDto
            {
                Id = lesson.Id,
                CourseId = lesson.CourseId,
                Title = lesson.Title,
                Order = lesson.Order,
                CreatedAt = lesson.CreatedAt,
                UpdatedAt = lesson.UpdatedAt
            };
        }

        public async Task<LessonDto?> UpdateAsync(Guid id, UpdateLessonDto dto)
        {
            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson == null) return null;

            lesson.Title = dto.Title;
            lesson.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new LessonDto
            {
                Id = lesson.Id,
                CourseId = lesson.CourseId,
                Title = lesson.Title,
                Order = lesson.Order,
                CreatedAt = lesson.CreatedAt,
                UpdatedAt = lesson.UpdatedAt
            };
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson == null) return false;

            lesson.IsDeleted = true;
            lesson.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ReorderAsync(Guid id, int newOrder)
        {
            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson == null) return false;

            if (lesson.Order == newOrder) return true;

            // Usage Strategy: Get all lessons, remove the current one, insert it at the new index, 
            // and then re-assign sequential order numbers.
            // This prevents gaps or duplicates and ensures clean ordering (1, 2, 3...).
            
            var lessons = await _context.Lessons
                .Where(l => l.CourseId == lesson.CourseId && l.Id != id) // Exclude current
                .OrderBy(l => l.Order)
                .ToListAsync();

            // Insert current lesson at new valid position
            // Assuming newOrder is used as an index-like preference
            // Note: If newOrder is huge, put at end. If < 1 (or 0), put at start.
            
            // Adjust newOrder to be within bounds conceptually if needed, 
            // but strict requirement "reordenamiento... no debe generar duplicados" matches 
            // re-indexing strategy perfectly.
            
            // However, the test "CreateLesson_WithDuplicateOrder_ShouldFail" applies to creation.
            // For reordering, we just need to ensure result is valid.

            // Let's treat newOrder as the desired final Order value.
            // But we must shift others to make room.
            
            // Simpler approach for "Drag and Drop" style reorder:
            // 1. Get all active lessons.
            // 2. Move the item.
            // 3. Renumber everything strictly 1..N.
            
            var allLessons = await _context.Lessons
                .Where(l => l.CourseId == lesson.CourseId)
                .OrderBy(l => l.Order)
                .ToListAsync();
            
            allLessons.RemoveAll(l => l.Id == id);
            
            // Determine insertion index. 
            // Use newOrder as the target Order value.
            // Finding index where Order >= newOrder
            int insertIndex = allLessons.FindIndex(l => l.Order >= newOrder);
            if (insertIndex == -1) 
            {
                allLessons.Add(lesson); // End
            }
            else 
            {
                allLessons.Insert(insertIndex, lesson);
            }

            // Renumber
            for (int i = 0; i < allLessons.Count; i++)
            {
                allLessons[i].Order = i + 1; // 1-based ordering
                if (allLessons[i].Id == id) lesson.Order = i + 1; // Ensure entity is updated
            }

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
