namespace ITS_Programme.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class scriptA : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Candidates",
                c => new
                    {
                        CandidateId = c.Int(nullable: false, identity: true),
                        CandidateName = c.String(nullable: false, maxLength: 50),
                        Age = c.Int(nullable: false),
                        DateOfBirth = c.DateTime(nullable: false),
                        IsQualified = c.Boolean(nullable: false),
                        Gender = c.String(nullable: false, maxLength: 10),
                        MaritalStatus = c.String(maxLength: 15),
                        Picture = c.String(),
                        Contact = c.String(maxLength: 15),
                        Email = c.String(maxLength: 50),
                        EducationalQualification = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.CandidateId);
            
            CreateTable(
                "dbo.CourseEnrollments",
                c => new
                    {
                        CourseEnrollmentId = c.Int(nullable: false, identity: true),
                        CandidateId = c.Int(nullable: false),
                        CourseId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.CourseEnrollmentId)
                .ForeignKey("dbo.Candidates", t => t.CandidateId, cascadeDelete: true)
                .ForeignKey("dbo.Courses", t => t.CourseId, cascadeDelete: true)
                .Index(t => t.CandidateId)
                .Index(t => t.CourseId);
            
            CreateTable(
                "dbo.Courses",
                c => new
                    {
                        CourseId = c.Int(nullable: false, identity: true),
                        CourseName = c.String(nullable: false, maxLength: 50),
                    })
                .PrimaryKey(t => t.CourseId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.CourseEnrollments", "CourseId", "dbo.Courses");
            DropForeignKey("dbo.CourseEnrollments", "CandidateId", "dbo.Candidates");
            DropIndex("dbo.CourseEnrollments", new[] { "CourseId" });
            DropIndex("dbo.CourseEnrollments", new[] { "CandidateId" });
            DropTable("dbo.Courses");
            DropTable("dbo.CourseEnrollments");
            DropTable("dbo.Candidates");
        }
    }
}
