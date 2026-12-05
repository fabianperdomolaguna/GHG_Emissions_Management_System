using CEM.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CEM.Api.DataContext.Configurations;

public sealed class ScopeCategoryConfiguration : IEntityTypeConfiguration<ScopeCategory>
{
    public void Configure(EntityTypeBuilder<ScopeCategory> builder)
    {
        builder.ToTable("scopes_categories");
        builder.HasKey(sc => new { sc.EmissionCategoryId, sc.ScopeId });

        builder.Property(sc => sc.EmissionCategoryId)
            .HasColumnName("emissions_category_id")
            .HasColumnType("smallint");
        
        builder.Property(sc => sc.ScopeId)
            .HasColumnName("scope_id")
            .HasColumnType("tinyint");

        builder.HasOne(sc => sc.EmissionCategory)
            .WithMany()
            .HasForeignKey(sc => sc.EmissionCategoryId)
            .HasConstraintName("FK_scope_categories_emissions_categories");

        builder.HasOne(sc => sc.Scope)
            .WithMany()
            .HasForeignKey(sc => sc.ScopeId)
            .HasConstraintName("FK_scope_categories_scopes");
    }
}