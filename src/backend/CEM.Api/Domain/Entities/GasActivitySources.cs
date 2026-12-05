namespace CEM.Api.Domain.Entities;

public sealed class GasActivitySource
{
    public long Id { get; set; }
    public short GasId { get; set; }
    public Guid SourceEmissionId { get; set; }

    public Gas Gas { get; set; } = null!;
    public SourceEmission SourceEmission { get; set; } = null!;
}