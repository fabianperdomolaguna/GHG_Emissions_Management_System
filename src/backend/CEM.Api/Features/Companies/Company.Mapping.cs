using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CEM.Api.Features.Companies;

public sealed class CompanyMapping : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable("companies");
        builder.HasKey(c => c.Id);
        
        builder.Property(c => c.Id)
            .HasColumnName("id")
            .HasColumnType("smallint")
            .ValueGeneratedOnAdd();

        builder.Property(c => c.Name)
            .HasColumnName("name")
            .HasColumnType("varchar(255)")
            .UseCollation("SQL_Latin1_General_CP1_CI_AS");

        builder.Property(c => c.Country)
            .HasColumnName("country")
            .HasColumnType("varchar(150)");

        builder.Property(c => c.Description)
            .HasColumnName("description")
            .HasColumnType("varchar(max)");
        
        builder.HasIndex(c => c.Name)
            .IsUnique()
            .HasDatabaseName("UQ_companies_name");
    }
}
