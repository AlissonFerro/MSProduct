namespace MSProdutos.DTOs;

public record ProdutoResponseDTO(
    int Id,
    string Nome,
    decimal Preco,
    bool TemEstoque
);