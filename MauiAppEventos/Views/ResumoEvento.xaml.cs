using Microsoft.Maui.Controls;
using MauiAppEventos.Models;
using System; // Importação necessária para async e EventArgs

namespace MauiAppEventos.Views
{
    public partial class ResumoEventoPage : ContentPage
    {
        public ResumoEventoPage(Evento evento)
        {
            InitializeComponent();
            BindingContext = evento;
        }

        /// <summary>
        /// Método de evento para o botão Voltar.
        /// Retorna à página anterior na pilha de navegação.
        /// </summary>
        private async void OnVoltarClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}