using CEM.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CEM.Api.DataContext.Configurations;

public sealed class GasConfiguration : IEntityTypeConfiguration<Gas>
{
    public void Configure(EntityTypeBuilder<Gas> builder)
    {
        builder.ToTable("gases");
        builder.HasKey(g => g.Id);
        
        builder.Property(g => g.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(g => g.Name)
            .HasColumnName("name")
            .HasColumnType("varchar(255)");

        builder.Property(g => g.Description)
            .HasColumnName("description")
            .HasColumnType("varchar(max)");
        
        builder.HasIndex(g => g.Name)
            .IsUnique()
            .HasDatabaseName("UQ_gases_name");
    }
}