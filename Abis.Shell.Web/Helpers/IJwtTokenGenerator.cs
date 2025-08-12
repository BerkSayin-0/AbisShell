using Abis.Shell.Domain.Entities;

namespace Abis.Shell.Web.Helpers.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
