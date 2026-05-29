namespace ProdottiApi.Dtos;

public record ProdottoDto(
    int Id,
    string Nome,
    decimal Prezzo,
    string Categoria);
