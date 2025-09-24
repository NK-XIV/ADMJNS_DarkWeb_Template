using Ionic.Zip;
using Microsoft.VisualBasic;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Static data manager to persist forum data across page navigations
    /// </summary>
    public static class ForumDataManager
    {
        private static ObservableCollection<ForumPost> _posts;
        private static ObservableCollection<ForumComment> _comments;

        public static ObservableCollection<ForumPost> Posts
        {
            get
            {
                if (_posts == null)
                {
                    _posts = new ObservableCollection<ForumPost>();
                    // Create default post on first access
                    var defaultPost = new ForumPost { Position = 0 };
                    _posts.Add(defaultPost);
                }
                return _posts;
            }
        }

        public static ObservableCollection<ForumComment> Comments
        {
            get
            {
                if (_comments == null)
                {
                    _comments = new ObservableCollection<ForumComment>();
                }
                return _comments;
            }
        }

        public static void UpdatePostPositions()
        {
            for (int i = 0; i < _posts?.Count; i++)
                _posts[i].Position = i;
        }

        public static void UpdateCommentPositions()
        {
            for (int i = 0; i < _comments?.Count; i++)
                _comments[i].Position = i;
        }
    }

    /// <summary>
    /// Interaction logic for ForumPage.xaml
    /// </summary>
    public partial class ForumPage : Page
    {
        public ForumPage()
        {
            InitializeComponent();
            
            // Use the static data manager collections
            PostsPanel.ItemsSource = ForumDataManager.Posts;
            CommentsPanel.ItemsSource = ForumDataManager.Comments;
        }

        private bool ValidateAll()
        {
            bool ok = true;
            
            // Validate posts
            foreach (var post in ForumDataManager.Posts)
            {
                string[] postProps = { "Subject", "Username", "Content", "TimestampTime" };
                foreach (var p in postProps)
                {
                    var err = (post as IDataErrorInfo)[p];
                    if (!string.IsNullOrEmpty(err))
                        ok = false;
                }
                post.IsValid = ok;
            }

            // Validate comments
            foreach (var comment in ForumDataManager.Comments)
            {
                string[] commentProps = { "Username", "Content", "TimestampTime" };
                foreach (var p in commentProps)
                {
                    var err = (comment as IDataErrorInfo)[p];
                    if (!string.IsNullOrEmpty(err))
                        ok = false; 
                }
                comment.IsValid = ok;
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

        // Changed from "Create Post" to "Create Comment"
        private void CreateCommentButton_Click(object sender, RoutedEventArgs e)
        {
            var newComment = new ForumComment { Position = ForumDataManager.Comments.Count };
            ForumDataManager.Comments.Add(newComment);
        }

        private void MoveUpButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var post = (ForumPost)button.DataContext;
            var index = ForumDataManager.Posts.IndexOf(post);
            if (index > 0)
            {
                ForumDataManager.Posts.Move(index, index - 1);
                ForumDataManager.UpdatePostPositions();
            }
        }

        private void MoveDownButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var post = (ForumPost)button.DataContext;
            var index = ForumDataManager.Posts.IndexOf(post);
            if (index < ForumDataManager.Posts.Count - 1)
            {
                ForumDataManager.Posts.Move(index, index + 1);
                ForumDataManager.UpdatePostPositions();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var post = (ForumPost)button.DataContext;
            ForumDataManager.Posts.Remove(post);
            ForumDataManager.UpdatePostPositions();
        }

        private void CommentMoveUpButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var comment = (ForumComment)button.DataContext;
            var index = ForumDataManager.Comments.IndexOf(comment);
            if (index > 0)
            {
                ForumDataManager.Comments.Move(index, index - 1);
                ForumDataManager.UpdateCommentPositions();
            }
        }

        private void CommentMoveDownButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var comment = (ForumComment)button.DataContext;
            var index = ForumDataManager.Comments.IndexOf(comment);
            if (index < ForumDataManager.Comments.Count - 1)
            {
                ForumDataManager.Comments.Move(index, index + 1);
                ForumDataManager.UpdateCommentPositions();
            }
        }

        private void CommentDeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var comment = (ForumComment)button.DataContext;
            ForumDataManager.Comments.Remove(comment);
            ForumDataManager.UpdateCommentPositions();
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
            set 
            { 
                _timestamp = value;
                OnPropertyChanged(nameof(Timestamp));
                // Update the time string when date changes
                if (_timestampTime == null)
                    TimestampTime = value.ToString("HH:mm");
            }
        }

        private string _timestampTime;
        public string TimestampTime
        {
            get => _timestampTime;
            set 
            { 
                _timestampTime = value;
                OnPropertyChanged(nameof(TimestampTime));
                UpdateFullTimestamp();
            }
        }

        private void UpdateFullTimestamp()
        {
            if (!string.IsNullOrEmpty(_timestampTime) && Regex.IsMatch(_timestampTime, @"^\d{2}:\d{2}$"))
            {
                if (TimeSpan.TryParse(_timestampTime, out var time))
                {
                    var date = _timestamp.Date;
                    _timestamp = date.Add(time);
                    OnPropertyChanged(nameof(Timestamp));
                }
            }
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
            var randomTime = DateTime.Now.AddMinutes(-_rand.Next(0, 1440)); // Random time within last 24 hours
            Timestamp = randomTime;
            TimestampTime = randomTime.ToString("HH:mm");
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
                    case nameof(TimestampTime):
                        if (string.IsNullOrWhiteSpace(TimestampTime))
                            return "Time is required";
                        if (!Regex.IsMatch(TimestampTime, @"^\d{2}:\d{2}$"))
                            return "Time must be in HH:MM format";
                        if (!TimeSpan.TryParse(TimestampTime, out var time))
                            return "Invalid time format";
                        if (time.Hours > 23 || time.Minutes > 59)
                            return "Invalid time (use 24-hour format)";
                        break;
                }
                return null;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    /// <summary>
    /// Represents a forum comment with username, timestamp, and content.
    /// </summary>
    public class ForumComment : INotifyPropertyChanged, IDataErrorInfo
    {
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private static readonly Random _rand = new Random();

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
            set 
            { 
                _timestamp = value;
                OnPropertyChanged(nameof(Timestamp));
                // Update the time string when date changes
                if (_timestampTime == null)
                    TimestampTime = value.ToString("HH:mm");
            }
        }

        private string _timestampTime;
        public string TimestampTime
        {
            get => _timestampTime;
            set 
            { 
                _timestampTime = value;
                OnPropertyChanged(nameof(TimestampTime));
                UpdateFullTimestamp();
            }
        }

        private void UpdateFullTimestamp()
        {
            if (!string.IsNullOrEmpty(_timestampTime) && Regex.IsMatch(_timestampTime, @"^\d{2}:\d{2}$"))
            {
                if (TimeSpan.TryParse(_timestampTime, out var time))
                {
                    var date = _timestamp.Date;
                    _timestamp = date.Add(time);
                    OnPropertyChanged(nameof(Timestamp));
                }
            }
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

        public ForumComment()
        {
            Username = GenerateUsername();
            var randomTime = DateTime.Now.AddMinutes(-_rand.Next(0, 1440)); // Random time within last 24 hours
            Timestamp = randomTime;
            TimestampTime = randomTime.ToString("HH:mm");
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
                    case nameof(Username):
                        if (string.IsNullOrWhiteSpace(Username))
                            return "Username is required";
                        if (Username.Length > 50)
                            return "Username must be 50 characters or less";
                        break;
                    case nameof(Content):
                        if (string.IsNullOrWhiteSpace(Content))
                            return "Content is required";
                        if (Content.Length > 2000)
                            return "Content must be 2000 characters or less";
                        break;
                    case nameof(TimestampTime):
                        if (string.IsNullOrWhiteSpace(TimestampTime))
                            return "Time is required";
                        if (!Regex.IsMatch(TimestampTime, @"^\d{2}:\d{2}$"))
                            return "Time must be in HH:MM format";
                        if (!TimeSpan.TryParse(TimestampTime, out var time))
                            return "Invalid time format";
                        if (time.Hours > 23 || time.Minutes > 59)
                            return "Invalid time (use 24-hour format)";
                        break;
                }
                return null;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}