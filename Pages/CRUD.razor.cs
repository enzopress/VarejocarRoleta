using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using VarejocarRoleta.Model;

namespace VarejocarRoleta.Pages
{
    public partial class CRUD
    {
        private List<RoletaItem> minhaLista = new List<RoletaItem>();

      
        public async Task ManipularListaAsync(ILocalStorageService localStorage)
        {
            minhaLista = await localStorage.GetItemAsync<List<RoletaItem>>("roletaItens") ?? new List<RoletaItem>();

            // Adicionar
            minhaLista.Add(new RoletaItem { Id = 1, Nome = "Prêmio 1" });
            await localStorage.SetItemAsync("roletaItens", minhaLista);

       
            var item = minhaLista.FirstOrDefault(x => x.Id == 1);
            if (item != null)
            {
                item.Nome = "Novo Nome";
                await localStorage.SetItemAsync("roletaItens", minhaLista);
            }

            
            minhaLista.RemoveAll(x => x.Id == 1);
            await localStorage.SetItemAsync("roletaItens", minhaLista);
        }
    }





    public interface ILocalStorageService
    {
        Task<T> GetItemAsync<T>(string key);
        Task SetItemAsync<T>(string key, T value);
    }
}
