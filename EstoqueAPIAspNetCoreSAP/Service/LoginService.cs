using EstoqueAPIAspNetCoreSAP.Common;
using EstoqueAPIAspNetCoreSAP.DTOs;
using EstoqueAPIAspNetCoreSAP.Enums;
using EstoqueAPIAspNetCoreSAP.Repository;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EstoqueAPIAspNetCoreSAP.Service
{
    public class LoginService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public LoginService(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public ResultadoPadrao<object> Login(LoginRequest dto)
        {
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Nome == dto.Nome);

            if (usuario == null || !BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.Senha))
            {
                return ResultadoPadrao<object>.Falha("Nome ou senha inválidos", 401);
            }

            //string role = usuario.Perfil == TipoPerfil.ADMINISTRADOR ? "ADMINISTRADOR" : "OPERADOR";
            string role = usuario.Perfil.ToString().ToUpper();
            var claims = new List<Claim> {
                       new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Role, role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"])
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],       
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: creds
            );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return ResultadoPadrao<object>.Ok(new { token = tokenString });
        }
    }
}
