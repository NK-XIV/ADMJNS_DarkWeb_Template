using System;
using System.Globalization;
using System.Windows.Data;

namespace DarkWebWebpageGenerator
{
    public class IsFirstRowConverter : IMultiValueConverter
    {
        // Singleton instance for XAML usage
        public static readonly IsFirstRowConverter Instance = new IsFirstRowConverter();

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            // values[0]: TableData (IList)
            // values[1]: Current Row (IList)
            if (values.Length < 2 || values[0] == null || values[1] == null)
                return false;

            var tableData = values[0] as System.Collections.IList;
            var currentRow = values[1] as System.Collections.IList;

            if (tableData == null || currentRow == null)
                return false;

            // Check if currentRow is the first row in tableData
            return tableData.Count > 0 && ReferenceEquals(tableData[0], currentRow);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}