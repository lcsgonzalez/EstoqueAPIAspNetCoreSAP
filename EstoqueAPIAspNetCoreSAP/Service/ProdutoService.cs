public class ProdutoService
{
    private readonly ProdutoRepository _produtoRepository;

    public ProdutoService(ProdutoRepository produtoRepository)
    {
        _produtoRepository = produtoRepository;
    }

    public async Task<Produto> Cadastrar(ProdutoDTO dto)
    {
        var produto = new Produto
        {
            Nome = dto.Nome!,
            Descricao = dto.Descricao!,
            Preco = dto.Preco ?? 0,
            QuantidadeEstoque = dto.QuantidadeEstoque ?? 0
        };

        return await _produtoRepository.Adicionar(produto);
    }

    public async Task<List<Produto>> Listar()
    {
        return await _produtoRepository.Listar();
    }

    public async Task<Produto> BuscarPorId(long id)
    {
        var produto = await _produtoRepository.BuscarPorId(id);

        if (produto == null)
            throw new Exception("Produto não encontrado");

        return produto;
    }

    public async Task<Produto> Atualizar(long id, ProdutoDTO dto)
    {
        var produto = await BuscarPorId(id);

        if (!string.IsNullOrWhiteSpace(dto.Nome))
            produto.Nome = dto.Nome;

        if (!string.IsNullOrWhiteSpace(dto.Descricao))
            produto.Descricao = dto.Descricao;

        if (dto.Preco.HasValue)
            produto.Preco = dto.Preco.Value;

        if (dto.QuantidadeEstoque.HasValue &&
            dto.QuantidadeEstoque.Value >= 0)
        {
            produto.QuantidadeEstoque = dto.QuantidadeEstoque.Value;
        }

        return await _produtoRepository.Atualizar(produto);
    }

    public async Task Deletar(long id)
    {
        var produto = await BuscarPorId(id);

        await _produtoRepository.Remover(produto);
    }
}