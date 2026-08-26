using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using AtualizadorBasico.Models;

namespace AtualizadorBasico.Converters;

public class StatusColorConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length > 0 && values[0] is ResultStatus status)
        {
            return status switch
            {
                ResultStatus.Criado => new SolidColorBrush(Color.FromRgb(76, 175, 80)),
                ResultStatus.Erro => new SolidColorBrush(Color.FromRgb(244, 67, 54)),
                ResultStatus.AvisoTabelaAusente => new SolidColorBrush(Color.FromRgb(255, 152, 0)),
                _ => new SolidColorBrush(Color.FromRgb(158, 158, 158))
            };
        }
        return new SolidColorBrush(Color.FromRgb(158, 158, 158));
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}
