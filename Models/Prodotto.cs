namespace ProdottiApi.Models;

public record Prodotto(
    int Id,
    string Nome,
    decimal Prezzo,
    string Categoria);

