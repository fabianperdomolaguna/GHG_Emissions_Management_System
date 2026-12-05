using CEM.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CEM.Api.DataContext.Configurations;

public sealed class MonthlyActivityLevelConfiguration : IEntityTypeConfiguration<MonthlyActivityLevel>
{
    public void Configure(EntityTypeBuilder<MonthlyActivityLevel> builder)
    {
        builder.ToTable("monthly_activity_levels");
        builder.HasKey(mal => new { mal.GasActivitySourceId, mal.UnitId, mal.Year, mal.Month });

        builder.Property(mal => mal.GasActivitySourceId)
            .HasColumnName("gas_activity_source_id")
            .HasColumnType("bigint");
        
        builder.Property(mal => mal.UnitId)
            .HasColumnName("unit_id")
            .HasColumnType("smallint");

        builder.Property(mal => mal.Year)
            .HasColumnName("year")
            .HasColumnType("smallint");
        
        builder.Property(mal => mal.Month)
            .HasColumnName("month")
            .HasColumnType("tinyint");

        builder.Property(mal => mal.ActivityLevel)
            .HasColumnName("activity_level")
            .HasColumnType("decimal(16,4)");

        builder.Property(mal => mal.Description)
            .HasColumnName("description")
            .HasColumnType("varchar(255)");

        builder.HasOne(mal => mal.GasActivitySource)
            .WithMany()
            .HasForeignKey(mal => mal.GasActivitySourceId)
            .HasConstraintName("FK_monthly_activity_levels_gas_activity_source");

        builder.HasOne(mal => mal.Unit)
            .WithMany()
            .HasForeignKey(mal => mal.UnitId)
            .HasConstraintName("FK_monthly_activity_levels_units");
    }
}