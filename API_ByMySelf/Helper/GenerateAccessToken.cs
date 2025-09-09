using _1721031008_BT1_4.Data;
using _1721031008_BT1_4.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace _1721031008_BT1_4.Helper
{
    public class GenerateAccessToken
    {
        private readonly IConfiguration _configuration;
        private readonly ApiteachingContext _context;
        public GenerateAccessToken(IConfiguration configuration, ApiteachingContext context)
        {
            _configuration = configuration;
            _context = context;
        }

        public string GenerateToken(Account user)
        {
            var roleId = user.RoleUsers.FirstOrDefault()?.RoleId ?? 1;
            var authoClaims = new List<Claim>
    {
        new Claim("Id", user.Id.ToString()),
        new Claim("UserName", user.UserName),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new Claim(JwtRegisteredClaimNames.Email, user.Email),
        new Claim(ClaimTypes.Role, roleId == 1 ? "Admin" : "User")
    };
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var secretKey = jwtSettings["SecretKey"];
            var secretKeyBytes = Encoding.UTF8.GetBytes(secretKey);
            var securityKey = new SymmetricSecurityKey(secretKeyBytes);

            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha512Signature);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: authoClaims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);

        }
        public string GenerateRefreshToken()
        {
            return Guid.NewGuid().ToString(); // Tạo refresh token mới
        }

        public async Task SaveRefreshToken(string jwtId, string refreshToken, int accountId)
        {
            var userToken = new RefreshToken
            {
                JwtId = jwtId,
                Token = refreshToken,
                Expires = DateTime.UtcNow.AddDays(7), // Thời gian sống của refresh token
                CreatedAt = DateTime.UtcNow,
                AccountId = accountId,
                IsUsed = false,
                IsRevoked = false
            };

            await _context.RefreshTokens.AddAsync(userToken); // Thêm token vào DbSet
            await _context.SaveChangesAsync(); // Lưu thay đổi vào cơ sở dữ liệu
        }
        public async Task<RefreshToken?> GetRefreshToken(string token)
        {
            return await _context.RefreshTokens
                .SingleOrDefaultAsync(x => x.Token == token && !x.IsUsed && !x.IsRevoked);
        }

        // Cập nhật trạng thái refresh token
        public async Task MarkRefreshTokenAsUsed(RefreshToken refreshToken)
        {
            refreshToken.IsUsed = true;
            await _context.SaveChangesAsync();
        }
    }
}
