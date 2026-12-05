using CEM.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CEM.Api.DataContext.Configurations;

public sealed class ScopeConfiguration : IEntityTypeConfiguration<Scope>
{
    public void Configure(EntityTypeBuilder<Scope> builder)
    {
        builder.ToTable("scopes");
        builder.HasKey(s => s.Id);
        
        builder.Property(s => s.Id)
            .HasColumnName("id")
            .ValueGeneratedOnAdd();

        builder.Property(s => s.Name)
            .HasColumnName("name")
            .HasColumnType("varchar(255)");

        builder.Property(s => s.Description)
            .HasColumnName("description")
            .HasColumnType("varchar(max)");
        
        builder.HasIndex(s => s.Name)
            .IsUnique()
            .HasDatabaseName("UQ_scopes_name");
    }
}