using CEM.Api.Features.Gases;
using CEM.Api.Features.SourceEmissions;
using CEM.Api.Features.Units;

namespace CEM.Api.Features.Emissions;

public sealed class Emission
{
    public long Id { get; set; }
    public decimal EmissionValue { get; set; }
    public short UnitId { get; set; }
    public DateTime CalcDate { get; set; }
    public short Year { get; set; }
    public byte Month { get; set; }
    public Guid SourceEmissionId { get; set; }
    public short GasId { get; set; }

    public Unit Unit { get; set; } = null!;
    public SourceEmission SourceEmission { get; set; } = null!;
    public Gas Gas { get; set; } = null!;   
}
