using System.ComponentModel.DataAnnotations;

namespace EstoqueAPIAspNetCoreSAP.DTOs
{
    public class LoginRequest
    {
        [Required]
        public string Nome { get; set; }

        [Required]
        public string Senha { get; set; }
    }
}
