using CEM.Api.Features.Locations;
using CEM.Api.Features.EmissionsCategories;

namespace CEM.Api.Features.SourceEmissions;

public sealed class SourceEmission
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public short EmissionCategoryId { get; set; }
    public Guid LocationId { get; set; }
    
    public EmissionCategory EmissionCategory { get; set; } = null!;
    public Location Location { get; set; } = null!;
}
