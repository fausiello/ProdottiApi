// Dtos/CreateProdottoDto.cs (request)
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProdottiApi.Dtos;

public record CreateProdottoDto : IValidatableObject
{
    [Required(ErrorMessage =
        "Il nome è obbligatorio")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage =
        "Nome tra 2 e 100 caratteri")]
    public string Nome { get; init; } = "";

    [Range(0.01, 99999.99,
        ErrorMessage =
        "Prezzo tra 0.01 e 99999.99")]
    public decimal Prezzo { get; init; }

    [Required(ErrorMessage =
        "La categoria è obbligatoria")]
    public string Categoria { get; init; }
        = "";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Categoria != null && Categoria.Equals("Premium", System.StringComparison.OrdinalIgnoreCase) && Prezzo <= 100m)
        {
            yield return new ValidationResult(
                "Il prezzo deve essere maggiore di 100 per i prodotti Premium.",
                new[] { nameof(Prezzo) });
        }
    }
}
