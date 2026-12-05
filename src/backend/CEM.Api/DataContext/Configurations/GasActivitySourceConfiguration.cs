using CEM.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CEM.Api.DataContext.Configurations;

public sealed class GasActivitySourceConfiguration : IEntityTypeConfiguration<GasActivitySource>
{
    public void Configure(EntityTypeBuilder<GasActivitySource> builder)
    {
        builder.ToTable("gas_activity_sources");
        builder.HasKey(gas => gas.Id);

        builder.Property(gas => gas.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(gas => gas.GasId)
            .HasColumnName("gas_id")
            .HasColumnType("smallint");
        
        builder.Property(gas => gas.SourceEmissionId)
            .HasColumnName("source_emission_id")
            .HasColumnType("uniqueidentifier");

        builder.HasOne(gas => gas.Gas)
            .WithMany()
            .HasForeignKey(gas => gas.GasId)
            .HasConstraintName("FK_gas_activity_source_gases");

        builder.HasOne(gas => gas.SourceEmission)
            .WithMany()
            .HasForeignKey(gas => gas.SourceEmissionId)
            .HasConstraintName("FK_gas_activity_source_source_emissions");

        builder.HasIndex(gas => new { gas.GasId, gas.SourceEmissionId })
            .IsUnique()
            .HasDatabaseName("UQ_gas_activity_source_gas_id_source_emission_id");
    }
}