using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Media;
using System.Windows;  // for Application.Current

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Represents a marketplace listing panel with all required fields and change notification.
    /// </summary>
    public class Listing : INotifyPropertyChanged, IDataErrorInfo
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private static readonly Random _rand = new Random();

        // Editable fields
        private string _itemTitle;
        public string ItemTitle { get => _itemTitle; set { _itemTitle = value; OnPropertyChanged(nameof(ItemTitle)); } }

        private ImageSource _image;
        public ImageSource Image { get => _image; set { _image = value; OnPropertyChanged(nameof(Image)); } }

        private string _category;
        public string Category
        {
            get => _category;
            set
            {
                if (_category != value)
                {
                    _category = value;
                    OnPropertyChanged(nameof(Category));

                    // Reset SubCategory when Category changes
                    SubCategory = null;

                    // Refresh the SubCategories list in the UI
                    OnPropertyChanged(nameof(SubCategories));
                }
            }
        }

        private string _subCategory;
        public string SubCategory { get => _subCategory; set { _subCategory = value; OnPropertyChanged(nameof(SubCategory)); } }

        public IEnumerable<string> SubCategories
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Category))
                    return Enumerable.Empty<string>();

                if (MarketplacePage.CategoryMap != null &&
                    MarketplacePage.CategoryMap.TryGetValue(Category, out var subs))
                {
                    return subs;
                }

                return Enumerable.Empty<string>();
            }
        }

        private decimal? _price;
        public decimal? Price { get => _price; set { _price = value; OnPropertyChanged(nameof(Price)); } }

        private string _description;
        public string Description { get => _description; set { _description = value; OnPropertyChanged(nameof(Description)); } }

        // Auto-generated fields
        private string _sellerName;
        public string SellerName { get => _sellerName; set { _sellerName = value; OnPropertyChanged(nameof(SellerName)); } }

        private string _sourceCountry;
        public string SourceCountry { get => _sourceCountry; set { _sourceCountry = value; OnPropertyChanged(nameof(SourceCountry)); } }

        private string _destinationCountry;
        public string DestinationCountry { get => _destinationCountry; set { _destinationCountry = value; OnPropertyChanged(nameof(DestinationCountry)); } }

        private int _position;
        public int Position { get => _position; set { _position = value; OnPropertyChanged(nameof(Position)); } }

        private bool _isValid;
        public bool IsValid { get => _isValid; set { _isValid = value; OnPropertyChanged(nameof(IsValid)); } }

        public Listing()
        {
            SellerName = GenerateSellerName();
            var generatedCountry = GenerateCountry();
            DestinationCountry = generatedCountry;
            SourceCountry = generatedCountry;
            Position = -1;
        }

        private string GenerateSellerName()
        {
            string[] prefixes = { "Dark", "Shadow", "Cyber", "Binary", "Quantum", "Ghost", "Mecha"};
            string[] suffixes = { "Master", "Runner", "Hunter", "Whisperer", "Knight", "Phoenix"};

            string prefix = prefixes[_rand.Next(prefixes.Length)];
            string suffix = suffixes[_rand.Next(suffixes.Length)];

            // Start of Easeter Egg (this just makes it always generate MechaDeakin if it picks Mecha)
            if (prefix == "Mecha")
            {
                suffix = "Deakin";
            }
            //End of Easter Egg

            return $"{prefix}{suffix}";
        }

        private string GenerateCountry()
        {
            string[] countries = {
                "United States", "United Kingdom", "Germany", "France",
                "Australia", "Canada", "Netherlands", "Japan",
                "Brazil", "India", "South Africa"
            };
            return countries[_rand.Next(countries.Length)];
        }

        // -------- IDataErrorInfo ----------
        public string Error => null;
        public string this[string columnName]
        {
            get
            {
                bool Required(string s) => !string.IsNullOrWhiteSpace(s);
                bool CountryLike(string s) => !string.IsNullOrWhiteSpace(s) &&
                    Regex.IsMatch(s, @"^[\p{L}\p{M}\s\.'-]{2,}$");

                switch (columnName)
                {
                    case nameof(ItemTitle):
                        return Required(ItemTitle) ? null : "Title is required";
                    case nameof(Category):
                        return Required(Category) ? null : "Category is required";
                    case nameof(SubCategory):
                        return Required(SubCategory) ? null : "Sub-category is required";
                    case nameof(Price):
                        return Price > 0m ? null : "Price must be greater than zero";
                    case nameof(Description):
                        return Required(Description) ? null : "Description is required";
                    case nameof(SellerName):
                        return Required(SellerName) ? null : "Seller name is required";
                    case nameof(SourceCountry):
                        return CountryLike(SourceCountry) ? null : "Enter a valid country";
                    case nameof(DestinationCountry):
                        return CountryLike(DestinationCountry) ? null : "Enter a valid country";
                    default:
                        return null;
                }
            }
        }
    }
}