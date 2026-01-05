using System;
using System.Collections.Generic;
using CoursePlatform.Domain.Common;
using CoursePlatform.Domain.Enums;

namespace CoursePlatform.Domain.Entities
{
    /// <summary>
    /// Represents a Course in the platform.
    /// Inherits from BaseEntity to get common properties like Id, CreatedAt, etc.
    /// </summary>
    public class Course : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public CourseStatus Status { get; set; } = CourseStatus.Draft;

        // Navigation property for the one-to-many relationship with Lessons
        public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}
