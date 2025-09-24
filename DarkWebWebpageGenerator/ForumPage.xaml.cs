using Ionic.Zip;
using Microsoft.VisualBasic;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Interaction logic for ForumPage.xaml
    /// </summary>
    public partial class ForumPage : Page
    {
        private ObservableCollection<ForumPost> _posts;

        public ForumPage()
        {
            InitializeComponent();
            _posts = new ObservableCollection<ForumPost>();
            PostsPanel.ItemsSource = _posts;
            
            // Automatically create a default post when the page loads
            CreateDefaultPost();
        }

        private void CreateDefaultPost()
        {
            var defaultPost = new ForumPost { Position = _posts.Count };
            _posts.Add(defaultPost);
        }

        private bool ValidateAll()
        {
            bool ok = true;
            foreach (var post in _posts)
            {
                string[] props = { "Subject", "Username", "Content" };
                foreach (var p in props)
                {
                    var err = (post as IDataErrorInfo)[p];
                    if (!string.IsNullOrEmpty(err))
                        ok = false;
                }
                post.IsValid = ok;
            }
            return ok;
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateAll())
            {
                System.Windows.MessageBox.Show(
                    "Please fix the highlighted errors before exporting.",
                    "Validation",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            exportPage();
        }

        /// <summary>
        /// Exports the forum page content as HTML, CSS, and JavaScript files inside a password-protected ZIP archive.
        /// The HTML file contains forum ASCII art, links to a CSS file that makes all text bold,
        /// and includes a JavaScript file that shows an alert when the page loads.
        /// </summary>
        public void exportPage()
        {
            // Define ASCII art for the forum page - represents a computer/server rack
            string asciiArt = @"
   ---------------------------.
 `/""""/""""/|""|'|""||""|   ' \.
 /    /    / |__| |__||__|      |
/----------=====================|
| \  /V\  /    _.               |
|()\ \W/ /()   _            _   |
|   \   /     / \          / \  |-( )
=C========C==_| ) |--------| ) _/==] _-{_}_)
 \_\_/__..  \_\_/_ \_\_/ \_\_/__.__.
";

            // Create HTML document with embedded ASCII art, CSS link, and JS include
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Forum ASCII Art</title>
    <link rel='stylesheet' type='text/css' href='style.css'>
    <script src='script.js'></script>
</head>
<body style='background:#111;color:#ddd;font-family:monospace;padding:20px;'>
<pre>" + asciiArt + @"</pre>
</body>
</html>";

            // CSS content to make all text bold
            string cssContent = @"body, pre {
    font-weight: bold;
}";

            // JavaScript content: show an alert when the page loads
            string jsContent = @"window.onload = function() {
    alert('Welcome to the Forum ASCII Art page!');
};";

            // Configure and show save dialog for the ZIP file
            var dialog = new SaveFileDialog
            {
                Title = "Export Forum Page",
                Filter = "Zip Archive (*.zip)|*.zip",
                FileName = "ForumExport.zip"
            };

            // Exit if user cancels the save dialog
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            // Create temporary directory for files before zipping
            string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);

            // Define paths for temporary HTML, CSS, and JS files
            string htmlPath = Path.Combine(tempDir, "forum.html");
            string cssPath = Path.Combine(tempDir, "style.css");
            string jsPath = Path.Combine(tempDir, "script.js");

            // Write HTML, CSS, and JS files
            File.WriteAllText(htmlPath, htmlContent, Encoding.UTF8);
            File.WriteAllText(cssPath, cssContent, Encoding.UTF8);
            File.WriteAllText(jsPath, jsContent, Encoding.UTF8);

            // Prompt user for ZIP password
            string password = Interaction.InputBox(
                "Enter a password for the ZIP file:", "ZIP Password", "");

            // Create password-protected ZIP file with AES-256 encryption
            using (var zip = new ZipFile())
            {
                zip.Password = password;
                zip.Encryption = EncryptionAlgorithm.WinZipAes256;
                zip.AddFile(htmlPath, ""); // Add files to ZIP root directory
                zip.AddFile(cssPath, "");
                zip.AddFile(jsPath, "");
                zip.Save(dialog.FileName);
            }

            // Clean up temporary files and directory
            File.Delete(htmlPath);
            File.Delete(cssPath);
            File.Delete(jsPath);
            Directory.Delete(tempDir);

            // Show success message
            System.Windows.MessageBox.Show("Exported successfully!", "Export", 
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        private void AddPanelButton_Click(object sender, RoutedEventArgs e)
        {
            // This button is now reserved for future use
            // The automatic post creation is handled by CreateDefaultPost() in the constructor
            var newPost = new ForumPost { Position = _posts.Count };
            _posts.Add(newPost);
        }

        private void MoveUpButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var post = (ForumPost)button.DataContext;
            var index = _posts.IndexOf(post);
            if (index > 0)
            {
                _posts.Move(index, index - 1);
                UpdatePositions();
            }
        }

        private void MoveDownButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var post = (ForumPost)button.DataContext;
            var index = _posts.IndexOf(post);
            if (index < _posts.Count - 1)
            {
                _posts.Move(index, index + 1);
                UpdatePositions();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var post = (ForumPost)button.DataContext;
            _posts.Remove(post);
            UpdatePositions();
        }

        private void UpdatePositions()
        {
            for (int i = 0; i < _posts.Count; i++)
                _posts[i].Position = i;
        }
    }

    /// <summary>
    /// Represents a forum post panel with all required fields and change notification.
    /// </summary>
    public class ForumPost : INotifyPropertyChanged, IDataErrorInfo
    {
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private static readonly Random _rand = new Random();

        // Required fields
        private string _subject;
        public string Subject
        {
            get => _subject;
            set { _subject = value; OnPropertyChanged(nameof(Subject)); }
        }

        private string _username;
        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(nameof(Username)); }
        }

        private DateTime _timestamp;
        public DateTime Timestamp
        {
            get => _timestamp;
            set { _timestamp = value; OnPropertyChanged(nameof(Timestamp)); }
        }

        private string _content;
        public string Content
        {
            get => _content;
            set { _content = value; OnPropertyChanged(nameof(Content)); }
        }

        private int _position;
        public int Position
        {
            get => _position;
            set { _position = value; OnPropertyChanged(nameof(Position)); }
        }

        private bool _isValid = true;
        public bool IsValid
        {
            get => _isValid;
            set { _isValid = value; OnPropertyChanged(nameof(IsValid)); }
        }

        public ForumPost()
        {
            Subject = "";
            Username = GenerateUsername();
            Timestamp = DateTime.Now.AddMinutes(-_rand.Next(0, 1440)); // Random time within last 24 hours
            Content = "";
        }

        private string GenerateUsername()
        {
            string[] prefixes = { "Anon", "User", "Guest", "Shadow", "Dark", "Cyber", "Net", "Hack", "Code", "Bit" };
            string[] suffixes = { "Walker", "Runner", "Hunter", "Master", "Killer", "Ghost", "Phantom", "Viper", "Wolf", "Fox" };
            return prefixes[_rand.Next(prefixes.Length)] + suffixes[_rand.Next(suffixes.Length)] + _rand.Next(100, 9999);
        }

        // -------- IDataErrorInfo ----------
        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(Subject):
                        if (string.IsNullOrWhiteSpace(Subject))
                            return "Subject is required";
                        if (Subject.Length > 200)
                            return "Subject must be 200 characters or less";
                        break;
                    case nameof(Username):
                        if (string.IsNullOrWhiteSpace(Username))
                            return "Username is required";
                        if (Username.Length > 50)
                            return "Username must be 50 characters or less";
                        break;
                    case nameof(Content):
                        if (string.IsNullOrWhiteSpace(Content))
                            return "Content is required";
                        if (Content.Length > 5000)
                            return "Content must be 5000 characters or less";
                        break;
                }
                return null;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}