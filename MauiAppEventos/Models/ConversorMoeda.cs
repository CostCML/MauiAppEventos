using System;
using System.Globalization;
using Microsoft.Maui.Controls;

namespace MauiAppEventos.Converters
{
    /// <summary>
    /// Converte um valor decimal em uma string de moeda e vice-versa.
    /// </summary>
   // ...
    public class CurrencyConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is decimal dValue)
            {
                // CORREÇÃO: Usamos o formato R$ C2 APENAS se o valor for zero, 
                // caso contrário, apenas retornamos a string do valor N2.
                // Isso impede o salto do cursor.
                if (dValue == 0m)
                {
                    return dValue.ToString("C2", new CultureInfo("pt-BR"));
                }

                // Para valores diferentes de zero, apenas retorne a string formatada como número (N2)
                // sem o símbolo R$, permitindo digitação fluida.
                return dValue.ToString("N2", new CultureInfo("pt-BR"));
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string sValue && targetType == typeof(decimal))
            {
                decimal result = 0m;

                // A lógica de limpeza e parse permanece, pois ela é necessária para a conversão de entrada.
                string cleanedValue = sValue.Replace("R$", "").Replace(" ", "").Trim();

                if (decimal.TryParse(cleanedValue,
                    NumberStyles.Currency,
                    new CultureInfo("pt-BR"),
                    out result))
                {
                    return result;
                }

                if (decimal.TryParse(cleanedValue,
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out result))
                {
                    return result;
                }
            }

            return 0m;
        }
    }
}