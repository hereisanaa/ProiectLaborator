namespace DataMapper.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class MyFirstMigration : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.BookDomains",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    BookId = c.Int(nullable: false),
                    DomainId = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Books", t => t.BookId, cascadeDelete: true)
                .ForeignKey("dbo.Domains", t => t.DomainId, cascadeDelete: true)
                .Index(t => t.BookId)
                .Index(t => t.DomainId);

            CreateTable(
                "dbo.Books",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Title = c.String(nullable: false, maxLength: 100),
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.Domains",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Name = c.String(nullable: false, maxLength: 50),
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.DomainSubdomains",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    DomainId = c.Int(nullable: false),
                    SubdomainId = c.Int(nullable: false),
                })
                .PrimaryKey(t => t.Id);

        }

        public override void Down()
        {
            DropForeignKey("dbo.BookDomains", "DomainId", "dbo.Domains");
            DropForeignKey("dbo.BookDomains", "BookId", "dbo.Books");
            DropIndex("dbo.BookDomains", new[] { "DomainId" });
            DropIndex("dbo.BookDomains", new[] { "BookId" });
            DropTable("dbo.DomainSubdomains");
            DropTable("dbo.Domains");
            DropTable("dbo.Books");
            DropTable("dbo.BookDomains");
        }
    }
}
