using Library.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Data.Configurations;

public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.ToTable("Books");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).IsRequired().HasMaxLength(300);
        builder.Property(x => x.Author).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Isbn).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Category).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.CoverTheme).IsRequired().HasMaxLength(30).HasDefaultValue("tech");
        builder.Property(x => x.CoverImageUrl).HasMaxLength(500);
        builder.Property(x => x.PreviewPdfUrl).HasMaxLength(500);
        builder.Property(x => x.PreviewPageCount).HasDefaultValue(5).IsRequired();
        builder.Property(x => x.Publisher).HasMaxLength(150);
        builder.Property(x => x.IsFeatured).HasDefaultValue(false).IsRequired();
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("NOW()").IsRequired();
        builder.HasIndex(x => x.Title);
        builder.HasIndex(x => x.Category);
        builder.HasIndex(x => x.ShelfId);

        builder.HasOne(x => x.Shelf)
            .WithMany(x => x.Books)
            .HasForeignKey(x => x.ShelfId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasData(SeedData.Books);
    }
}