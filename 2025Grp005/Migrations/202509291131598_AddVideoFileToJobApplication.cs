namespace _2025Grp005.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddVideoFileToJobApplication : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.JobApplications", "VideoFile", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.JobApplications", "VideoFile");
        }
    }
}
