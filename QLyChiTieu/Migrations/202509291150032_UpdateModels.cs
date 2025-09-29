namespace QLyChiTieu.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateModels : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Categories", "IsIncome", c => c.Boolean(nullable: false));
            AddColumn("dbo.Users", "UserName", c => c.String());
            AddColumn("dbo.Users", "PasswordHash", c => c.String());
            AddColumn("dbo.Users", "MonthlyIncome", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Users", "MonthlyIncome");
            DropColumn("dbo.Users", "PasswordHash");
            DropColumn("dbo.Users", "UserName");
            DropColumn("dbo.Categories", "IsIncome");
        }
    }
}
