using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace ITS_Programme.Models
{
    public class Candidate
    {
        public int CandidateId { get; set; }

        [Required, StringLength(50)]
        public string CandidateName { get; set; }

        [Range(1, 100, ErrorMessage = "Age must be greater than 0")]
        public int Age { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public bool IsQualified { get; set; } = false;

        [Required, StringLength(10)]
        public string Gender { get; set; }

        [StringLength(15)]
        public string MaritalStatus { get; set; }

        public string Picture { get; set; } 

        [StringLength(15)]
        public string Contact { get; set; }

        [EmailAddress, StringLength(50)]
        public string Email { get; set; }

        [StringLength(50)]
        public string EducationalQualification { get; set; }

        // Navigation property
        public virtual ICollection<CourseEnrollment> CourseEnrollments { get; set; }
    }
    public class Course
    {
       
        public int CourseId { get; set; }

        [Required, StringLength(50)]
        public string CourseName { get; set; }

        public virtual ICollection<CourseEnrollment> CourseEnrollments { get; set; }
    }
    public class CourseEnrollment
    {
        
        public int CourseEnrollmentId { get; set; }

        [ForeignKey("Candidate")]
        public int CandidateId { get; set; }

        [ForeignKey("Course")]
        public int CourseId { get; set; }
        public virtual Candidate Candidate { get; set; }
        public virtual Course Course { get; set; }
    }
    public class CandidateDbContext : DbContext
    {
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseEnrollment> CourseEnrollments { get; set; }
    }
}


    
