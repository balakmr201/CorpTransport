using CorpTransportAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CorpTransportAPI.Infrastructure.Data.Configurations;

public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
{
    public void Configure(EntityTypeBuilder<Vehicle> builder)
    {
        builder.HasKey(v => v.Id);
        builder.Property(v => v.RegistrationNumber).IsRequired().HasMaxLength(20);
        builder.Property(v => v.Make).IsRequired().HasMaxLength(50);
        builder.Property(v => v.Model).IsRequired().HasMaxLength(50);
        builder.Property(v => v.Notes).HasMaxLength(500);
        builder.Property(v => v.Type).HasConversion<string>();
        builder.Property(v => v.Status).HasConversion<string>();

        builder.HasIndex(v => v.RegistrationNumber).IsUnique();
        builder.HasQueryFilter(v => !v.IsDeleted);
    }
}
