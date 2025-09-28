using Ionic.Zip;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Static data manager to persist forum data across page navigations
    /// </summary>
    public static class ForumDataManager
    {
        private static ObservableCollection<ForumPost> _posts;
        private static ObservableCollection<ForumComment> _comments;
        private static ObservableCollection<NavigationItem> _navigationItems;
        private static bool _isRefreshing = false; // Prevent circular refresh calls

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

                    // Subscribe to post timestamp changes
                    defaultPost.PropertyChanged += OnPostPropertyChanged;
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

        public static ObservableCollection<NavigationItem> NavigationItems
        {
            get
            {
                if (_navigationItems == null)
                {
                    _navigationItems = new ObservableCollection<NavigationItem>();
                    // No default navigation items - start empty
                }
                return _navigationItems;
            }
        }

        /// <summary>
        /// Validates chronological order of a post timestamp
        /// </summary>
        public static string ValidatePostTimestamp(ForumPost post)
        {
            if (_posts == null || _posts.Count <= 1) return null;

            var postIndex = _posts.IndexOf(post);
            if (postIndex < 0) return null;

            // Check against previous post
            if (postIndex > 0)
            {
                var previousPost = _posts[postIndex - 1];
                if (post.Timestamp <= previousPost.Timestamp)
                {
                    return "Post timestamp must be after the previous post";
                }
            }

            // Check against next post
            if (postIndex < _posts.Count - 1)
            {
                var nextPost = _posts[postIndex + 1];
                if (post.Timestamp >= nextPost.Timestamp)
                {
                    return "Post timestamp must be before the next post";
                }
            }

            // Check that all comments for this post come after it
            var commentsAfterPost = _comments?.Where(c => c.Timestamp <= post.Timestamp).ToList();
            if (commentsAfterPost != null && commentsAfterPost.Count > 0)
            {
                return $"Post timestamp ({post.Timestamp:yyyy-MM-dd HH:mm}) must be earlier than all comment timestamps. Found {commentsAfterPost.Count} comment(s) with earlier or equal timestamps.";
            }

            return null;
        }

        /// <summary>
        /// Validates chronological order of a comment timestamp
        /// </summary>
        public static string ValidateCommentTimestamp(ForumComment comment)
        {
            if (_comments == null || _posts == null || _posts.Count == 0) return null;

            var commentIndex = _comments.IndexOf(comment);
            if (commentIndex < 0) return null;

            // Comments must be after the original post
            var originalPost = _posts[0];
            if (comment.Timestamp <= originalPost.Timestamp)
            {
                return "Comment timestamp must be after the original post";
            }

            // Check against previous comment
            if (commentIndex > 0)
            {
                var previousComment = _comments[commentIndex - 1];
                if (comment.Timestamp <= previousComment.Timestamp)
                {
                    return "Comment timestamp must be after the previous comment";
                }
            }

            // Check against next comment
            if (commentIndex < _comments.Count - 1)
            {
                var nextComment = _comments[commentIndex + 1];
                if (comment.Timestamp >= nextComment.Timestamp)
                {
                    return "Comment timestamp must be before the next comment";
                }
            }

            return null;
        }

        /// <summary>
        /// Handles post property changes, especially timestamp changes
        /// </summary>
        private static void OnPostPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(ForumPost.Timestamp) && !_isRefreshing)
            {
                // Trigger validation updates for all posts and comments
                RefreshAllValidation();
            }
        }

        /// <summary>
        /// Recalculates all comment timestamps relative to the original post
        /// </summary>
        public static void RecalculateAllCommentTimestamps()
        {
            if (_posts == null || _posts.Count == 0 || _comments == null || _comments.Count == 0)
                return;

            var originalPost = _posts[0]; // Assume first post is the original
            var baseTime = originalPost.Timestamp;
            var random = new Random();

            // Start comments after the original post, with incremental timestamps
            var currentTime = baseTime.AddMinutes(random.Next(5, 16)); // First comment 5-15 minutes after post

            for (int i = 0; i < _comments.Count; i++)
            {
                _comments[i].SetTimestampSilently(currentTime);

                // Next comment is 5-15 minutes after current comment
                var minutesToAdd = random.Next(5, 16);
                currentTime = currentTime.AddMinutes(minutesToAdd);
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

        public static void UpdateNavigationPositions()
        {
            for (int i = 0; i < _navigationItems?.Count; i++)
                _navigationItems[i].Position = i;
        }

        /// <summary>
        /// Auto-fills timestamps for comments after a given position based on the original post timestamp
        /// </summary>
        public static void AutoFillCommentsFromPosition(int startPosition)
        {
            if (_comments == null || startPosition >= _comments.Count) return;

            // Always base on original post timestamp, not the comment at startPosition
            if (_posts == null || _posts.Count == 0) return;

            var originalPost = _posts[0];
            var baseTime = originalPost.Timestamp;
            var random = new Random();

            // Determine the starting time
            DateTime currentTime;
            if (startPosition > 0)
            {
                // Continue from the previous comment's time
                currentTime = _comments[startPosition - 1].Timestamp;
            }
            else
            {
                // Start after the original post
                currentTime = baseTime.AddMinutes(random.Next(5, 16));
            }

            // Fill timestamps for comments from startPosition onwards
            for (int i = startPosition; i < _comments.Count; i++)
            {
                // Only update comments that are actually out of order
                bool needsUpdate = false;

                if (i == startPosition)
                {
                    // Always update the first comment in the range
                    needsUpdate = true;
                }
                else
                {
                    // Check if this comment is out of order with the previous one
                    if (_comments[i].Timestamp <= _comments[i - 1].Timestamp)
                    {
                        needsUpdate = true;
                    }
                }

                if (needsUpdate)
                {
                    // Advance time for the current comment
                    var minutesToAdd = random.Next(5, 16);
                    currentTime = currentTime.AddMinutes(minutesToAdd);
                    _comments[i].SetTimestampSilently(currentTime);
                }
                else
                {
                    // Comment is already in correct order, use its time as the new baseline
                    currentTime = _comments[i].Timestamp;
                }
            }
        }

        /// <summary>
        /// Validates and adjusts chronological order when a comment timestamp is changed
        /// </summary>
        public static void ValidateChronologicalOrder(int changedPosition)
        {
            if (_comments == null || _comments.Count <= 1 || _posts == null || _posts.Count == 0) return;

            var originalPost = _posts[0];
            var postTime = originalPost.Timestamp;
            var changedComment = _comments[changedPosition];
            var changedTime = changedComment.Timestamp;

            // Ensure the changed comment doesn't come before the original post
            if (changedTime <= postTime)
            {
                changedTime = postTime.AddMinutes(5); // At least 5 minutes after post
                changedComment.SetTimestampSilently(changedTime);
            }

            // Check if we need to adjust previous comments (if changed comment is earlier than previous)
            for (int i = changedPosition - 1; i >= 0; i--)
            {
                var previousComment = _comments[i];
                if (previousComment.Timestamp >= changedTime)
                {
                    // Adjust previous comment to be 5-15 minutes before the changed comment
                    var random = new Random();
                    var minutesToSubtract = random.Next(5, 16);
                    var newTime = changedTime.AddMinutes(-minutesToSubtract);

                    // But make sure it's still after the original post
                    if (newTime <= postTime)
                    {
                        newTime = postTime.AddMinutes(random.Next(1, 5));
                    }

                    previousComment.SetTimestampSilently(newTime);
                    changedTime = newTime; // Update reference for next iteration
                }
                else
                {
                    break; // Previous comments are already in correct chronological order
                }
            }

            // Only auto-fill subsequent comments if they are actually out of order
            // Check if any subsequent comment needs adjustment
            bool needsAutofill = false;
            for (int i = changedPosition + 1; i < _comments.Count; i++)
            {
                if (_comments[i].Timestamp <= _comments[changedPosition].Timestamp)
                {
                    needsAutofill = true;
                    break;
                }
                // Also check if current comment is not chronologically after the previous one
                if (i > 0 && _comments[i].Timestamp <= _comments[i - 1].Timestamp)
                {
                    needsAutofill = true;
                    break;
                }
            }

            // Only auto-fill if there's actually a chronological issue
            if (needsAutofill)
            {
                AutoFillCommentsFromPosition(changedPosition + 1);
            }
        }

        /// <summary>
        /// Adds a new post and subscribes to its property changes
        /// </summary>
        public static void AddPost(ForumPost post)
        {
            if (_posts == null) return;

            post.PropertyChanged += OnPostPropertyChanged;
            _posts.Add(post);
        }

        /// <summary>
        /// Triggers validation refresh for all posts and comments
        /// </summary>
        public static void RefreshAllValidation()
        {
            if (_isRefreshing) return; // Prevent recursive calls

            _isRefreshing = true;

            try
            {
                if (_posts != null)
                {
                    foreach (var post in _posts)
                    {
                        post.RefreshValidation();
                    }
                }

                if (_comments != null)
                {
                    foreach (var comment in _comments)
                    {
                        comment.RefreshValidation();
                    }
                }
            }
            finally
            {
                _isRefreshing = false;
            }
        }
    }

    /// <summary>
    /// Interaction logic for ForumPage.xaml
    /// </summary>
    public partial class ForumPage : Page
    {
        private List<string> _lastValidationErrors = new List<string>();

        public ForumPage()
        {
            InitializeComponent();

            // Use the static data manager collections
            PostsPanel.ItemsSource = ForumDataManager.Posts;
            CommentsPanel.ItemsSource = ForumDataManager.Comments;
            NavigationPanel.ItemsSource = ForumDataManager.NavigationItems;
        }

        private bool ValidateAll()
        {
            bool ok = true;
            var errorMessages = new List<string>();

            // Validate navigation items
            foreach (var navItem in ForumDataManager.NavigationItems)
            {
                string[] navProps = { "Title" };
                foreach (var p in navProps)
                {
                    var err = (navItem as IDataErrorInfo)[p];
                    if (!string.IsNullOrEmpty(err))
                    {
                        ok = false;
                        errorMessages.Add($"Navigation item {navItem.Position + 1}: {err}");
                    }
                }
                navItem.IsValid = ok;

                // Validate sub-items
                foreach (var subItem in navItem.SubItems)
                {
                    string[] subProps = { "Title" };
                    foreach (var p in subProps)
                    {
                        var err = (subItem as IDataErrorInfo)[p];
                        if (!string.IsNullOrEmpty(err))
                        {
                            ok = false;
                            errorMessages.Add($"Navigation sub-item {subItem.Position + 1}: {err}");
                        }
                    }
                    subItem.IsValid = ok;
                }
            }

            // Validate posts (including timestamp validation)
            foreach (var post in ForumDataManager.Posts)
            {
                string[] postProps = { "Subject", "Username", "Content", "Timestamp" };
                foreach (var p in postProps)
                {
                    var err = (post as IDataErrorInfo)[p];
                    if (!string.IsNullOrEmpty(err))
                    {
                        ok = false;
                        errorMessages.Add($"Post {post.Position + 1} {p}: {err}");
                    }
                }
                post.IsValid = ok;
            }

            // Validate comments (including timestamp validation)
            foreach (var comment in ForumDataManager.Comments)
            {
                string[] commentProps = { "Username", "Content", "Timestamp" };
                foreach (var p in commentProps)
                {
                    var err = (comment as IDataErrorInfo)[p];
                    if (!string.IsNullOrEmpty(err))
                    {
                        ok = false;
                        errorMessages.Add($"Comment {comment.Position + 1} {p}: {err}");
                    }
                }
                comment.IsValid = ok;
            }

            // Validate tags
            foreach (var post in ForumDataManager.Posts)
            {
                foreach (var tag in post.Tags)
                {
                    var err = (tag as IDataErrorInfo)["Text"];
                    if (!string.IsNullOrEmpty(err))
                    {
                        ok = false;
                        errorMessages.Add($"Post {post.Position + 1} Tag {tag.Position + 1}: {err}");
                    }
                }
            }

            // Store error messages for the export validation
            _lastValidationErrors = errorMessages;
            return ok;
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateAll())
            {
                var errorMessage = "Please fix the following errors before exporting:\n\n";

                // Group similar errors and show the first 10 to avoid overwhelming the user
                var groupedErrors = _lastValidationErrors.Take(10).ToList();
                errorMessage += string.Join("\n", groupedErrors);

                if (_lastValidationErrors.Count > 10)
                {
                    errorMessage += $"\n\n... and {_lastValidationErrors.Count - 10} more error(s)";
                }

                System.Windows.MessageBox.Show(
                    errorMessage,
                    "Validation Errors",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            exportPage();
        }

        /// <summary>
        /// Exports the forum page content as HTML, CSS, and JavaScript files inside a password-protected ZIP archive.
        /// The HTML file contains forum ASCII art with exercise banners, links to a CSS file that makes all text bold,
        /// and includes a JavaScript file for potential future functionality.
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

            // Define exercise banner HTML - big red text to indicate this is not a real website
            string exerciseBanner = @"
<div style='background-color:#ff0000;color:#ffffff;text-align:center;padding:20px;margin:10px 0;border:5px solid #cc0000;font-size:48px;font-weight:bold;font-family:Arial,sans-serif;text-shadow:2px 2px 4px #000000;'>
    EXERCISE EXERCISE EXERCISE
    <div style='font-size:24px;margin-top:10px;'>THIS IS NOT A REAL WEBSITE</div>
</div>";

            // Create HTML document with exercise banners at top and bottom, ASCII art, CSS link, and JS include
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Forum ASCII Art</title>
    <link rel='stylesheet' type='text/css' href='style.css'>
    <script src='script.js'></script>
</head>
<body style='background:#111;color:#ddd;font-family:monospace;padding:20px;'>" + 
    exerciseBanner + @"
<pre>" + asciiArt + @"</pre>" + 
    exerciseBanner + @"
</body>
</html>";

            // CSS content to make all text bold and enhance exercise banner visibility
            string cssContent = @"body, pre {
    font-weight: bold;
}

/* Ensure exercise banner is always visible and prominent */
div[style*='background-color:#ff0000'] {
    animation: pulse 2s infinite;
    box-shadow: 0 0 20px #ff0000;
    border-radius: 10px;
}

@keyframes pulse {
    0% { opacity: 1; }
    50% { opacity: 0.7; }
    100% { opacity: 1; }
}";

            // JavaScript content: placeholder for future functionality (no alert)
            string jsContent = @"// Forum page JavaScript
// This file is reserved for future functionality

// Example function for potential forum features
function initializeForum() {
    // Future forum initialization code can go here
    console.log('Forum page loaded');
}

// Initialize when DOM is ready
document.addEventListener('DOMContentLoaded', function() {
    initializeForum();
});";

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

        // Navigation item event handlers
        private void CreateNavigationButton_Click(object sender, RoutedEventArgs e)
        {
            var newNavItem = new NavigationItem { Title = "", Position = ForumDataManager.NavigationItems.Count };
            ForumDataManager.NavigationItems.Add(newNavItem);
        }

        private void NavMoveUpButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var navItem = (NavigationItem)button.DataContext;
            var index = ForumDataManager.NavigationItems.IndexOf(navItem);
            if (index > 0)
            {
                ForumDataManager.NavigationItems.Move(index, index - 1);
                ForumDataManager.UpdateNavigationPositions();
            }
        }

        private void NavMoveDownButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var navItem = (NavigationItem)button.DataContext;
            var index = ForumDataManager.NavigationItems.IndexOf(navItem);
            if (index < ForumDataManager.NavigationItems.Count - 1)
            {
                ForumDataManager.NavigationItems.Move(index, index + 1);
                ForumDataManager.UpdateNavigationPositions();
            }
        }

        private void NavDeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var navItem = (NavigationItem)button.DataContext;
            ForumDataManager.NavigationItems.Remove(navItem);
            ForumDataManager.UpdateNavigationPositions();
        }

        private void CreateSubItemButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var navItem = (NavigationItem)button.DataContext;
            var newSubItem = new NavigationSubItem { Title = "", Position = navItem.SubItems.Count };
            navItem.SubItems.Add(newSubItem);
        }

        private void SubItemDeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var subItem = (NavigationSubItem)button.DataContext;
            
            // Find the parent navigation item
            foreach (var navItem in ForumDataManager.NavigationItems)
            {
                if (navItem.SubItems.Contains(subItem))
                {
                    navItem.SubItems.Remove(subItem);
                    // Update positions
                    for (int i = 0; i < navItem.SubItems.Count; i++)
                        navItem.SubItems[i].Position = i;
                    break;
                }
            }
        }

        private void SubItemMoveUpButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var subItem = (NavigationSubItem)button.DataContext;
            
            // Find the parent navigation item
            foreach (var navItem in ForumDataManager.NavigationItems)
            {
                if (navItem.SubItems.Contains(subItem))
                {
                    var index = navItem.SubItems.IndexOf(subItem);
                    if (index > 0)
                    {
                        navItem.SubItems.Move(index, index - 1);
                        // Update positions
                        for (int i = 0; i < navItem.SubItems.Count; i++)
                            navItem.SubItems[i].Position = i;
                    }
                    break;
                }
            }
        }

        private void SubItemMoveDownButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var subItem = (NavigationSubItem)button.DataContext;
            
            // Find the parent navigation item
            foreach (var navItem in ForumDataManager.NavigationItems)
            {
                if (navItem.SubItems.Contains(subItem))
                {
                    var index = navItem.SubItems.IndexOf(subItem);
                    if (index < navItem.SubItems.Count - 1)
                    {
                        navItem.SubItems.Move(index, index + 1);
                        // Update positions
                        for (int i = 0; i < navItem.SubItems.Count; i++)
                            navItem.SubItems[i].Position = i;
                    }
                    break;
                }
            }
        }

        // Changed from "Create Post" to "Create Comment"
        private void CreateCommentButton_Click(object sender, RoutedEventArgs e)
        {
            var newComment = new ForumComment { Position = ForumDataManager.Comments.Count };

            // Always base timestamp on the original post
            if (ForumDataManager.Posts.Count > 0)
            {
                var originalPost = ForumDataManager.Posts[0]; // Use first post as base
                var postTime = originalPost.Timestamp;
                var random = new Random();

                // Calculate time after the post
                DateTime newTime;
                if (ForumDataManager.Comments.Count > 0)
                {
                    // Add after the last comment
                    var lastComment = ForumDataManager.Comments.Last();
                    var minutesToAdd = random.Next(5, 16);
                    newTime = lastComment.Timestamp.AddMinutes(minutesToAdd);
                }
                else
                {
                    // First comment - place it after the post
                    var minutesAfterPost = random.Next(5, 30); // 5 to 30 minutes after post
                    newTime = postTime.AddMinutes(minutesAfterPost);
                }

                newComment.SetTimestampSilently(newTime);
            }

            ForumDataManager.Comments.Add(newComment);
            
            // Refresh validation after adding comment
            ForumDataManager.RefreshAllValidation();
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
                ForumDataManager.RefreshAllValidation();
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
                ForumDataManager.RefreshAllValidation();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var post = (ForumPost)button.DataContext;
            ForumDataManager.Posts.Remove(post);
            ForumDataManager.UpdatePostPositions();
            ForumDataManager.RefreshAllValidation();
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
                ForumDataManager.RefreshAllValidation();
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
                ForumDataManager.RefreshAllValidation();
            }
        }

        private void CommentDeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var comment = (ForumComment)button.DataContext;
            ForumDataManager.Comments.Remove(comment);
            ForumDataManager.UpdateCommentPositions();
            ForumDataManager.RefreshAllValidation();
        }

        // Add these event handlers to the ForumPage class
        private void CreateTagButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var post = (ForumPost)button.DataContext;
            var newTag = new PostTag { Text = "", Position = post.Tags.Count };
            post.Tags.Add(newTag);
        }

        private void TagDeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var tag = (PostTag)button.DataContext;
            
            // Find the parent post
            foreach (var post in ForumDataManager.Posts)
            {
                if (post.Tags.Contains(tag))
                {
                    post.Tags.Remove(tag);
                    // Update positions
                    for (int i = 0; i < post.Tags.Count; i++)
                        post.Tags[i].Position = i;
                    break;
                }
            }
        }

        private void TagMoveUpButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var tag = (PostTag)button.DataContext;
            
            // Find the parent post
            foreach (var post in ForumDataManager.Posts)
            {
                if (post.Tags.Contains(tag))
                {
                    var index = post.Tags.IndexOf(tag);
                    if (index > 0)
                    {
                        post.Tags.Move(index, index - 1);
                        // Update positions
                        for (int i = 0; i < post.Tags.Count; i++)
                            post.Tags[i].Position = i;
                    }
                    break;
                }
            }
        }

        private void TagMoveDownButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var tag = (PostTag)button.DataContext;
            
            // Find the parent post
            foreach (var post in ForumDataManager.Posts)
            {
                if (post.Tags.Contains(tag))
                {
                    var index = post.Tags.IndexOf(tag);
                    if (index < post.Tags.Count - 1)
                    {
                        post.Tags.Move(index, index + 1);
                        // Update positions
                        for (int i = 0; i < post.Tags.Count; i++)
                            post.Tags[i].Position = i;
                    }
                    break;
                }
            }
        }
    }

    /// <summary>
    /// Represents a navigation item with title and optional sub-items for dropdown functionality
    /// </summary>
    public class NavigationItem : INotifyPropertyChanged, IDataErrorInfo
    {
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _title;
        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(nameof(Title)); }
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

        private ObservableCollection<NavigationSubItem> _subItems;
        public ObservableCollection<NavigationSubItem> SubItems
        {
            get
            {
                if (_subItems == null)
                {
                    _subItems = new ObservableCollection<NavigationSubItem>();
                }
                return _subItems;
            }
        }

        public NavigationItem()
        {
            Title = "";
        }

        // -------- IDataErrorInfo ----------
        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(Title):
                        if (string.IsNullOrWhiteSpace(Title))
                            return "Navigation title is required";
                        if (Title.Length > 50)
                            return "Navigation title must be 50 characters or less";
                        break;
                }
                return null;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    /// <summary>
    /// Represents a sub-item under a navigation item for dropdown functionality
    /// </summary>
    public class NavigationSubItem : INotifyPropertyChanged, IDataErrorInfo
    {
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _title;
        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(nameof(Title)); }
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

        public NavigationSubItem()
        {
            Title = "";
        }

        // -------- IDataErrorInfo ----------
        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(Title):
                        if (string.IsNullOrWhiteSpace(Title))
                            return "Sub-item title is required";
                        if (Title.Length > 50)
                            return "Sub-item title must be 50 characters or less";
                        break;
                }
                return null;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    /// <summary>
    /// Represents a forum post panel with all required fields and change notification.
    /// </summary>
    public class ForumPost : INotifyPropertyChanged, IDataErrorInfo
    {
        private bool _isUpdatingInternally = false;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Refreshes validation by triggering property change notifications
        /// </summary>
        public void RefreshValidation()
        {
            OnPropertyChanged(nameof(Timestamp));
        }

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

                // Always update hour/minute strings to reflect the new timestamp (including after date changes)
                if (!_isUpdatingInternally)
                {
                    _isUpdatingInternally = true;
                    _selectedHourString = value.Hour.ToString("D2");
                    _selectedMinuteString = value.Minute.ToString("D2");
                    OnPropertyChanged(nameof(SelectedHourString));
                    OnPropertyChanged(nameof(SelectedMinuteString));
                    _isUpdatingInternally = false;
                    
                    // NOTE: Removed the automatic RefreshAllValidation call here to prevent recursion
                    // Validation will be triggered through the PropertyChanged event handler in ForumDataManager
                }
            }
        }

        // Properties for interactive time selection with 24-hour format strings
        private string _selectedHourString;
        public string SelectedHourString
        {
            get => _selectedHourString;
            set
            {
                _selectedHourString = value;
                OnPropertyChanged(nameof(SelectedHourString));
                if (!_isUpdatingInternally)
                {
                    UpdateTimestampFromTime();
                }
            }
        }

        private string _selectedMinuteString;
        public string SelectedMinuteString
        {
            get => _selectedMinuteString;
            set
            {
                _selectedMinuteString = value;
                OnPropertyChanged(nameof(SelectedMinuteString));
                if (!_isUpdatingInternally)
                {
                    UpdateTimestampFromTime();
                }
            }
        }

        private void UpdateTimestampFromTime()
        {
            if (!string.IsNullOrEmpty(_selectedHourString) && !string.IsNullOrEmpty(_selectedMinuteString))
            {
                if (int.TryParse(_selectedHourString, out var hour) && int.TryParse(_selectedMinuteString, out var minute))
                {
                    // Use the current timestamp's date (which may have changed due to date rollover)
                    var currentDate = _timestamp.Date;
                    var newTimestamp = currentDate.AddHours(hour).AddMinutes(minute);

                    // Only update if the time actually changed to avoid infinite loops
                    if (newTimestamp != _timestamp)
                    {
                        _isUpdatingInternally = true;
                        _timestamp = newTimestamp;
                        OnPropertyChanged(nameof(Timestamp));
                        _isUpdatingInternally = false;
                    }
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

        private ObservableCollection<PostTag> _tags;
        public ObservableCollection<PostTag> Tags
        {
            get
            {
                if (_tags == null)
                {
                    _tags = new ObservableCollection<PostTag>();
                }
                return _tags;
            }
        }

        public ForumPost()
        {
            Subject = "";
            Username = "";

            // Initialize with current date and time instead of just today
            var now = DateTime.Now;
            _timestamp = now;
            _selectedHourString = now.Hour.ToString("D2");
            _selectedMinuteString = now.Minute.ToString("D2");

            Content = "";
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
                    case nameof(Timestamp):
                        return ForumDataManager.ValidatePostTimestamp(this);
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
        private bool _isUpdatingInternally = false;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        /// <summary>
        /// Refreshes validation by triggering property change notifications
        /// </summary>
        public void RefreshValidation()
        {
            OnPropertyChanged(nameof(Timestamp));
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

                // Always update hour/minute strings to reflect the new timestamp (including after date changes)
                if (!_isUpdatingInternally)
                {
                    _isUpdatingInternally = true;
                    _selectedHourString = value.Hour.ToString("D2");
                    _selectedMinuteString = value.Minute.ToString("D2");
                    OnPropertyChanged(nameof(SelectedHourString));
                    OnPropertyChanged(nameof(SelectedMinuteString));
                    _isUpdatingInternally = false;
                    
                    // NOTE: Removed the automatic RefreshAllValidation call here to prevent recursion
                    // Validation will be triggered through the PropertyChanged event handler in ForumDataManager
                }
            }
        }
        /// <summary>
        /// Sets the timestamp without triggering auto-fill logic (used by auto-fill system itself)
        /// </summary>
        public void SetTimestampSilently(DateTime timestamp)
        {
            _isUpdatingInternally = true;

            // Update the full timestamp
            _timestamp = timestamp;

            // Update the hour/minute strings to reflect the new timestamp (including date changes)
            _selectedHourString = timestamp.Hour.ToString("D2");
            _selectedMinuteString = timestamp.Minute.ToString("D2");

            // Notify all properties that changed
            OnPropertyChanged(nameof(Timestamp));
            OnPropertyChanged(nameof(SelectedHourString));
            OnPropertyChanged(nameof(SelectedMinuteString));

            _isUpdatingInternally = false;
        }

        // Properties for interactive time selection with 24-hour format strings
        private string _selectedHourString;
        public string SelectedHourString
        {
            get => _selectedHourString;
            set
            {
                _selectedHourString = value;
                OnPropertyChanged(nameof(SelectedHourString));
                if (!_isUpdatingInternally)
                {
                    UpdateTimestampFromTime();
                }
            }
        }

        private string _selectedMinuteString;
        public string SelectedMinuteString
        {
            get => _selectedMinuteString;
            set
            {
                _selectedMinuteString = value;
                OnPropertyChanged(nameof(SelectedMinuteString));
                if (!_isUpdatingInternally)
                {
                    UpdateTimestampFromTime();
                }
            }
        }

        private void UpdateTimestampFromTime()
        {
            if (!string.IsNullOrEmpty(_selectedHourString) && !string.IsNullOrEmpty(_selectedMinuteString))
            {
                if (int.TryParse(_selectedHourString, out var hour) && int.TryParse(_selectedMinuteString, out var minute))
                {
                    // Use the current timestamp's date (which may have changed due to date rollover)
                    var currentDate = _timestamp.Date;
                    var newTimestamp = currentDate.AddHours(hour).AddMinutes(minute);

                    // Only update if the time actually changed to avoid infinite loops
                    if (newTimestamp != _timestamp)
                    {
                        _isUpdatingInternally = true;
                        _timestamp = newTimestamp;
                        OnPropertyChanged(nameof(Timestamp));
                        _isUpdatingInternally = false;

                        // Trigger chronological validation when user manually changes timestamp
                        var position = ForumDataManager.Comments.IndexOf(this);
                        if (position >= 0)
                        {
                            ForumDataManager.ValidateChronologicalOrder(position);
                        }
                    }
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
            Username = "";

            // Initialize with current date and time instead of just today
            var now = DateTime.Now;
            _timestamp = now;
            _selectedHourString = now.Hour.ToString("D2");
            _selectedMinuteString = now.Minute.ToString("D2");

            Content = "";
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
                    case nameof(Timestamp):
                        return ForumDataManager.ValidateCommentTimestamp(this);
                }
                return null;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    /// <summary>
    /// Represents a simple post tag with text content
    /// </summary>
    public class PostTag : INotifyPropertyChanged, IDataErrorInfo
    {
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private string _text;
        public string Text
        {
            get => _text;
            set { _text = value; OnPropertyChanged(nameof(Text)); }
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

        public PostTag()
        {
            Text = "";
        }

        // -------- IDataErrorInfo ----------
        public string Error => null;

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(Text):
                        if (string.IsNullOrWhiteSpace(Text))
                            return "Tag text is required";
                        if (Text.Length > 30)
                            return "Tag text must be 30 characters or less";
                        break;
                }
                return null;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}