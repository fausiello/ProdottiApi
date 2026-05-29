using Microsoft.AspNetCore.Mvc;
using ProdottiApi.Dtos;
using ProdottiApi.Mapping;
using ProdottiApi.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace ProdottiApi.Controllers;

[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiController]
[Produces("application/json")]
public class ProdottiController: ControllerBase
{
    private readonly IProdottoService _svc;

    public ProdottiController(
        IProdottoService svc) => _svc = svc;

    /// <summary>
    /// Restituisce tutti i prodotti,
    /// opzionalmente filtrati per categoria.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(
        List<ProdottoDto>), 200)]
    public ActionResult<List<ProdottoDto>>GetAll(
        [FromQuery] string? categoria)
    {
        var prodotti = _svc.GetAll();
        if (!string.IsNullOrEmpty(categoria))
            prodotti = prodotti
                .Where(p => p.Categoria
                    .Equals(categoria,
                    StringComparison
                    .OrdinalIgnoreCase))
                .ToList();

        return Ok(prodotti
            .Select(p => p.ToDto())
            .ToList());
    }

    /// <summary>
    /// Restituisce un prodotto per ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(
        ProdottoDto), 200)]
    [ProducesResponseType(404)]
    public ActionResult<ProdottoDto>
        GetById(int id)
    {
        var p = _svc.GetById(id);
        return p is null
            ? NotFound()
            : Ok(p.ToDto());
    }

    /// <summary>
    /// Cerca un prodotto per nome tramite query string.
    /// </summary>
    [HttpGet("search")]
    [ProducesResponseType(typeof(ProdottoDto), 200)]
    [ProducesResponseType(404)]
    public ActionResult<ProdottoDto> GetByNome([FromQuery] string q)
    {
        var p = _svc.GetByNome(q);
        return p is null
        ? NotFound()
        : Ok(p.ToDto());
    }

    /// <summary>
    /// Crea un nuovo prodotto.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(
        ProdottoDto), 201)]
    [ProducesResponseType(typeof(
        ValidationProblemDetails), 400)]
    public ActionResult<ProdottoDto> Create(
        CreateProdottoDto dto)
    {
        // validazione automatica da
        // [ApiController]!
        var entity = dto.ToEntity();
        var created = _svc.Add(entity);
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created.ToDto());
    }

    /// <summary>
    /// Elimina un prodotto per ID.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
        => _svc.Delete(id)
            ? NoContent()
            : NotFound();



    //Aggiorna parzialmente un prodotto esistente.
    [HttpPut("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(404)]
    [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
    public IActionResult Update(int id, UpdateProdottoDto dto)
    {
        var existing = _svc.GetById(id);
        if (existing is null)
            return NotFound();

        var updated = new ProdottiApi.Models.Prodotto(
            existing.Id,
            dto.Nome ?? existing.Nome,
            dto.Prezzo ?? existing.Prezzo,
            dto.Categoria ?? existing.Categoria);

        // Assicurati che l'interfaccia IProdottoService abbia il metodo Update
        _svc.Update(updated);

        return NoContent();
    }

    [HttpGet("profilo")]
    public ActionResult GetProfilo()
    {
        var userId = User.FindFirst(
            ClaimTypes.NameIdentifier)?.Value;
        var role = User.FindFirst(
            ClaimTypes.Role)?.Value;
        var dept = User.FindFirst(
            "department")?.Value;
        return Ok(new { userId, role, dept });
    }
    
}
