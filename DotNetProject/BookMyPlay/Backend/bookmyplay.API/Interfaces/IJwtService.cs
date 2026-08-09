using bookmyplay.API.Models;

namespace bookmyplay.API.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
