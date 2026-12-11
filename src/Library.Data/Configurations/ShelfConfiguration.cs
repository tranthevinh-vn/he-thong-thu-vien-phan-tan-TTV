using Library.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Data.Configurations;

public class ShelfConfiguration : IEntityTypeConfiguration<Shelf>
{
    public void Configure(EntityTypeBuilder<Shelf> builder)
    {
        builder.ToTable("Shelves");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(150);
        builder.Property(x => x.AreaCode).IsRequired().HasMaxLength(50);
        builder.Property(x => x.Animal).IsRequired().HasMaxLength(30);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.HasIndex(x => x.Name);

        builder.HasData(SeedData.Shelves);
    }
}
