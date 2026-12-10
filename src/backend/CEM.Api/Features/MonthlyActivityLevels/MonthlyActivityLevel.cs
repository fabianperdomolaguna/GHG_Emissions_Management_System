using CEM.Api.Features.Units;
using CEM.Api.Features.GasActivitySources;

namespace CEM.Api.Features.MonthlyActivityLevels;

public sealed class MonthlyActivityLevel
{
    public long GasActivitySourceId { get; set; }
    public short UnitId { get; set; }
    public short Year { get; set; }
    public byte Month { get; set; }
    public decimal ActivityLevel { get; set; }
    public string? Description { get; set; }

    public GasActivitySource GasActivitySource { get; set; } = null!;
    public Unit Unit { get; set; } = null!;
}
