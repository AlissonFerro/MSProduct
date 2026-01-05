using System.ComponentModel.DataAnnotations;

namespace MSProdutos.DTOs;

public record ProdutoModificadoDTO(
    [Required(ErrorMessage = "O nome do produto é obrigatório")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "O nome deve conter de 3 a 100 caracteres")]
    string Nome,

    [Required(ErrorMessage = "A descrição é obrigatória")]
    [MaxLength(500, ErrorMessage = "A descrição não pode exceder 500 caracteres")]
    string Descricao,

    [Required(ErrorMessage = "O preço é obrigatório")]
    [Range(0.01, 100000, ErrorMessage = "O preço deve ser enter 0.01 e 100000")]
    decimal Preco,

    [Required(ErrorMessage = "A quantidade em estoque é obrigatória")]
    [Range(0, int.MaxValue, ErrorMessage = "O estoque não pode ser negativo")]
    int Estoque
);