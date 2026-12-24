using SovereignStore.Domain.Entities;

namespace SovereignStore.Application.Common.Interfaces;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
