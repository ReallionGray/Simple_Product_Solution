using ProductApi.Models;

namespace ProductApi.Services;

public interface IJwtTokenService
{
    string GenerateToken(string userName);
}
