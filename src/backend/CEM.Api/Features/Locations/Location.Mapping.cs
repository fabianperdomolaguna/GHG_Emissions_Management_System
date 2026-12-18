using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CEM.Api.Features.Locations;

public sealed class LocationMapping : IEntityTypeConfiguration<Location>
{
    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("locations");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(l => l.Name)
            .HasColumnName("name")
            .HasColumnType("varchar(255)");

        builder.Property(l => l.CompanyId)
            .HasColumnName("company_id")
            .HasColumnType("smallint");

        builder.HasOne(l => l.Company)
            .WithMany()
            .HasForeignKey(l => l.CompanyId)
            .HasConstraintName("FK_locations_companies");

        builder.HasIndex(l => l.Name)
            .IsUnique()
            .HasDatabaseName("UQ_locations_name");
    }
}
