using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentEnrollment.Models
{
    public class Course
    {
        public int CourseId { get; set; }

        [Required]
        [Display(Name = "Course Code")]
        public string CourseCode { get; set; }

        [Required]
        [Display(Name = "Course Name")]
        public string CourseName { get; set; }

        [Required]
        [Range(1, 10)]
        public int Credits { get; set; }

        public DateTime CreatedDate { get; set; }

        // Navigation property
        public virtual ICollection<Enrollment> Enrollments { get; set; }
    }
}