using System.Globalization;
using System.Windows.Data;

namespace BookProjectShira
{
    public class ReturnStatusConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values[0] is DateTime returnDate)
                return $"Returned: {returnDate:MMM dd, yyyy}";
            else
                return "Not yet returned";
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
