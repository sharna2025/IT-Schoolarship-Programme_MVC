namespace ITS_Programme.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using ITS_Programme.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<ITS_Programme.Models.CandidateDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(ITS_Programme.Models.CandidateDbContext db)
        {
            var courses = new[]
            {
             new Course { CourseId = 1, CourseName = "Digital Marketing" },
             new Course { CourseId = 2, CourseName = "Graphic Design" },
             new Course { CourseId = 3, CourseName = "Web Application Development" },
             new Course { CourseId = 4, CourseName = "Ethical Hacking" },
             new Course { CourseId = 5, CourseName = "Cyber Security" },
             new Course { CourseId = 6, CourseName = "Python Programming" },
             new Course { CourseId = 7, CourseName = "Oracle Database" },
             new Course { CourseId = 8, CourseName = "Networking System" },

            };

            // Add to database
            db.Courses.AddRange(courses);
            db.SaveChanges();
        }
    }
}
