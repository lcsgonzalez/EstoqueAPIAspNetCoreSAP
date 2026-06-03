public class MovimentacaoService
{
    private readonly MovimentacaoRepository _movimentacaoRepository;
    private readonly ProdutoRepository _produtoRepository;

    public MovimentacaoService(
        MovimentacaoRepository movimentacaoRepository,
        ProdutoRepository produtoRepository)
    {
        _movimentacaoRepository = movimentacaoRepository;
        _produtoRepository = produtoRepository;
    }

    public async Task<Movimentacao> Movimentar(MovimentacaoDTO dto)
    {
        var produto = await _produtoRepository.BuscarPorId(dto.ProdutoId);

        if (produto == null)
            throw new Exception("Produto não encontrado");

        if (dto.Tipo.Equals("ENTRADA", StringComparison.OrdinalIgnoreCase))
        {
            produto.QuantidadeEstoque += dto.Quantidade;
        }
        else if (dto.Tipo.Equals("SAIDA", StringComparison.OrdinalIgnoreCase))
        {
            if (dto.Quantidade > produto.QuantidadeEstoque)
            {
                throw new Exception(
                    $"Saída não permitida: estoque insuficiente. Disponível: {produto.QuantidadeEstoque}. Solicitado: {dto.Quantidade}");
            }

            produto.QuantidadeEstoque -= dto.Quantidade;
        }
        else
        {
            throw new Exception(
                "Tipo de movimentação inválido. Use ENTRADA ou SAIDA");
        }
       
        await _produtoRepository.Atualizar(produto);

        var movimentacao = new Movimentacao
        {
            ProdutoId = produto.Id,
            Produto = produto,
            Tipo = dto.Tipo.ToUpper(),
            Quantidade = dto.Quantidade
        };

        await _movimentacaoRepository.Adicionar(movimentacao);

        return movimentacao;
    }

    public async Task<List<Movimentacao>> Listar()
    {
        return await _movimentacaoRepository.Listar();
    }

    public async Task<List<Movimentacao>> ListarPorProduto(long produtoId)
    {
        return await _movimentacaoRepository.BuscarPorProdutoId(produtoId);
    }
}