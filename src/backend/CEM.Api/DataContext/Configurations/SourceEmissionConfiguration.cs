using CEM.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CEM.Api.DataContext.Configurations;

public sealed class SourceEmissionConfiguration : IEntityTypeConfiguration<SourceEmission>
{
    public void Configure(EntityTypeBuilder<SourceEmission> builder)
    {
        builder.ToTable("source_emissions");
        builder.HasKey(se => se.Id);

        builder.Property(se => se.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(se => se.Name)
            .HasColumnName("name")
            .HasColumnType("varchar(255)");
        
        builder.Property(se => se.Description)
            .HasColumnName("description")
            .HasColumnType("varchar(max)");

        builder.Property(se => se.EmissionCategoryId)
            .HasColumnName("emissions_category_id")
            .HasColumnType("smallint");
        
        builder.Property(se => se.LocationId)
            .HasColumnName("location_id")
            .HasColumnType("uniqueidentifier");

        builder.HasOne(se => se.EmissionCategory)
            .WithMany()
            .HasForeignKey(se => se.EmissionCategoryId)
            .HasConstraintName("FK_source_emissions_emissions_categories");

        builder.HasOne(se => se.Location)
            .WithMany()
            .HasForeignKey(se => se.LocationId)
            .HasConstraintName("FK_source_emissions_locations");

        builder.HasIndex(se => new { se.Name, se.LocationId })
            .IsUnique()
            .HasDatabaseName("UQ_source_emissions_name_source_emissions_location_id");
    }
}