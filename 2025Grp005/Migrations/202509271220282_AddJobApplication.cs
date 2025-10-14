namespace _2025Grp005.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddJobApplication : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.JobApplications",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        JobVacancyId = c.Int(nullable: false),
                        FullName = c.String(nullable: false, maxLength: 200),
                        Email = c.String(nullable: false),
                        Phone = c.String(nullable: false),
                        ResumeFile = c.String(),
                        AppliedDate = c.DateTime(nullable: false),
                        Status = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.JobVacancies", t => t.JobVacancyId, cascadeDelete: true)
                .Index(t => t.JobVacancyId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.JobApplications", "JobVacancyId", "dbo.JobVacancies");
            DropIndex("dbo.JobApplications", new[] { "JobVacancyId" });
            DropTable("dbo.JobApplications");
        }
    }
}
