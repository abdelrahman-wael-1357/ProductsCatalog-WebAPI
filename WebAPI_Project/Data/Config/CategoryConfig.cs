using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace WebAPI_Project.Data.Config
{
    public class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name)
                .IsRequired().
                HasMaxLength(100);
        }
    }
}
