namespace CEM.Api.Features.Scopes;

public sealed class Scope
{
    public byte Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}
