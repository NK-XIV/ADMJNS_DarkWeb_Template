using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Text;

namespace DarkWebWebpageGenerator
{
    public class ContentItem : INotifyPropertyChanged
    {
        private string _content;
        private string _subHeading;
        private bool _isSubHeading;
        private bool _isTable;
        private bool _includeTableHeader;
        private ObservableCollection<ObservableCollection<TableCellValue>> _tableData; // Changed from string to TableCellValue
        private int _tableRows;
        private int _tableColumns;

        public string Content
        {
            get => _content;
            set
            {
                _content = value;
                OnPropertyChanged(nameof(Content));
            }
        }

        public string SubHeading
        {
            get => _subHeading;
            set
            {
                _subHeading = value;
                OnPropertyChanged(nameof(SubHeading));
            }
        }

        public bool IsSubHeading
        {
            get => _isSubHeading;
            set
            {
                _isSubHeading = value;
                OnPropertyChanged(nameof(IsSubHeading));
            }
        }

        public bool IsTable
        {
            get => _isTable;
            set
            {
                _isTable = value;
                OnPropertyChanged(nameof(IsTable));
            }
        }

        public bool IncludeTableHeader
        {
            get => _includeTableHeader;
            set
            {
                _includeTableHeader = value;
                OnPropertyChanged(nameof(IncludeTableHeader));
            }
        }

        public ObservableCollection<ObservableCollection<TableCellValue>> TableData // Updated type
        {
            get => _tableData;
            set
            {
                _tableData = value;
                OnPropertyChanged(nameof(TableData));
            }
        }

        public int TableRows
        {
            get => _tableRows;
            set
            {
                _tableRows = value;
                OnPropertyChanged(nameof(TableRows));
            }
        }

        public int TableColumns
        {
            get => _tableColumns;
            set
            {
                _tableColumns = value;
                OnPropertyChanged(nameof(TableColumns));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        // Change this from protected to public so we can call it from the event handler
        public virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class AdvisorySection : INotifyPropertyChanged
    {
        private string _title;
        private ObservableCollection<ContentItem> _contentItems;

        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged(nameof(Title));
            }
        }

        public ObservableCollection<ContentItem> ContentItems
        {
            get => _contentItems;
            set
            {
                _contentItems = value;
                OnPropertyChanged(nameof(ContentItems));
            }
        }

        // Computed property for backward compatibility with export functionality
        public string Content
        {
            get
            {
                if (ContentItems == null || ContentItems.Count == 0)
                    return "";

                var sb = new StringBuilder();
                foreach (var item in ContentItems)
                {
                    if (item.IsSubHeading && !string.IsNullOrWhiteSpace(item.SubHeading))
                    {
                        sb.AppendLine($"<h3>{System.Net.WebUtility.HtmlEncode(item.SubHeading)}</h3>");
                    }
                    else if (item.IsTable && item.TableData != null && item.TableData.Count > 0)
                    {
                        // Generate HTML table
                        sb.AppendLine("<table>");
                        for (int i = 0; i < item.TableData.Count; i++)
                        {
                            sb.AppendLine("<tr>");
                            var row = item.TableData[i];
                            for (int j = 0; j < row.Count; j++)
                            {
                                // Use th for first row only if IncludeTableHeader is true, td for others
                                string tag = (item.IncludeTableHeader && i == 0) ? "th" : "td";
                                string cellContent = System.Net.WebUtility.HtmlEncode(row[j]?.ToString() ?? ""); // Updated for TableCellValue
                                sb.AppendLine($"<{tag}>{cellContent}</{tag}>");
                            }
                            sb.AppendLine("</tr>");
                        }
                        sb.AppendLine("</table>");
                    }
                    else if (!string.IsNullOrWhiteSpace(item.Content))
                    {
                        sb.AppendLine(item.Content);
                    }
                }
                return sb.ToString().Trim();
            }
        }

        public AdvisorySection()
        {
            ContentItems = new ObservableCollection<ContentItem>();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}