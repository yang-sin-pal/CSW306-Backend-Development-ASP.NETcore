using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

#nullable disable

namespace LibraryManagement.Migrations
{
    /// <inheritdoc />
    public partial class BackfillAuthors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                INSERT INTO Authors (Name)
                SELECT DISTINCT AuthorName
                FROM Books
                WHERE AuthorName IS NOT NULL
            ");

            migrationBuilder.Sql(@"
                UPDATE Books
                SET AuthorId = a.Id
                FROM Books b
                JOIN Authors a ON b.AuthorName = a.Name
                WHERE b.AuthorName IS NOT NULL
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
