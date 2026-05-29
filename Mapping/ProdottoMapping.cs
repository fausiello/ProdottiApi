using ProdottiApi.Dtos;
using ProdottiApi.Models;

namespace ProdottiApi.Mapping;

public static class ProdottoMapping
{
    public static ProdottoDto ToDto(
        this Prodotto p) =>
        new(p.Id, p.Nome, p.Prezzo,
            p.Categoria);

    public static Prodotto ToEntity(
        this CreateProdottoDto dto) =>
        new(0, dto.Nome, dto.Prezzo,
            dto.Categoria);
}
