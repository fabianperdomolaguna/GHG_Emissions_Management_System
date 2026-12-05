namespace CEM.Api.Domain.Entities;

public sealed class Scope
{
    public byte Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

}