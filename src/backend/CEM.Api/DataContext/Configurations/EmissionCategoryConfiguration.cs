using CEM.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CEM.Api.DataContext.Configurations;

public sealed class EmissionCategoryConfiguration : IEntityTypeConfiguration<EmissionCategory>
{
    public void Configure(EntityTypeBuilder<EmissionCategory> builder)
    {
        builder.ToTable("emissions_categories");
        builder.HasKey(ec => ec.Id);
        
        builder.Property(ec => ec.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(ec => ec.Name)
            .HasColumnName("name")
            .HasColumnType("varchar(255)");

        builder.Property(ec => ec.Description)
            .HasColumnName("description")
            .HasColumnType("varchar(max)");
        
        builder.HasIndex(ec => ec.Name)
            .IsUnique()
            .HasDatabaseName("UQ_emissions_categories_name");
    }
}