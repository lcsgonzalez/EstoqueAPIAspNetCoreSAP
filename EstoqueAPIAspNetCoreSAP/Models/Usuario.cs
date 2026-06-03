using EstoqueAPIAspNetCoreSAP.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("usuario")]
public class Usuario
{
    [Key]
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Senha { get; set; }

    public TipoPerfil Perfil { get; set; }

}