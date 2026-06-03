using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("movimentacao")]
public class Movimentacao
{
    [Key]
    public long Id { get; set; }

    public string Tipo { get; set; } = string.Empty;

    public int Quantidade { get; set; }

    [ForeignKey("Produto")]
    public long ProdutoId { get; set; }

    public Produto? Produto { get; set; }
}