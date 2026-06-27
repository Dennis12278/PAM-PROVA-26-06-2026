using CommunityToolkit.Mvvm.ComponentModel;
using Prova.Models;
using Prova.Services;
using System.Windows.Input;

namespace Prova.ViewModels
{
    public partial class CepViewModel : ObservableObject
    {
        BrasilApiService brasilApiService = new BrasilApiService();

        [ObservableProperty]
        string cep;

        [ObservableProperty]
        string rua;

        [ObservableProperty]
        string bairro;

        [ObservableProperty]
        string cidade;

        [ObservableProperty]
        string estado;

        public ICommand Buscar => new Command(
            () => getAPI());

        public async void getAPI()
        {
            BrasilApiService brasilApiService = new BrasilApiService();

            Endereco endereco = await brasilApiService.BuscarCep(cep);


        }
    }
}