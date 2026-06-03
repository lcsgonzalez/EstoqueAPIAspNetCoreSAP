using EstoqueAPIAspNetCoreSAP.DTOs;

namespace EstoqueAPIAspNetCoreSAP.Repository
{
    public class UsuarioRepository
    {

        private readonly AppDbContext _context;

        public UsuarioRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Usuario> Adicionar(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return usuario;
        }

    }
}
