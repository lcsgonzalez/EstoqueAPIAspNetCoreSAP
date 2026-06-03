using Microsoft.EntityFrameworkCore;

public class MovimentacaoRepository
{
    private readonly AppDbContext _context;

    public MovimentacaoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Movimentacao> Adicionar(Movimentacao movimentacao)
    {
        _context.Movimentacoes.Add(movimentacao);
        await _context.SaveChangesAsync();

        return movimentacao;
    }

    public async Task<List<Movimentacao>> Listar()
    {
        return await _context.Movimentacoes
            .Include(m => m.Produto)
            .ToListAsync();
    }

    public async Task<List<Movimentacao>> BuscarPorProdutoId(long produtoId)
    {
        return await _context.Movimentacoes
            .Include(m => m.Produto)
            .Where(m => m.ProdutoId == produtoId)
            .ToListAsync();
    }
}