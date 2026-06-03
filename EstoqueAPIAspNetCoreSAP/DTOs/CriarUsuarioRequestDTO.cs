using EstoqueAPIAspNetCoreSAP.Enums;
using System.ComponentModel.DataAnnotations;

namespace EstoqueAPIAspNetCoreSAP.DTOs
{
    public class CriarUsuarioRequestDTO
    {
        [Required]
        public string Nome { get; set; }

        [Required]
        public string Senha { get; set; }

        [Required]
        public TipoPerfil Perfil { get; set; }
    }
}
