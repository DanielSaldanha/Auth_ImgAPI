using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthImgAPI.TokenPaste
{
    public static class CreateToken
    {
        private const string secretkey = "m1nh@_Ultr@_ch@v3_s3cr3t@_&_F0rt3";
        private const string issuer = "AuthImgAPI";
        private const string audience = "AuthImgAPIUsers";

        public static string generateToken(string username)
        {
            var tokenhandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(secretkey);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),

                // CLAIM OBRIGATÓRIA PARA REFRESH/BLOCKLIST
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var tokendescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddMinutes(15),

                Issuer = issuer,
                Audience = audience,

                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };

            var token = tokenhandler.CreateToken(tokendescriptor);
            return tokenhandler.WriteToken(token);
        }
    }
}

