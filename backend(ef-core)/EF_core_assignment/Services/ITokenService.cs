using EF_core_assignment.Models;

namespace EF_core_assignment.Services
{
    public interface ITokenService
    {

        Task<string> CreateJwtToken(ApplicationUser user);
        Task<RefreshTokens> GenerateRefreshToken(string userId);
        Task<RefreshTokens?> GetRefreshToken(string token);
        Task RevokeRefreshToken(RefreshTokens token);

    }
}
