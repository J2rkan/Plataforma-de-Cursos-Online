using CoursePlatform.Application.DTOs.Lessons;
using CoursePlatform.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoursePlatform.API.Controllers
{
    [ApiController]
    [Route("api/lessons")]
    [Authorize]
    [ApiController]
    [Route("api/lessons")]
    [Authorize]
    public class LessonsController : ControllerBase
    {
        private readonly ILessonService _lessonService;

        public LessonsController(ILessonService lessonService)
        {
            _lessonService = lessonService;
        }

        // GET: api/lessons/course/{courseId}
        // Returns all lessons for a specific course
        public async Task<ActionResult<IEnumerable<LessonDto>>> GetByCourse(Guid courseId)
        {
            var lessons = await _lessonService.GetByCourseIdAsync(courseId);
            return Ok(lessons);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LessonDto>> GetById(Guid id)
        {
            var lesson = await _lessonService.GetByIdAsync(id);
            if (lesson == null) return NotFound();
            return Ok(lesson);
        }

        [HttpPost]
        public async Task<ActionResult<LessonDto>> Create(CreateLessonDto dto)
        {
            try
            {
                var lesson = await _lessonService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = lesson.Id }, lesson);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<LessonDto>> Update(Guid id, UpdateLessonDto dto)
        {
            var lesson = await _lessonService.UpdateAsync(id, dto);
            if (lesson == null) return NotFound();
            return Ok(lesson);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var success = await _lessonService.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpPatch("{id}/reorder")]
        public async Task<ActionResult> Reorder(Guid id, [FromQuery] int newOrder)
        {
            if (newOrder < 1) return BadRequest(new { message = "Order must be greater than 0" });

            var success = await _lessonService.ReorderAsync(id, newOrder);
            if (!success) return NotFound();
            return NoContent();
        }
    }
}
