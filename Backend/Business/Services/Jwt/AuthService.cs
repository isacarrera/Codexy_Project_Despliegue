using Business.Services.JWTService.Interfaces;
using Entity.Context;
using Entity.DTOs.Auth;
using Microsoft.EntityFrameworkCore;
using Utilities.Helpers;

namespace Business.Services.JWTService
{
    public class AuthService
    {
        private readonly AppDbContext _context;
        private readonly IJwtService _jwtService;

        public AuthService(AppDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }   

        public async Task<LoginResponseDTO> AuthenticateAsync(LoginRequestDTO loginRequest)
        {
            var user = await _context.User
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Where(u => u.Active == true)
                .FirstOrDefaultAsync(u => u.Username == loginRequest.Username);

            if (user == null || !PasswordHelper.Verify(user.Password, loginRequest.Password))
                return null!;

            var role = user.UserRoles.FirstOrDefault()?.Role?.Name ?? "Usuario";
            var token = _jwtService.GenerateToken(user.Username, role);

            return new LoginResponseDTO
            {
                Token = token
            };
        }
    }
}
