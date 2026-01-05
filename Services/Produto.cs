using Microsoft.EntityFrameworkCore;
using MSProdutos.Data;
using MSProdutos.Models;
using MSProdutos.DTOs;

namespace MSProdutos.Services;

public class ProdutoService
{
    private readonly AppDbContext _context;
    public ProdutoService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Produto>> GetAll() =>
        await _context.Produtos.ToListAsync();

    public async Task<(bool Sucesso, Produto? Dados, string Mensagem)> GetById(int id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null)
            return (false, null, "Produto não encontrado");

        return (true, produto, string.Empty);
    }
    public async Task<Produto> Create(ProdutoCreateDTO dto)
    {
        var novoProduto = new Produto
        {
            Nome = dto.Nome,
            Descricao = dto.Descricao,
            Preco = dto.Preco,
            Estoque = dto.Estoque
        };
        _context.Produtos.Add(novoProduto);
        await _context.SaveChangesAsync();

        return novoProduto;
    }

    public async Task SoftDelete(int id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto != null)
        {
            produto.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task GetTrashed()
    {
        var lixeira = await _context.Produtos
        .IgnoreQueryFilters()
        .Where(l => l.DeletedAt != null)
        .ToListAsync();
    }

    public async Task<(bool Sucesso, string Mensagem)> Modify(int id, ProdutoModificadoDTO dto)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto == null)
            return (false, "Produto não encontrado");

        produto.Estoque = dto.Estoque;
        produto.Descricao = dto.Descricao;
        produto.Nome = dto.Nome;
        produto.Preco = dto.Preco;

        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }

    public async Task<(bool Sucesso, string Mensagem)> AlterarEstoque(int id, AlterarEstoqueDTO dto)
    {
        var (Sucesso, Dados, Mensagem) = await GetById(id);
        if(!Sucesso || Dados == null)
            return (Sucesso, Mensagem);

        Produto produto = Dados;
        produto.Estoque = dto.Estoque;

        await _context.SaveChangesAsync();
        return (true, string.Empty);
    }
}