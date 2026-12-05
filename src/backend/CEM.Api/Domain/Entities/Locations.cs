namespace CEM.Api.Domain.Entities;

public sealed class Location
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public byte CompanyId { get; set; }
    
    public Company Company { get; set; } = null!;
}