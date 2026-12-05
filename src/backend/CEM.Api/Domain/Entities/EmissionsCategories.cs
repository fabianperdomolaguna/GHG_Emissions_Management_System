namespace CEM.Api.Domain.Entities;

public sealed class EmissionCategory
{
    public short Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

}