using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Voicila_Cristian_Lab2.Migrations
{
    /// <inheritdoc />
    public partial class BookCategoryModif : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "BookCategory",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookID = table.Column<int>(type: "int", nullable: false),
                    CategoryID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookCategory", x => x.ID);
                    table.ForeignKey(
                        name: "FK_BookCategory_Book_BookID",
                        column: x => x.BookID,
                        principalTable: "Book",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookCategory_Category_CategoryID",
                        column: x => x.CategoryID,
                        principalTable: "Category",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookCategory_BookID_CategoryID",
                table: "BookCategory",
                columns: new[] { "BookID", "CategoryID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BookCategory_CategoryID",
                table: "BookCategory",
                column: "CategoryID");

            migrationBuilder.Sql("""
                INSERT INTO dbo.Category (CategoryName)
                VALUES (N'Beletristică'), (N'Călătorii'), (N'Istorie');

                -- Add the lab examples only when the earlier migration's sample book exists.
                DECLARE @SampleBookID int = (
                    SELECT TOP (1) ID FROM dbo.Book
                    WHERE Title = N'O vară la munte' AND Price = 44.50
                      AND PublishingDate = '20250915'
                    ORDER BY ID
                );

                IF @SampleBookID IS NOT NULL
                BEGIN
                    INSERT INTO dbo.BookCategory (BookID, CategoryID)
                    SELECT @SampleBookID, ID FROM dbo.Category
                    WHERE CategoryName IN (N'Beletristică', N'Călătorii');

                    IF NOT EXISTS (SELECT 1 FROM dbo.Book WHERE Title = N'Povești din orașul vechi')
                    BEGIN
                        INSERT INTO dbo.Book (Title, Price, PublishingDate)
                        VALUES (N'Povești din orașul vechi', 32.50, '20261101');

                        INSERT INTO dbo.BookCategory (BookID, CategoryID)
                        SELECT CONVERT(int, SCOPE_IDENTITY()), ID FROM dbo.Category
                        WHERE CategoryName = N'Istorie';
                    END;
                END;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookCategory");

            migrationBuilder.DropTable(
                name: "Category");
        }
    }
}
