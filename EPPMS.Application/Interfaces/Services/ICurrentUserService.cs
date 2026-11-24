using System;
using System.Collections.Generic;
using System.Text;

namespace EPPMS.Application.Interfaces.Services
{
    public interface ICurrentUserService
    {
        string? MSID { get; }
        string? DisplayName { get; }
        string? Email { get; }
        string? Groups { get; }
        IReadOnlyCollection<string> SecurityGroups { get; }
    }
}
