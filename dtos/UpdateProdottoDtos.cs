// Dtos/UpdateProdottoDto.cs (request PATCH/PUT)
using System.ComponentModel.DataAnnotations;

namespace ProdottiApi.Dtos;

public record UpdateProdottoDto
{
    [StringLength(100, MinimumLength = 2)]
    public string? Nome { get; init; }

    [Range(0.01, 99999.99)]
    public decimal? Prezzo { get; init; }

    public string? Categoria { get; init; }
}
