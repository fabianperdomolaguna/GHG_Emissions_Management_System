using CEM.Api.Features.Gases;
using CEM.Api.Features.SourceEmissions;

namespace CEM.Api.Features.GasActivitySources;

public sealed class GasActivitySource
{
    public long Id { get; set; }
    public short GasId { get; set; }
    public Guid SourceEmissionId { get; set; }

    public Gas Gas { get; set; } = null!;
    public SourceEmission SourceEmission { get; set; } = null!;
}
