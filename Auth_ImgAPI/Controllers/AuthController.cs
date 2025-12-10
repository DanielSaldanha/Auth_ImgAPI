using Auth_ImgAPI.Models;
using Auth_ImgAPI.Repositories;
using Auth_ImgAPI.Services;
using AuthImgAPI.TokenPaste;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Scrypt;
using System.IdentityModel.Tokens.Jwt;

namespace Auth_ImgAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository<User> _rep;
        private readonly AppDbContext _context;
        private readonly RefreshTokenService _refreshService;
        public AuthController(IUserRepository<User> rep, AppDbContext context, RefreshTokenService refreshService)
        {
            _context = context;
            _rep = rep;
            _refreshService = refreshService;
        }

        [HttpPost("registrar")]
        public async Task<ActionResult> registrar(User dados)
        {
            if (dados == null) return BadRequest("preencha a ficha");
            var encoder = new ScryptEncoder();
            dados.password = encoder.Encode(dados.password);
            await _rep.register(dados);
            return CreatedAtAction(nameof (registrar), new { id = dados.Id }, dados);
        }

        [HttpPost("Entrar")]
        public async Task<ActionResult> entrar(dadosUsuario dados)
        {
            var user = await _context.GenericPerfil.FirstOrDefaultAsync(u => u.name == dados.name);
            var encoder = new ScryptEncoder();
            if (!encoder.Compare(dados.password, user?.password) || user == null)
            {
                return BadRequest("erro");
            }

            var token = CreateToken.generateToken(dados.name);
            return Ok(token);
        }
        [HttpPost("refresh")]
        [Authorize]
        public async Task<ActionResult> RefreshToken([FromBody] RefreshRequest request)
        {
            // validação básica
            if (request == null || string.IsNullOrWhiteSpace(request.RefreshToken))
                return BadRequest("O refresh token é obrigatório.");

            // busca o refresh token salvo
            var storedToken = await _refreshService.ObterTokenAsync(request.RefreshToken);

            // caso o token não exista ou esteja expirado
            if (storedToken == null || storedToken.ExpiraEm < DateTime.UtcNow)
                return Unauthorized("Refresh token inválido ou expirado.");

            // pega o jti do access token enviado no header Authorization
            var jtiClaim = User.FindFirst(JwtRegisteredClaimNames.Jti);

            if (jtiClaim == null)
            {
                return Unauthorized("Access token inválido: não contém JTI.");
            }

            Console.WriteLine("JTI extraído do access token:");
            Console.WriteLine(jtiClaim.Value);

            // Gera novo access token
            var newAccessToken = CreateToken.generateToken(storedToken.UserName);

            // Gera novo refresh token
            var newRefreshToken = new RefreshToken
            {
                Token = Guid.NewGuid().ToString(),
                UserName = storedToken.UserName,
                ExpiraEm = DateTime.UtcNow.AddDays(7)
            };

            // Salva novo refresh token
            await _refreshService.SalvarTokenAsync(newRefreshToken);

            // Revoga o token antigo
            await _refreshService.RevogarTokenAsync(request.RefreshToken);

            return Ok(new
            {
                accessToken = newAccessToken,
                refreshToken = newRefreshToken.Token
            });
        }



        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromServices] ITokenBlacklistService blacklist)
        {
            var authHeader = Request.Headers["Authorization"].ToString();

            if (!authHeader.StartsWith("Bearer "))
                return BadRequest("Token não informado.");

            var token = authHeader.Substring("Bearer ".Length).Trim();

            var handler = new JwtSecurityTokenHandler();
            var jwtObj = handler.ReadJwtToken(token);

            var jti = jwtObj.Claims.First(c => c.Type == JwtRegisteredClaimNames.Jti).Value;
            var exp = jwtObj.ValidTo - DateTime.UtcNow; // tempo restante

            await blacklist.AddToBlacklistAsync(jti, exp);

            return Ok("Logout realizado, token revogado.");
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult> me(int id)
        {
            var user = await _rep.getMe(id);
            return Ok(user);
        }
    }
    public class dadosUsuario { public string? name { get; set; } public string? password { get; set; } }

    public class RefreshRequest
    {
        public string RefreshToken { get; set; }
    }
}
