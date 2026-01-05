using Microsoft.AspNetCore.Mvc;
using MSProdutos.DTOs;
using MSProdutos.Models;
using MSProdutos.Services;

namespace MSProdutos.Controllers;

[ApiController]
[Route("api/produtos")]
public class ProdutoController : ControllerBase
{
    private readonly ProdutoService _service;

    public ProdutoController(ProdutoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _service.GetAll());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetById(id);
        if(!result.Sucesso)
            return NotFound(new { message = result.Mensagem });

        return Ok(result.Dados);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProdutoCreateDTO dto)
    {
        var produtoCriado = await _service.Create(dto);

        var response = new ProdutoResponseDTO(
            produtoCriado.Id,
            produtoCriado.Nome,
            produtoCriado.Preco,
            produtoCriado.Estoque > 0
        );

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, produtoCriado);
    } 

    [HttpPut]
    public async Task<IActionResult> Modify(ProdutoModificadoDTO dto, int id)
    {
        var result = await _service.Modify(id, dto);
        if(!result.Sucesso)
            return NotFound(new { message = result.Mensagem });

        return NoContent();
    }

    [HttpPatch]
    public async Task<IActionResult> AlterarEstoque(AlterarEstoqueDTO dto, int id)
    {
       var result = await _service.AlterarEstoque(id, dto);
       if(!result.Sucesso)
            return NotFound(new { message = result.Mensagem });

        return NoContent();
    }
}
