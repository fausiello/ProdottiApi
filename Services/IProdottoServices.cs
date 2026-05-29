// Services/IProdottoService.cs
namespace ProdottiApi.Services;
using ProdottiApi.Models;

public interface IProdottoService
{
	List<Prodotto> GetAll();

	Prodotto? GetById(int id);
	Prodotto? GetByNome(string nome);
	Prodotto Add(Prodotto prodotto);
	bool Delete(int id);
	bool Update(Prodotto prodotto);
}
