using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiAppEventos.Models
{
    public class Evento : INotifyPropertyChanged
    {
        // Campos privados
        private string _nome;
        private DateTime _dataInicio = DateTime.Today;
        private DateTime _dataTermino = DateTime.Today.AddDays(1);
        private int _numeroParticipantes;
        private string _local;
        private decimal _custoPorParticipante;

        // Propriedades com notificação de mudança
        public string Nome
        {
            get => _nome;
            set
            {
                if (_nome != value)
                {
                    _nome = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime DataInicio
        {
            get => _dataInicio;
            set
            {
                if (_dataInicio != value)
                {
                    _dataInicio = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DuracaoEmDias));
                }
            }
        }

        public DateTime DataTermino
        {
            get => _dataTermino;
            set
            {
                if (_dataTermino != value)
                {
                    _dataTermino = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DuracaoEmDias));
                }
            }
        }

        public int NumeroParticipantes
        {
            get => _numeroParticipantes;
            set
            {
                if (_numeroParticipantes != value)
                {
                    _numeroParticipantes = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CustoTotal));
                }
            }
        }

        public string Local
        {
            get => _local;
            set
            {
                if (_local != value)
                {
                    _local = value;
                    OnPropertyChanged();
                }
            }
        }

        public decimal CustoPorParticipante
        {
            get => _custoPorParticipante;
            set
            {
                if (_custoPorParticipante != value)
                {
                    _custoPorParticipante = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(CustoTotal));
                }
            }
        }

        // Propriedade Calculada: Duração do Evento (TimeSpan)
        public TimeSpan DuracaoEmDias
        {
            get
            {
                if (DataTermino >= DataInicio)
                {
                    return DataTermino.Subtract(DataInicio);
                }
                return TimeSpan.Zero;
            }
        }

        // Propriedade Calculada: Custo Total do Evento
        public decimal CustoTotal => CustoPorParticipante * NumeroParticipantes;

        // Implementação do INotifyPropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}