using System;
using CoursePlatform.Domain.Common;

namespace CoursePlatform.Domain.Entities
{
    /// <summary>
    /// Represents a Lesson belonging to a Course.
    /// </summary>
    public class Lesson : BaseEntity
    {
        public Guid CourseId { get; set; } // Foreign Key
        public string Title { get; set; } = string.Empty;
        
        /// <summary>
        /// Defines the sequence order of the lesson within the course.
        /// Must be unique per course.
        /// </summary>
        public int Order { get; set; }

        // Navigation property back to the Course
        public Course? Course { get; set; }
    }
}
