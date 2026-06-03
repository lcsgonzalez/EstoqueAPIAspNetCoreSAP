using Microsoft.EntityFrameworkCore;

public class ProdutoRepository
{
    private readonly AppDbContext _context;

    public ProdutoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Produto> Adicionar(Produto produto)
    {
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();

        return produto;
    }

    public async Task<List<Produto>> Listar()
    {
        return await _context.Produtos.ToListAsync();
    }

    public async Task<Produto?> BuscarPorId(long id)
    {
        return await _context.Produtos.FindAsync(id);
    }

    public async Task<Produto> Atualizar(Produto produto)
    {
        _context.Produtos.Update(produto);
        await _context.SaveChangesAsync();

        return produto;
    }

    public async Task Remover(Produto produto)
    {
        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();
    }
}