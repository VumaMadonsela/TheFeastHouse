namespace _2025Grp005.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddTwoFactorAuth : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.TwoFactorAuths",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.Int(nullable: false),
                        SecretKey = c.String(nullable: false, maxLength: 32),
                        CreatedDate = c.DateTime(nullable: false),
                        LastUsedDate = c.DateTime(),
                        IsActive = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.PickPoints",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        PointAddress = c.String(),
                        DriverEmail = c.String(),
                        PickUpPhone = c.String(),
                        PickVehId = c.Int(nullable: false),
                        NumberPlate = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Refunds",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Reason = c.String(),
                        Destination = c.String(),
                        statusnum = c.Int(nullable: false),
                        PickupAddress = c.String(),
                        OrderNum = c.Int(nullable: false),
                        CustomerEmail = c.String(),
                        Status = c.String(),
                        Date = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Users", "TwoFactorEnabled", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TwoFactorAuths", "UserId", "dbo.Users");
            DropIndex("dbo.TwoFactorAuths", new[] { "UserId" });
            DropColumn("dbo.Users", "TwoFactorEnabled");
            DropTable("dbo.Refunds");
            DropTable("dbo.PickPoints");
            DropTable("dbo.TwoFactorAuths");
        }
    }
}
