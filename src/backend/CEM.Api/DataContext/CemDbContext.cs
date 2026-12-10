using Microsoft.EntityFrameworkCore;
using CEM.Api.Features.Companies;
using CEM.Api.Features.Emissions;
using CEM.Api.Features.EmissionsCategories;
using CEM.Api.Features.GasActivitySources;
using CEM.Api.Features.Gases;
using CEM.Api.Features.Locations;
using CEM.Api.Features.MonthlyActivityLevels;
using CEM.Api.Features.Scopes;
using CEM.Api.Features.ScopesCategories;
using CEM.Api.Features.SourceEmissions;
using CEM.Api.Features.Units;

namespace CEM.Api.DataContext;

public sealed class CemDbContext(DbContextOptions<CemDbContext> options) : DbContext(options)
{
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<SourceEmission> SourceEmissions => Set<SourceEmission>();
    public DbSet<GasActivitySource> GasActivitySources => Set<GasActivitySource>();
    public DbSet<MonthlyActivityLevel> MonthlyActivityLevels => Set<MonthlyActivityLevel>();
    public DbSet<Emission> Emissions => Set<Emission>();
    public DbSet<Gas> Gases => Set<Gas>();
    public DbSet<Unit> Units => Set<Unit>();
    public DbSet<Scope> Scopes => Set<Scope>();
    public DbSet<ScopeCategory> ScopeCategories => Set<ScopeCategory>();
    public DbSet<EmissionCategory> EmissionCategories => Set<EmissionCategory>();
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CemDbContext).Assembly);
    }
}
