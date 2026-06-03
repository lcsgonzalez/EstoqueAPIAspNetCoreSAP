using EstoqueAPIAspNetCoreSAP.Common;
using EstoqueAPIAspNetCoreSAP.DTOs;
using EstoqueAPIAspNetCoreSAP.Repository;

namespace EstoqueAPIAspNetCoreSAP.Service
{
    public class UsuarioService
    {

        private readonly AppDbContext _context;
        private readonly UsuarioRepository _usuarioRepository;
        public UsuarioService(AppDbContext context, UsuarioRepository usuarioRepository)
        {
            _context = context;
            _usuarioRepository = usuarioRepository;
        }

        public ResultadoPadrao<object> CriarUsuario(CriarUsuarioRequestDTO dto)
        {
            var existe = _context.Usuarios.Any(u => u.Nome == dto.Nome);

            if (existe)
                return ResultadoPadrao<object>.Falha("Usuário já existe", 404);

            var usuario = new Usuario
            {
                Nome = dto.Nome,
                Senha = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
                Perfil = dto.Perfil
            };

            _usuarioRepository.Adicionar(usuario);

            return ResultadoPadrao<object>.Ok("Usuario criado com sucesso");
        }
    }
}
