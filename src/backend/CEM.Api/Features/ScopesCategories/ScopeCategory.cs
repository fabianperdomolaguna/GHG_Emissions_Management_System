using CEM.Api.Features.Scopes;
using CEM.Api.Features.EmissionsCategories;

namespace CEM.Api.Features.ScopesCategories;

public sealed class ScopeCategory
{
    public short EmissionCategoryId { get; set; }
    public byte ScopeId { get; set; }
    
    public EmissionCategory EmissionCategory { get; set; } = null!;
    public Scope Scope { get; set; } = null!;
}
