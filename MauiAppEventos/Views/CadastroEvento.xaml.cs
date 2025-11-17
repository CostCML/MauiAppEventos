using Microsoft.Maui.Controls;
using MauiAppEventos.Models;
using System;

namespace MauiAppEventos.Views
{
    public partial class CadastroEventoPage : ContentPage
    {
        public CadastroEventoPage()
        {
            InitializeComponent();
            BindingContext = new Evento();

            dtpckDataInicio.MinimumDate = DateTime.Today;
  
            dtpckDataInicio.MaximumDate = DateTime.Today.AddMonths(1).Date;

            UpdateDataTerminoLimits();
        }

        private void UpdateDataTerminoLimits()
        {
            DateTime dataInicio = dtpckDataInicio.Date;

            dtpckDataTermino.MinimumDate = dataInicio.AddDays(1);

            dtpckDataTermino.MaximumDate = dataInicio.AddMonths(6);

            if (dtpckDataTermino.Date < dtpckDataTermino.MinimumDate)
            {
                dtpckDataTermino.Date = dtpckDataTermino.MinimumDate;
            }
            if (dtpckDataTermino.Date > dtpckDataTermino.MaximumDate)
            {
                dtpckDataTermino.Date = dtpckDataTermino.MaximumDate;
            }

            if (BindingContext is Evento evento)
            {
                evento.DataTermino = dtpckDataTermino.Date;
            }
        }

        private void OnDataInicioSelected(object sender, DateChangedEventArgs e)
        {
            UpdateDataTerminoLimits();
        }

        private async void OnCadastrarClicked(object sender, EventArgs e)
        {
            var evento = BindingContext as Evento;

            if (evento == null || string.IsNullOrWhiteSpace(evento.Nome) || string.IsNullOrWhiteSpace(evento.Local) || evento.NumeroParticipantes <= 0 || evento.CustoPorParticipante < 0)
            {
                await DisplayAlert("Erro de Cadastro", "Por favor, preencha todos os campos obrigatórios corretamente.", "OK");
                return;
            }

            await Navigation.PushAsync(new ResumoEventoPage(evento));
        }
    }
}