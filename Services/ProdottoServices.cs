// Services/ProdottoService.cs
namespace ProdottiApi.Services;
using ProdottiApi.Models;
using System.Diagnostics;


public class ProdottoService : IProdottoService
{
    private readonly List<Prodotto> _prodotti =
    [
        new(1, "Monitor 4K", 599.99m, "Elettronica"),
        new(2, "Tastiera Meccanica", 149.99m, "Periferiche"),
        new(3, "Mouse Wireless", 79.99m, "Periferiche"),
    ];
    private int _nextId = 4;

    private readonly ILogger<ProdottoService>
        _logger;

    public ProdottoService(
        ILogger<ProdottoService> logger)
        => _logger = logger;

    public List<Prodotto> GetAll()
    {
        _logger.LogInformation(
            "Restituiti {Count} prodotti",
            _prodotti.Count);
        return _prodotti;
    }

    public Prodotto? GetById(int id)
        => _prodotti.FirstOrDefault(
            p => p.Id == id);

    public Prodotto? GetByNome(string nome)
        => _prodotti.FirstOrDefault(
            p => p.Nome == nome);

    public Prodotto Add(Prodotto prodotto)
    {
        var nuovo = prodotto with
        { Id = _nextId++ };
        _prodotti.Add(nuovo);
        _logger.LogInformation(
            "Aggiunto prodotto {Id}: {Nome}",
            nuovo.Id, nuovo.Nome);
        return nuovo;
    }

    public bool Delete(int id)
    {
        var removed = _prodotti
            .RemoveAll(p => p.Id == id);
        return removed > 0;
    }

    public bool Update(Prodotto prodotto)
    {
        var index = _prodotti.FindIndex(p => p.Id == prodotto.Id);
        if (index == -1) return false;

        _prodotti[index] = prodotto;
        _logger.LogInformation(
            "Aggiornato prodotto {Id}: {Nome}",
            prodotto.Id, prodotto.Nome);
        return true;
    }
}
