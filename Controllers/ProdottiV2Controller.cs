using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using ProdottiApi.Dtos;
using ProdottiApi.Mapping;
using ProdottiApi.Services;
namespace ProdottiApi.Controllers;
using System.Text.Json;
using ProdottiApi.dtos;
using ProdottiApi.Helpers;
using ProdottiApi.Models;

[ApiVersion(2.0)]
[Route("api/v{version:apiVersion}/prodotti")]
[ApiController]
public class ProdottiV2Controller
    : ControllerBase
{
    private readonly IProdottoService _svc;

    public ProdottiV2Controller(
        IProdottoService svc) => _svc = svc;

    [HttpGet]
public ActionResult<List<ProdottoDto>> GetAll(
    [FromQuery] ProdottiQueryParams query)
{
    var prodotti = _svc.GetAll();

    // Filtering
    if (!string.IsNullOrEmpty(
        query.Categoria))
        prodotti = prodotti.Where(p =>
            p.Categoria.Equals(
                query.Categoria,
                StringComparison
                .OrdinalIgnoreCase))
            .ToList();

    // Sorting (whitelist!)
    IEnumerable<Prodotto> sorted =
        query.OrderBy?.ToLower() switch
    {
        "prezzo" => prodotti
            .OrderBy(p => p.Prezzo),
        "prezzo desc" => prodotti
            .OrderByDescending(p => p.Prezzo),
        "prezzo asc"=> prodotti
            .OrderBy(p => p.Prezzo),
        "nome" => prodotti
            .OrderBy(p => p.Nome),
        _ => prodotti
            .OrderBy(p => p.Id)
    };

    // Pagination
    var paged = PagedList<Prodotto>.Create(
        sorted, query.Page, query.PageSize);

    Response.Headers.Append(
        "X-Pagination",
        JsonSerializer.Serialize(new
        {
            paged.TotalCount,
            paged.PageSize,
            paged.CurrentPage,
            paged.TotalPages,
            paged.HasNext,
            paged.HasPrevious
        }));

    return Ok(paged
        .Select(p => p.ToDto())
        .ToList());
}

}

