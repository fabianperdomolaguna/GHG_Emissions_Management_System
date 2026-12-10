namespace CEM.Api.Features.Gases;

public sealed class Gas
{
    public short Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}
