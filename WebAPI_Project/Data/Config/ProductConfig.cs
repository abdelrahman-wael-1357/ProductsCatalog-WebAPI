using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebAPI_Project.Data.Config
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Name)
                .IsRequired().
                HasMaxLength(500);
            builder.Property(p => p.Description)
                .IsRequired();
            builder.Property(p => p.Price)
                .IsRequired()
                .HasColumnType("decimal(10,2)");
            builder.Property(p => p.Quantity)
                .IsRequired();
            builder.Property(p => p.CategoryId)
                .IsRequired(false);
            builder.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
