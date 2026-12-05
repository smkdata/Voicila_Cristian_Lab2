using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Voicila_Cristian_Lab2.Migrations
{
    /// <inheritdoc />
    public partial class AuthorsRelationship : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AuthorID",
                table: "Book",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.ID);
                });

            // Use dynamic SQL so idempotent scripts compile even after Author has been dropped.
            migrationBuilder.Sql("""
                EXEC(N'
                    INSERT INTO dbo.Authors (FirstName, LastName)
                    SELECT DISTINCT
                        LEFT(names.FullName, CHARINDEX(N'' '', names.FullName + N'' '') - 1),
                        COALESCE(NULLIF(LTRIM(SUBSTRING(names.FullName,
                            CHARINDEX(N'' '', names.FullName + N'' '') + 1, 2147483647)), N''''),
                            names.FullName)
                    FROM (
                        SELECT LTRIM(RTRIM(Author)) AS FullName
                        FROM dbo.Book
                    ) AS names
                    WHERE CHARINDEX(N'' '', names.FullName) > 0
                    UNION
                    SELECT NULL, LTRIM(RTRIM(Author))
                    FROM dbo.Book
                    WHERE LTRIM(RTRIM(Author)) <> N''''
                      AND CHARINDEX(N'' '', LTRIM(RTRIM(Author))) = 0;

                    UPDATE book
                    SET AuthorID = author.ID
                    FROM dbo.Book AS book
                    JOIN dbo.Authors AS author
                      ON COALESCE(author.FirstName, N'''') = CASE
                             WHEN CHARINDEX(N'' '', LTRIM(RTRIM(book.Author))) > 0
                             THEN LEFT(LTRIM(RTRIM(book.Author)),
                                  CHARINDEX(N'' '', LTRIM(RTRIM(book.Author))) - 1)
                             ELSE N'''' END
                     AND author.LastName = LTRIM(SUBSTRING(LTRIM(RTRIM(book.Author)),
                         CHARINDEX(N'' '', LTRIM(RTRIM(book.Author))) + 1, 2147483647));
                ');
                """);

            migrationBuilder.DropColumn(
                name: "Author",
                table: "Book");

            migrationBuilder.Sql("""
                IF NOT EXISTS (SELECT 1 FROM dbo.Book)
                   AND NOT EXISTS (SELECT 1 FROM dbo.Publisher)
                   AND NOT EXISTS (SELECT 1 FROM dbo.Authors)
                BEGIN
                    INSERT INTO dbo.Publisher (PublisherName)
                    VALUES (N'Humanitas'), (N'Nemira'), (N'Arthur');

                    INSERT INTO dbo.Authors (FirstName, LastName)
                    VALUES (N'Ana', N'Ionescu'), (N'Mihai', N'Popescu');

                    INSERT INTO dbo.Book (Title, Price, PublishingDate, PublisherID, AuthorID)
                    VALUES
                        (N'Atlasul orașului', 39.90, '20250301',
                         (SELECT ID FROM dbo.Publisher WHERE PublisherName = N'Humanitas'),
                         (SELECT ID FROM dbo.Authors WHERE LastName = N'Ionescu')),
                        (N'O vară la munte', 44.50, '20250915',
                         (SELECT ID FROM dbo.Publisher WHERE PublisherName = N'Arthur'),
                         (SELECT ID FROM dbo.Authors WHERE LastName = N'Popescu'));
                END;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Book_AuthorID",
                table: "Book",
                column: "AuthorID");

            migrationBuilder.AddForeignKey(
                name: "FK_Book_Authors_AuthorID",
                table: "Book",
                column: "AuthorID",
                principalTable: "Authors",
                principalColumn: "ID",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Book_Authors_AuthorID",
                table: "Book");

            migrationBuilder.AddColumn<string>(
                name: "Author",
                table: "Book",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                EXEC(N'
                    UPDATE book
                    SET Author = LTRIM(CONCAT(author.FirstName, N'' '', author.LastName))
                    FROM dbo.Book AS book
                    JOIN dbo.Authors AS author ON author.ID = book.AuthorID;
                ');
                """);

            migrationBuilder.DropTable(
                name: "Authors");

            migrationBuilder.DropIndex(
                name: "IX_Book_AuthorID",
                table: "Book");

            migrationBuilder.DropColumn(
                name: "AuthorID",
                table: "Book");


        }
    }
}

