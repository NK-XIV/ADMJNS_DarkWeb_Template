using System.ComponentModel;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Wrapper class for table cell values to enable proper data binding
    /// </summary>
    public class TableCellValue : INotifyPropertyChanged
    {
        private string _value;

        public string Value
        {
            get => _value ?? "";
            set
            {
                if (_value != value)
                {
                    _value = value;
                    OnPropertyChanged(nameof(Value));
                }
            }
        }

        public TableCellValue(string value = "")
        {
            _value = value;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // Implicit conversion operators for easy use
        public static implicit operator string(TableCellValue cell)
        {
            return cell?.Value ?? "";
        }

        public static implicit operator TableCellValue(string value)
        {
            return new TableCellValue(value);
        }

        public override string ToString()
        {
            return Value;
        }
    }
}