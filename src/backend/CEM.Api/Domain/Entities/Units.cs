namespace CEM.Api.Domain.Entities;

public sealed class Unit
{
    public short Id { get; set; }
    public string Name { get; set; } = null!;
    public string Symbol { get; set; } = null!;
    public string Category { get; set; } = null!;

}