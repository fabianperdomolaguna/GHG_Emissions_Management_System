using CEM.Api.Features.Companies;

namespace CEM.Api.Features.Locations;

public sealed class Location
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public short CompanyId { get; set; }
    
    public Company Company { get; set; } = null!;
}
