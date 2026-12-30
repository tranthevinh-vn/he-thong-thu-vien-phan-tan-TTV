using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Library.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCatalogSearchIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("CREATE EXTENSION IF NOT EXISTS pg_trgm;");

            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS ix_books_title_trgm ON \"Books\" USING gin (\"Title\" gin_trgm_ops);");
            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS ix_books_author_trgm ON \"Books\" USING gin (\"Author\" gin_trgm_ops);");
            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS ix_books_isbn_trgm ON \"Books\" USING gin (\"Isbn\" gin_trgm_ops);");
            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS ix_books_publisher_trgm ON \"Books\" USING gin (\"Publisher\" gin_trgm_ops);");
            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS ix_books_category_trgm ON \"Books\" USING gin (\"Category\" gin_trgm_ops);");
            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS ix_books_description_trgm ON \"Books\" USING gin (\"Description\" gin_trgm_ops);");

            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS ix_books_archived_title ON \"Books\" (\"IsArchived\", \"Title\");");
            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS ix_books_archived_publish_year ON \"Books\" (\"IsArchived\", \"PublishYear\");");
            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS ix_books_archived_featured ON \"Books\" (\"IsArchived\", \"IsFeatured\");");
            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS ix_books_archived_shelf ON \"Books\" (\"IsArchived\", \"ShelfId\");");

            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS ix_book_copies_book_archived_status_branch ON \"BookCopies\" (\"BookId\", \"IsArchived\", \"Status\", \"BranchId\");");
            migrationBuilder.Sql("CREATE INDEX IF NOT EXISTS ix_book_copies_branch_archived_status_book ON \"BookCopies\" (\"BranchId\", \"IsArchived\", \"Status\", \"BookId\");");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_book_copies_branch_archived_status_book;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_book_copies_book_archived_status_branch;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_books_archived_shelf;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_books_archived_featured;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_books_archived_publish_year;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_books_archived_title;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_books_description_trgm;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_books_category_trgm;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_books_publisher_trgm;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_books_isbn_trgm;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_books_author_trgm;");
            migrationBuilder.Sql("DROP INDEX IF EXISTS ix_books_title_trgm;");
        }
    }
}
