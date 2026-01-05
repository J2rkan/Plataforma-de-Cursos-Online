using CoursePlatform.Application.DTOs.Courses;
using CoursePlatform.Application.Interfaces;
using CoursePlatform.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CoursePlatform.API.Controllers
{
    [ApiController]
    [Route("api/courses")]
    [Authorize]
    [ApiController]
    [Route("api/courses")]
    [Authorize]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        // Constructor Injection for CourseService
        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        // GET: api/courses/search?q=term&status=Published&page=1
        // Searches for courses with filtering and pagination
        public async Task<ActionResult<PagedResult<CourseDto>>> Search([FromQuery] string? q, [FromQuery] CourseStatus? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var request = new CourseSearchRequest
            {
                Query = q,
                Status = status,
                Page = page,
                PageSize = pageSize
            };
            var result = await _courseService.SearchAsync(request);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CourseDto>> GetById(Guid id)
        {
            var course = await _courseService.GetByIdAsync(id);
            if (course == null) return NotFound();
            return Ok(course);
        }

        [HttpPost]
        public async Task<ActionResult<CourseDto>> Create(CreateCourseDto dto)
        {
            var course = await _courseService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = course.Id }, course);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CourseDto>> Update(Guid id, UpdateCourseDto dto)
        {
            var course = await _courseService.UpdateAsync(id, dto);
            if (course == null) return NotFound();
            return Ok(course);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var success = await _courseService.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpPatch("{id}/publish")]
        public async Task<ActionResult> Publish(Guid id)
        {
            try
            {
                var success = await _courseService.PublishAsync(id);
                if (!success) return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPatch("{id}/unpublish")]
        public async Task<ActionResult> Unpublish(Guid id)
        {
            var success = await _courseService.UnpublishAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpGet("{id}/summary")]
        public async Task<ActionResult<CourseSummaryDto>> GetSummary(Guid id)
        {
            var summary = await _courseService.GetSummaryAsync(id);
            if (summary == null) return NotFound();
            return Ok(summary);
        }
    }
}
