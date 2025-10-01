using Ionic.Zip;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;

namespace DarkWebWebpageGenerator
{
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
        /// Exports the forum page content as HTML, CSS, and JavaScript files inside a ZIP archive.
        /// Uses the forum template files and inserts UI inputs into them.
        /// Creates proper folder structure: css/ for stylesheets, js/ for scripts.
        /// </summary>
        public void exportPage()
        {
            try
            {
                // Get the banner setting from the checkbox
                bool includeBanner = IncludeBannerCheckBox.IsChecked ?? true;

                // Generate HTML content using the template and UI inputs
                string htmlContent = ForumHtmlGenerator.GenerateHtml();
                
                // Generate CSS content using the CSS generator with banner toggle
                string cssContent = ForumCssGenerator.GenerateCss(includeBanner);

                // Generate JS content
                string jsContent = ForumJsGenerator.GenerateJs();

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

                // Create subdirectories for proper folder structure
                string cssDir = Path.Combine(tempDir, "css");
                string jsDir = Path.Combine(tempDir, "js");
                Directory.CreateDirectory(cssDir);
                Directory.CreateDirectory(jsDir);

                // Define paths for HTML, CSS, and JS files with proper folder structure
                string htmlPath = Path.Combine(tempDir, "forumtemplate.html");
                string cssPath = Path.Combine(cssDir, "forumtemplate.css");   // CSS goes in css/ folder
                string jsPath = Path.Combine(jsDir, "forumtemplate.js");      // JS goes in js/ folder

                // Write HTML, CSS, and JS files
                File.WriteAllText(htmlPath, htmlContent, Encoding.UTF8);
                File.WriteAllText(cssPath, cssContent, Encoding.UTF8);
                File.WriteAllText(jsPath, jsContent, Encoding.UTF8);

                // Ask user if they want password protection
                var passwordResult = System.Windows.MessageBox.Show(
                    "Would you like to password protect the ZIP file?",
                    "Password Protection",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                string password = "";
                if (passwordResult == MessageBoxResult.Yes)
                {
                    // Keep asking for password until user provides a valid one or cancels
                    while (true)
                    {
                        // Prompt user for ZIP password
                        password = Interaction.InputBox(
                            "Enter a password for the ZIP file:", "ZIP Password", "");
                        
                        // If user cancels password input, treat as no password
                        if (password == null)
                        {
                            password = "";
                            break;
                        }

                        // Validate password - must contain at least one non-whitespace character
                        if (string.IsNullOrWhiteSpace(password))
                        {
                            var retryResult = System.Windows.MessageBox.Show(
                                "Password cannot be empty or contain only whitespace characters. Please enter a valid password.\n\nWould you like to try again?",
                                "Invalid Password",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Warning);

                            if (retryResult == MessageBoxResult.No)
                            {
                                password = "";
                                break;
                            }
                            // Continue loop to ask for password again
                        }
                        else
                        {
                            // Valid password entered, break the loop
                            break;
                        }
                    }
                }

                // Create ZIP file with or without password protection
                using (var zip = new ZipFile())
                {
                    // Only set password if user chose to and provided one
                    if (!string.IsNullOrWhiteSpace(password))
                    {
                        zip.Password = password;
                        zip.Encryption = EncryptionAlgorithm.WinZipAes256;
                    }
                    
                    // Add files to ZIP with proper folder structure
                    zip.AddFile(htmlPath, "");                    // HTML in root
                    zip.AddFile(cssPath, "css");                  // CSS in css/ folder
                    zip.AddFile(jsPath, "js");                    // JS in js/ folder
                    
                    zip.Save(dialog.FileName);
                }

                // Clean up temporary files and directories
                File.Delete(htmlPath);
                File.Delete(cssPath);
                File.Delete(jsPath);
                Directory.Delete(cssDir);
                Directory.Delete(jsDir);
                Directory.Delete(tempDir);

                // Show success message
                string bannerStatus = includeBanner ? "with exercise banner" : "without exercise banner";
                string successMessage = !string.IsNullOrWhiteSpace(password) ? 
                    $"Exported successfully {bannerStatus} with password protection!" : 
                    $"Exported successfully {bannerStatus}!";
                
                System.Windows.MessageBox.Show(successMessage, "Export",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Export failed: {ex.Message}", "Export Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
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
}