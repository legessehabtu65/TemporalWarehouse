using TemporalWarehouse.Domain.Users;

namespace TemporalWarehouse.Application.Abstractions;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}

