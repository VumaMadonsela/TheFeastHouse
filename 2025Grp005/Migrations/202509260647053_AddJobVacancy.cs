namespace _2025Grp005.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddJobVacancy : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.JobVacancies",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 200),
                        Description = c.String(nullable: false, maxLength: 2000),
                        Department = c.String(nullable: false, maxLength: 100),
                        Location = c.String(nullable: false),
                        PostedDate = c.DateTime(nullable: false),
                        ClosingDate = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.JobVacancies");
        }
    }
}
