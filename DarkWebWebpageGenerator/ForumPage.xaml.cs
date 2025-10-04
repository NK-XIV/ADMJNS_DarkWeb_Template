using Ionic.Zip;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Interaction logic for ForumPage.xaml
    /// </summary>
    public partial class ForumPage : Page
    {
        private List<string> _lastValidationErrors = new List<string>();

        // Maximum image dimensions for forum images
        private const int MAX_IMAGE_WIDTH = 800;
        private const int MAX_IMAGE_HEIGHT = 600;
        private const long MAX_FILE_SIZE_BYTES = 5 * 1024 * 1024; // 5MB

        // Maximum dimensions for profile pictures (smaller than regular images)
        private const int MAX_PROFILE_PICTURE_WIDTH = 200;
        private const int MAX_PROFILE_PICTURE_HEIGHT = 200;

        public ICommand UploadPostImageCommand { get; }
        public ICommand UploadCommentImageCommand { get; }
        public ICommand UploadPostProfilePictureCommand { get; }
        public ICommand UploadCommentProfilePictureCommand { get; }

        public ForumPage()
        {
            InitializeComponent();

            // Initialize image upload commands
            UploadPostImageCommand = new RelayCommand<ForumPost>(UploadPostImage);
            UploadCommentImageCommand = new RelayCommand<ForumComment>(UploadCommentImage);
            UploadPostProfilePictureCommand = new RelayCommand<ForumPost>(UploadPostProfilePicture);
            UploadCommentProfilePictureCommand = new RelayCommand<ForumComment>(UploadCommentProfilePicture);

            // Use the static data manager collections
            PostsPanel.ItemsSource = ForumDataManager.Posts;
            CommentsPanel.ItemsSource = ForumDataManager.Comments;
            NavigationPanel.ItemsSource = ForumDataManager.NavigationItems;

            // Set data context for command binding
            this.DataContext = this;
        }

        private void UploadPostProfilePicture(ForumPost post)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select Profile Picture for Post",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Check file size first
                    var fileInfo = new FileInfo(dialog.FileName);
                    if (fileInfo.Length > MAX_FILE_SIZE_BYTES)
                    {
                        var sizeInMB = Math.Round(fileInfo.Length / (1024.0 * 1024.0), 2);
                        var maxSizeInMB = MAX_FILE_SIZE_BYTES / (1024.0 * 1024.0);
                        System.Windows.MessageBox.Show($"Profile picture file is too large ({sizeInMB} MB). Maximum allowed size is {maxSizeInMB} MB.",
                            "File Too Large", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(dialog.FileName, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                    bitmap.EndInit();
                    bitmap.Freeze();

                    // Automatically resize profile pictures to fit within profile picture dimensions
                    if (bitmap.PixelWidth > MAX_PROFILE_PICTURE_WIDTH || bitmap.PixelHeight > MAX_PROFILE_PICTURE_HEIGHT)
                    {
                        bitmap = ResizeImage(bitmap, MAX_PROFILE_PICTURE_WIDTH, MAX_PROFILE_PICTURE_HEIGHT);
                    }

                    post.ProfilePicture = bitmap;
                    post.ProfilePictureFileName = "profile_" + Path.GetFileName(dialog.FileName);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Failed to load profile picture:\n{ex.Message}",
                        "Profile Picture Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void UploadCommentProfilePicture(ForumComment comment)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select Profile Picture for Comment",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Check file size first
                    var fileInfo = new FileInfo(dialog.FileName);
                    if (fileInfo.Length > MAX_FILE_SIZE_BYTES)
                    {
                        var sizeInMB = Math.Round(fileInfo.Length / (1024.0 * 1024.0), 2);
                        var maxSizeInMB = MAX_FILE_SIZE_BYTES / (1024.0 * 1024.0);
                        System.Windows.MessageBox.Show($"Profile picture file is too large ({sizeInMB} MB). Maximum allowed size is {maxSizeInMB} MB.",
                            "File Too Large", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(dialog.FileName, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                    bitmap.EndInit();
                    bitmap.Freeze();

                    // Automatically resize profile pictures to fit within profile picture dimensions
                    if (bitmap.PixelWidth > MAX_PROFILE_PICTURE_WIDTH || bitmap.PixelHeight > MAX_PROFILE_PICTURE_HEIGHT)
                    {
                        bitmap = ResizeImage(bitmap, MAX_PROFILE_PICTURE_WIDTH, MAX_PROFILE_PICTURE_HEIGHT);
                    }

                    comment.ProfilePicture = bitmap;
                    comment.ProfilePictureFileName = "profile_" + Path.GetFileName(dialog.FileName);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Failed to load profile picture:\n{ex.Message}",
                        "Profile Picture Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void UploadPostImage(ForumPost post)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select Image for Post",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Check file size first
                    var fileInfo = new FileInfo(dialog.FileName);
                    if (fileInfo.Length > MAX_FILE_SIZE_BYTES)
                    {
                        var sizeInMB = Math.Round(fileInfo.Length / (1024.0 * 1024.0), 2);
                        var maxSizeInMB = MAX_FILE_SIZE_BYTES / (1024.0 * 1024.0);
                        System.Windows.MessageBox.Show($"Image file is too large ({sizeInMB} MB). Maximum allowed size is {maxSizeInMB} MB.",
                            "File Too Large", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(dialog.FileName, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                    bitmap.EndInit();
                    bitmap.Freeze();

                    // Check if resizing is needed
                    if (bitmap.PixelWidth > MAX_IMAGE_WIDTH || bitmap.PixelHeight > MAX_IMAGE_HEIGHT)
                    {
                        var result = System.Windows.MessageBox.Show(
                            $"The selected image is {bitmap.PixelWidth}×{bitmap.PixelHeight} pixels, which exceeds the maximum size of {MAX_IMAGE_WIDTH}×{MAX_IMAGE_HEIGHT} pixels.\n\n" +
                            "Would you like to automatically resize it to fit within the maximum dimensions?",
                            "Image Too Large", MessageBoxButton.YesNo, MessageBoxImage.Question);

                        if (result == MessageBoxResult.Yes)
                        {
                            bitmap = ResizeImage(bitmap, MAX_IMAGE_WIDTH, MAX_IMAGE_HEIGHT);
                        }
                        else
                        {
                            return; // User chose not to resize
                        }
                    }

                    post.Image = bitmap;
                    post.ImageFileName = Path.GetFileName(dialog.FileName);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Failed to load image:\n{ex.Message}",
                        "Image Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void UploadCommentImage(ForumComment comment)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select Image for Comment",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Check file size first
                    var fileInfo = new FileInfo(dialog.FileName);
                    if (fileInfo.Length > MAX_FILE_SIZE_BYTES)
                    {
                        var sizeInMB = Math.Round(fileInfo.Length / (1024.0 * 1024.0), 2);
                        var maxSizeInMB = MAX_FILE_SIZE_BYTES / (1024.0 * 1024.0);
                        System.Windows.MessageBox.Show($"Image file is too large ({sizeInMB} MB). Maximum allowed size is {maxSizeInMB} MB.",
                            "File Too Large", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(dialog.FileName, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                    bitmap.EndInit();
                    bitmap.Freeze();

                    // Check if resizing is needed
                    if (bitmap.PixelWidth > MAX_IMAGE_WIDTH || bitmap.PixelHeight > MAX_IMAGE_HEIGHT)
                    {
                        var result = System.Windows.MessageBox.Show(
                            $"The selected image is {bitmap.PixelWidth}×{bitmap.PixelHeight} pixels, which exceeds the maximum size of {MAX_IMAGE_WIDTH}×{MAX_IMAGE_HEIGHT} pixels.\n\n" +
                            "Would you like to automatically resize it to fit within the maximum dimensions?",
                            "Image Too Large", MessageBoxButton.YesNo, MessageBoxImage.Question);

                        if (result == MessageBoxResult.Yes)
                        {
                            bitmap = ResizeImage(bitmap, MAX_IMAGE_WIDTH, MAX_IMAGE_HEIGHT);
                        }
                        else
                        {
                            return; // User chose not to resize
                        }
                    }

                    comment.Image = bitmap;
                    comment.ImageFileName = Path.GetFileName(dialog.FileName);
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Failed to load image:\n{ex.Message}",
                        "Image Load Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Resizes a BitmapImage to fit within the specified maximum dimensions while maintaining aspect ratio
        /// </summary>
        private BitmapImage ResizeImage(BitmapImage originalImage, int maxWidth, int maxHeight)
        {
            // Calculate the scaling factor to maintain aspect ratio
            double scaleX = (double)maxWidth / originalImage.PixelWidth;
            double scaleY = (double)maxHeight / originalImage.PixelHeight;
            double scale = Math.Min(scaleX, scaleY);

            // Calculate new dimensions
            int newWidth = (int)(originalImage.PixelWidth * scale);
            int newHeight = (int)(originalImage.PixelHeight * scale);

            // Create a new BitmapImage with the calculated dimensions
            var resizedBitmap = new BitmapImage();
            resizedBitmap.BeginInit();
            resizedBitmap.UriSource = originalImage.UriSource;
            resizedBitmap.DecodePixelWidth = newWidth;
            resizedBitmap.DecodePixelHeight = newHeight;
            resizedBitmap.CacheOption = BitmapCacheOption.OnLoad;
            resizedBitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
            resizedBitmap.EndInit();
            resizedBitmap.Freeze();

            return resizedBitmap;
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
            }

            // Validate posts (including timestamp validation)
            foreach (var post in ForumDataManager.Posts)
            {
                bool postValid = true;
                string[] postProps = { "Subject", "Username", "Content", "Timestamp" };
                foreach (var p in postProps)
                {
                    var err = (post as IDataErrorInfo)[p];
                    if (!string.IsNullOrEmpty(err))
                    {
                        ok = false;
                        postValid = false;
                        errorMessages.Add($"Post {post.Position + 1} {p}: {err}");
                    }
                }
                post.IsValid = postValid;
            }

            // Validate comments (including timestamp validation)
            foreach (var comment in ForumDataManager.Comments)
            {
                bool commentValid = true;
                string[] commentProps = { "Username", "Content", "Timestamp" };
                foreach (var p in commentProps)
                {
                    var err = (comment as IDataErrorInfo)[p];
                    if (!string.IsNullOrEmpty(err))
                    {
                        ok = false;
                        commentValid = false;
                        errorMessages.Add($"Comment {comment.Position + 1} {p}: {err}");
                    }
                }
                comment.IsValid = commentValid;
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
        /// Creates proper folder structure: css/ for stylesheets, js/ for scripts, images/ for uploaded images.
        /// </summary>
        public void exportPage()
        {
            try
            {
                // Get the banner setting from the checkbox
                bool includeBanner = IncludeBannerCheckBox.IsChecked ?? true;

                // Create temporary directory for files before zipping
                string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
                Directory.CreateDirectory(tempDir);

                // Create subdirectories for proper folder structure
                string cssDir = Path.Combine(tempDir, "css");
                string jsDir = Path.Combine(tempDir, "js");
                string imagesDir = Path.Combine(tempDir, "images");
                Directory.CreateDirectory(cssDir);
                Directory.CreateDirectory(jsDir);
                Directory.CreateDirectory(imagesDir);

                // Process and save uploaded images FIRST (before HTML generation)
                // This ensures the original filenames are preserved
                ProcessAndSaveImages(imagesDir);

                // Generate HTML content using the template and UI inputs (AFTER images are processed)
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

                // Define paths for HTML, CSS, and JS files with proper folder structure
                string htmlPath = Path.Combine(tempDir, "forumtemplate.html");
                string cssPath = Path.Combine(cssDir, "forumtemplate.css");   // CSS goes in css/ folder
                string jsPath = Path.Combine(jsDir, "forumtemplate.js");      // JS in js/ folder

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
                    
                    // Add images if any exist
                    if (Directory.Exists(imagesDir) && Directory.GetFiles(imagesDir).Length > 0)
                    {
                        var imageFiles = Directory.GetFiles(imagesDir);
                        foreach (var imageFile in imageFiles)
                        {
                            zip.AddFile(imageFile, "images");     // Images in images/ folder
                        }
                    }
                    
                    zip.Save(dialog.FileName);
                }

                // Clean up temporary files and directories
                File.Delete(htmlPath);
                File.Delete(cssPath);
                File.Delete(jsPath);
                
                // Clean up image files
                if (Directory.Exists(imagesDir))
                {
                    var imageFiles = Directory.GetFiles(imagesDir);
                    foreach (var imageFile in imageFiles)
                    {
                        File.Delete(imageFile);
                    }
                    Directory.Delete(imagesDir);
                }
                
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
                    System.Windows.MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Processes and saves uploaded images to the images directory using original filenames
        /// </summary>
        private void ProcessAndSaveImages(string imagesDir)
        {
            try
            {
                // Keep track of used filenames to handle duplicates
                var usedFilenames = new HashSet<string>();

                // Always copy the default profile image first
                CopyDefaultProfileImage(imagesDir, usedFilenames);

                // Process post images
                foreach (var post in ForumDataManager.Posts)
                {
                    // Handle regular post images
                    if (post.Image != null && post.Image is BitmapSource bitmapSource && !string.IsNullOrEmpty(post.ImageFileName))
                    {
                        string finalFileName = GetUniqueFileName(post.ImageFileName, usedFilenames);
                        string imagePath = Path.Combine(imagesDir, finalFileName);
                        SaveBitmapSourceToFile(bitmapSource, imagePath, Path.GetExtension(finalFileName));
                        
                        // Update filename if it changed
                        if (finalFileName != post.ImageFileName)
                        {
                            post.ImageFileName = finalFileName;
                        }
                    }

                    // Handle post profile pictures
                    if (post.ProfilePicture != null && post.ProfilePicture is BitmapSource profileBitmapSource && !string.IsNullOrEmpty(post.ProfilePictureFileName))
                    {
                        string finalFileName = GetUniqueFileName(post.ProfilePictureFileName, usedFilenames);
                        string imagePath = Path.Combine(imagesDir, finalFileName);
                        SaveBitmapSourceToFile(profileBitmapSource, imagePath, Path.GetExtension(finalFileName));
                        
                        // Update filename if it changed
                        if (finalFileName != post.ProfilePictureFileName)
                        {
                            post.ProfilePictureFileName = finalFileName;
                        }
                    }
                }

                // Process comment images
                foreach (var comment in ForumDataManager.Comments)
                {
                    // Handle regular comment images
                    if (comment.Image != null && comment.Image is BitmapSource bitmapSource && !string.IsNullOrEmpty(comment.ImageFileName))
                    {
                        string finalFileName = GetUniqueFileName(comment.ImageFileName, usedFilenames);
                        string imagePath = Path.Combine(imagesDir, finalFileName);
                        SaveBitmapSourceToFile(bitmapSource, imagePath, Path.GetExtension(finalFileName));
                        
                        // Update filename if it changed
                        if (finalFileName != comment.ImageFileName)
                        {
                            comment.ImageFileName = finalFileName;
                        }
                    }

                    // Handle comment profile pictures
                    if (comment.ProfilePicture != null && comment.ProfilePicture is BitmapSource profileBitmapSource && !string.IsNullOrEmpty(comment.ProfilePictureFileName))
                    {
                        string finalFileName = GetUniqueFileName(comment.ProfilePictureFileName, usedFilenames);
                        string imagePath = Path.Combine(imagesDir, finalFileName);
                        SaveBitmapSourceToFile(profileBitmapSource, imagePath, Path.GetExtension(finalFileName));
                        
                        // Update filename if it changed
                        if (finalFileName != comment.ProfilePictureFileName)
                        {
                            comment.ProfilePictureFileName = finalFileName;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Failed to process images: {ex.Message}", 
                    "Image Processing Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Copies the default profile image to the export images directory
        /// </summary>
        private void CopyDefaultProfileImage(string imagesDir, HashSet<string> usedFilenames)
        {
            try
            {
                // Use the same pattern as the marketplace - look in the application's base directory
                string sourceImagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "default-profile.png");
                
                System.Diagnostics.Debug.WriteLine($"Looking for default-profile.png at: {sourceImagePath}");
                
                // If default image file exists, copy it
                if (File.Exists(sourceImagePath))
                {
                    string destPath = Path.Combine(imagesDir, "default-profile.png");
                    File.Copy(sourceImagePath, destPath, true);
                    usedFilenames.Add("default-profile.png");
                    System.Diagnostics.Debug.WriteLine($"Successfully copied default profile image from: {sourceImagePath} to: {destPath}");
                }
                else
                {
                    // If no default image file exists, show where we looked
                    usedFilenames.Add("default-profile.png");
                    System.Diagnostics.Debug.WriteLine($"No default profile image found at: {sourceImagePath}");
                    
                    System.Windows.MessageBox.Show($"Could not find default-profile.png at:\n{sourceImagePath}\n\nApplication base directory is:\n{AppDomain.CurrentDomain.BaseDirectory}", 
                        "Default Image Not Found", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            catch (Exception ex)
            {
                // If copying fails, show error and just track the filename
                System.Diagnostics.Debug.WriteLine($"Failed to copy default profile image: {ex.Message}");
                usedFilenames.Add("default-profile.png");
                
                System.Windows.MessageBox.Show($"Failed to copy default profile image: {ex.Message}", 
                    "Copy Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Creates a simple default profile image programmatically
        /// </summary>
        private void CreateDefaultProfileImage(string imagesDir, HashSet<string> usedFilenames)
        {
            // This method is no longer used - we don't create programmatic images
            // Just track the filename for consistency
            try
            {
                usedFilenames.Add("default-profile.png");
                System.Diagnostics.Debug.WriteLine("Skipping programmatic default profile image creation");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to track default profile image filename: {ex.Message}");
            }
        }

        /// <summary>
        /// Gets a unique filename by handling duplicates
        /// </summary>
        private string GetUniqueFileName(string originalFileName, HashSet<string> usedFilenames)
        {
            string fileName = Path.GetFileNameWithoutExtension(originalFileName);
            string extension = Path.GetExtension(originalFileName);
            
            // If no extension or unsupported, use .png
            if (string.IsNullOrEmpty(extension) || 
                !new[] { ".jpg", ".jpeg", ".png", ".bmp", ".gif" }.Contains(extension.ToLower()))
            {
                extension = ".png";
            }

            string finalFileName = originalFileName;
            int counter = 1;
            
            // Handle duplicate filenames
            while (usedFilenames.Contains(finalFileName.ToLower()))
            {
                finalFileName = $"{fileName}_{counter}{extension}";
                counter++;
            }
            
            usedFilenames.Add(finalFileName.ToLower());
            return finalFileName;
        }

        /// <summary>
        /// Saves a BitmapSource to a file with the appropriate encoder based on extension
        /// </summary>
        private void SaveBitmapSourceToFile(BitmapSource bitmapSource, string filePath, string extension)
        {
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                BitmapEncoder encoder;
                
                switch (extension.ToLower())
                {
                    case ".jpg":
                    case ".jpeg":
                        encoder = new JpegBitmapEncoder();
                        break;
                    case ".bmp":
                        encoder = new BmpBitmapEncoder();
                        break;
                    case ".gif":
                        encoder = new GifBitmapEncoder();
                        break;
                    case ".png":
                    default:
                        encoder = new PngBitmapEncoder();
                        break;
                }
                
                encoder.Frames.Add(BitmapFrame.Create(bitmapSource));
                encoder.Save(fileStream);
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

        // Comment event handlers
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

        // Post event handlers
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

        // Tag event handlers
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

        /// <summary>
        /// Relay command implementation for image upload commands
        /// </summary>
        public class RelayCommand<T> : ICommand
        {
            private readonly Action<T> _execute;
            private readonly Func<T, bool> _canExecute;

            public RelayCommand(Action<T> execute, Func<T, bool> canExecute = null)
            {
                _execute = execute ?? throw new ArgumentNullException(nameof(execute));
                _canExecute = canExecute;
            }

            public bool CanExecute(object parameter) => _canExecute?.Invoke((T)parameter) ?? true;
            public void Execute(object parameter) => _execute((T)parameter);
            public event EventHandler CanExecuteChanged { add { } remove { } }
        }
    }
}