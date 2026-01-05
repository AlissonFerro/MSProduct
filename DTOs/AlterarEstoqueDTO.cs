using System.ComponentModel.DataAnnotations;

namespace MSProdutos.DTOs;

public record AlterarEstoqueDTO(
    [Required(ErrorMessage = "A quantidade em estoque é obrigatória")]
    [Range(0, int.MaxValue, ErrorMessage = "O estoque não pode ser negativo")]
    int Estoque
);