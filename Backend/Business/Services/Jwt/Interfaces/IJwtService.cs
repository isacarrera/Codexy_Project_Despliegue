namespace Business.Services.JWTService.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(string username, string role);
    }
}