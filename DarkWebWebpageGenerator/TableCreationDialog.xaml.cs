using System.Windows;

namespace DarkWebWebpageGenerator
{
    public partial class TableCreationDialog : Window
    {
        public int Rows { get; private set; }
        public int Columns { get; private set; }
        public bool IncludeHeader { get; private set; }

        public TableCreationDialog()
        {
            InitializeComponent();
            
            // Set owner to center the dialog over the main window
            if (Application.Current.MainWindow != null)
            {
                Owner = Application.Current.MainWindow;
            }
            
            // Set default values
            Rows = 3;
            Columns = 3;
            IncludeHeader = true;
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate and parse input
            if (int.TryParse(RowsTextBox.Text, out int rows) && 
                int.TryParse(ColumnsTextBox.Text, out int columns) &&
                rows >= 1 && rows <= 20 && 
                columns >= 1 && columns <= 10)
            {
                Rows = rows;
                Columns = columns;
                IncludeHeader = IncludeHeaderCheckBox.IsChecked == true;
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Please enter valid numbers.\nRows: 1-20\nColumns: 1-10", 
                              "Invalid Input", 
                              MessageBoxButton.OK, 
                              MessageBoxImage.Warning);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}