using CEM.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CEM.Api.DataContext.Configurations;

public sealed class EmissionConfiguration : IEntityTypeConfiguration<Emission>
{
    public void Configure(EntityTypeBuilder<Emission> builder)
    {
        builder.ToTable("emissions");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(e => e.EmissionValue)
            .HasColumnName("emission_value")
            .HasColumnType("decimal(16,4)");

        builder.Property(e => e.UnitId)
            .HasColumnName("unit_id")
            .HasColumnType("smallint");

        builder.Property(e => e.CalcDate)
            .HasColumnName("calc_date")
            .HasColumnType("smalldatetime");

        builder.Property(e => e.Year)
            .HasColumnName("year")
            .HasColumnType("smallint");

        builder.Property(e => e.Month)
            .HasColumnName("month")
            .HasColumnType("tinyint");

        builder.Property(e => e.SourceEmissionId)
            .HasColumnName("source_emission_id")
            .HasColumnType("uniqueidentifier");

        builder.Property(e => e.GasId)
            .HasColumnName("gas_id")
            .HasColumnType("smallint");

        builder.HasOne(e => e.Unit)
            .WithMany()
            .HasForeignKey(e => e.UnitId)
            .HasConstraintName("FK_emissions_units");

        builder.HasOne(e => e.SourceEmission)
            .WithMany()
            .HasForeignKey(e => e.SourceEmissionId)
            .HasConstraintName("FK_emissions_source_emissions");

        builder.HasOne(e => e.Gas)
            .WithMany()
            .HasForeignKey(e => e.GasId)
            .HasConstraintName("FK_emissions_gases");
    }
}