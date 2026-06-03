using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("movimentacoes")]
public class MovimentacaoController : ControllerBase
{
    private readonly MovimentacaoService _movimentacaoService;

    public MovimentacaoController(MovimentacaoService movimentacaoService)
    {
        _movimentacaoService = movimentacaoService;
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<Movimentacao>> Movimentar(
        [FromBody] MovimentacaoDTO dto)
    {
        var movimentacao = await _movimentacaoService.Movimentar(dto);

        return Ok(movimentacao);
    }

    [Authorize]
    [HttpGet]
    public async Task<ActionResult<List<Movimentacao>>> Listar()
    {
        var movimentacoes = await _movimentacaoService.Listar();

        return Ok(movimentacoes);
    }

    [Authorize]
    [HttpGet("produto/{produtoId}")]
    public async Task<ActionResult<List<Movimentacao>>> ListarPorProduto(
        long produtoId)
    {
        var movimentacoes =
            await _movimentacaoService.ListarPorProduto(produtoId);

        return Ok(movimentacoes);
    }
}