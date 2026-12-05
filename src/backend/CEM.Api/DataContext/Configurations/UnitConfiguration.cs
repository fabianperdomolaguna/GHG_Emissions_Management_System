using CEM.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CEM.Api.DataContext.Configurations;

public sealed class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
    public void Configure(EntityTypeBuilder<Unit> builder)
    {
        builder.ToTable("units");
        builder.HasKey(u => u.Id);
        
        builder.Property(u => u.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(u => u.Name)
            .HasColumnName("name")
            .HasColumnType("varchar(255)");

        builder.Property(u => u.Symbol)
            .HasColumnName("symbol")
            .HasColumnType("varchar(10)");
        
        builder.Property(u => u.Category)
            .HasColumnName("category")
            .HasColumnType("varchar(255)");
        
        builder.HasIndex(u => u.Name)
            .IsUnique()
            .HasDatabaseName("UQ_units_name");

        builder.HasIndex(u => u.Symbol)
            .IsUnique()
            .HasDatabaseName("UQ_units_symbol");
    }
}