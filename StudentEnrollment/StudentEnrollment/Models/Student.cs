using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentEnrollment.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string Phone { get; set; }

        [Required]
        [Display(Name = "Enrollment Year")]
        [Range(2000, 2100)]
        public int EnrollmentYear { get; set; }

        public DateTime CreatedDate { get; set; }

        // Navigation property
        public virtual ICollection<Enrollment> Enrollments { get; set; }
    }
}