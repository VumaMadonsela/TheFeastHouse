namespace _2025Grp005.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddQuizScoreToJobApplication : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.JobApplications", "QuizScore", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.JobApplications", "QuizScore");
        }
    }
}
