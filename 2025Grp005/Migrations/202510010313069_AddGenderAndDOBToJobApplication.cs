namespace _2025Grp005.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddGenderAndDOBToJobApplication : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.JobApplications", "Gender", c => c.String());
            AddColumn("dbo.JobApplications", "DateOfBirth", c => c.DateTime());
        }
        
        public override void Down()
        {
            DropColumn("dbo.JobApplications", "DateOfBirth");
            DropColumn("dbo.JobApplications", "Gender");
        }
    }
}
