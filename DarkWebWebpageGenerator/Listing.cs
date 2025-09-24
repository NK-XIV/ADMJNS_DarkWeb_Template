using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Windows.Media;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Represents a marketplace listing panel with all required fields and change notification.
    /// </summary>
    public class Listing : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // Editable fields
        private string _itemTitle;
        public string ItemTitle
        {
            get => _itemTitle;
            set { _itemTitle = value; OnPropertyChanged(nameof(ItemTitle)); }
        }

        private ImageSource _image;
        public ImageSource Image
        {
            get => _image;
            set { _image = value; OnPropertyChanged(nameof(Image)); }
        }

        private string _category;
        public string Category
        {
            get => _category;
            set { _category = value; OnPropertyChanged(nameof(Category)); }
        }

        private string _subCategory;
        public string SubCategory
        {
            get => _subCategory;
            set { _subCategory = value; OnPropertyChanged(nameof(SubCategory)); }
        }

        private decimal _price;
        public decimal Price
        {
            get => _price;
            set { _price = value; OnPropertyChanged(nameof(Price)); }
        }

        private string _description;
        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(nameof(Description)); }
        }

        // Auto-generated fields
        private string _sellerName;
        public string SellerName
        {
            get => _sellerName;
            set { _sellerName = value; OnPropertyChanged(nameof(SellerName)); }
        }

        private string _sourceCountry;
        public string SourceCountry
        {
            get => _sourceCountry;
            set { _sourceCountry = value; OnPropertyChanged(nameof(SourceCountry)); }
        }

        private string _destinationCountry;
        public string DestinationCountry
        {
            get => _destinationCountry;
            set { _destinationCountry = value; OnPropertyChanged(nameof(DestinationCountry)); }
        }

        private int _position;
        public int Position
        {
            get => _position;
            set { _position = value; OnPropertyChanged(nameof(Position)); }
        }

        // Additional fields for validation and UI
        private bool _isValid;
        public bool IsValid
        {
            get => _isValid;
            set { _isValid = value; OnPropertyChanged(nameof(IsValid)); }
        }

        // Constructor with random seller name generation
        public Listing()
        {
            SellerName = GenerateSellerName();
            string GeneratedCountry = GenerateCountry();
            DestinationCountry = GeneratedCountry;
            SourceCountry = GeneratedCountry;
            Position = -1;
        }

        // Shared random for all generator methods
        private static readonly Random _rand = new Random();

        private string GenerateSellerName()
        {
            string[] prefixes = { "Dark", "Shadow", "Cyber", "Binary", "Quantum", "Ghost" };
            string[] suffixes = { "Master", "Runner", "Hunter", "Whisperer", "Knight", "Phoenix" };
            return $"{prefixes[_rand.Next(prefixes.Length)]}{suffixes[_rand.Next(suffixes.Length)]}";
        }

        private string GenerateCountry()
        {
            string[] countries =
            {
                "United States", "United Kingdom", "Germany", "France",
                "Australia", "Canada", "Netherlands", "Japan",
                "Brazil", "India", "South Africa"
            };
            return countries[_rand.Next(countries.Length)];
        }

    }
}