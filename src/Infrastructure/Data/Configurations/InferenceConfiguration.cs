using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configurations
{
    public class InferenceConfiguration : IEntityTypeConfiguration<Inference>
    {
        public void Configure(EntityTypeBuilder<Inference> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Field).IsRequired().HasMaxLength(255);
            builder.Property(e => e.Value).IsRequired().HasMaxLength(1000);
            builder.Property(e => e.UserId).IsRequired(false);
            builder.Property(e => e.CreatedAt).IsRequired().HasDefaultValueSql("CURRENT_TIMESTAMP");
            builder.Property(e => e.UpdatedAt).IsRequired(false);
            builder.HasIndex(e => e.UserId);
        }
    }
}