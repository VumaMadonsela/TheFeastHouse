namespace _2025Grp005.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPAYEandUIF : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Payrolls", "PAYE", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Payrolls", "UIF", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Payrolls", "UIF");
            DropColumn("dbo.Payrolls", "PAYE");
        }
    }
}
