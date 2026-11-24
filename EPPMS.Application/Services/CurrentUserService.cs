
using EPPMS.Application.Interfaces.Services;

namespace EPPMS.Application.Services;

public sealed class CurrentUserService : ICurrentUserService
{
    public string? MSID => "localdev";
    public string? DisplayName => "Local Developer";
    public string? Email => "localdev@example.invalid";
    public string? Groups => string.Empty;
    public IReadOnlyCollection<string> SecurityGroups =>  Array.Empty<string>();
}
