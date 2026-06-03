using EstoqueAPIAspNetCoreSAP.DTOs;
using EstoqueAPIAspNetCoreSAP.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueAPIAspNetCoreSAP.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : BaseController
    {

        private readonly UsuarioService _usuarioService;

        public UsuarioController(UsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        
        [HttpPost]
        public IActionResult CriarUsuarioOperador(CriarUsuarioRequestDTO dto)
        {
            return Resultado(_usuarioService.CriarUsuario(dto));
        }

    }
}
