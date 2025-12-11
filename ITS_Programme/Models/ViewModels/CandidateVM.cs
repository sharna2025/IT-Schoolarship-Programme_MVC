using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ITS_Programme.Models.ViewModels
{
    public class CandidateVM
    {
            public CandidateVM()
            {
                this.EnrolledCourses = new List<CourseEnrollment>();
            }

            public int CandidateId { get; set; }

            public string CandidateName { get; set; }

            public int Age { get; set; }

            public DateTime DateOfBirth { get; set; }

            public bool IsQualified { get; set; }

            public string Gender { get; set; }

            public string MaritalStatus { get; set; }

            public string Picture { get; set; }  

            public HttpPostedFileBase Picturefile { get; set; }  

            public string Contact { get; set; }

            public string Email { get; set; }

            public string EducationalQualification { get; set; }

           
            public List<CourseEnrollment> EnrolledCourses { get; set; }
    }
}

