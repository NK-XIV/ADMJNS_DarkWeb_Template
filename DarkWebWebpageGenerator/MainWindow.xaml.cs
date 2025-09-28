using System;
using System.Windows;
using System.IO;
using System.Windows.Controls;
using System.Windows.Input;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly string _outputDir;

        public MainWindow()
        {
            InitializeComponent();
            _outputDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Output");
            if (!Directory.Exists(_outputDir))
                Directory.CreateDirectory(_outputDir);
        }

        #region Window Control Event Handlers

        /// <summary>
        /// Handles dragging the window when the title bar is clicked and dragged
        /// </summary>
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                try
                {
                    DragMove();
                }
                catch (InvalidOperationException)
                {
                    // Ignore exception that can occur during window state changes
                }
            }
        }

        /// <summary>
        /// Minimize button click handler
        /// </summary>
        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        /// <summary>
        /// Maximize/Restore button click handler
        /// </summary>
        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                WindowState = WindowState.Normal;
                MaximizeButton.Content = "\uE922"; // Maximize icon
                MaximizeButton.ToolTip = "Maximize";
            }
            else
            {
                WindowState = WindowState.Maximized;
                MaximizeButton.Content = "\uE923"; // Restore icon  
                MaximizeButton.ToolTip = "Restore";
            }
        }

        /// <summary>
        /// Close button click handler
        /// </summary>
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        #endregion

        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            // Show dashboard content and hide frame
            DashboardContent.Visibility = Visibility.Visible;
            MainFrame.Visibility = Visibility.Collapsed;
            
            // Update button states
            UpdateNavigationButtonStates("Dashboard");
        }

        private void GenerateMarketplace_Click(object sender, RoutedEventArgs e)
        {
            // Hide dashboard and show frame with marketplace page
            DashboardContent.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(new MarketplacePage());
            
            // Update button states
            UpdateNavigationButtonStates("Marketplace");
        }

        private void GenerateForum_Click(object sender, RoutedEventArgs e)
        {
            // Hide dashboard and show frame with forum page
            DashboardContent.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(new ForumPage());
            
            // Update button states
            UpdateNavigationButtonStates("Forum");
        }

        private void GenerateAdvisory_Click(object sender, RoutedEventArgs e)
        {
            // Hide dashboard and show frame with advisory page
            DashboardContent.Visibility = Visibility.Collapsed;
            MainFrame.Visibility = Visibility.Visible;
            MainFrame.Navigate(new AdvisoryPage());
            
            // Update button states
            UpdateNavigationButtonStates("Advisory");
        }

        private void UpdateNavigationButtonStates(string activeButton)
        {
            // Reset all buttons to default style
            DashboardButton.Background = System.Windows.Media.Brushes.Transparent;
            MarketplaceButton.Background = System.Windows.Media.Brushes.Transparent;
            ForumButton.Background = System.Windows.Media.Brushes.Transparent;
            AdvisoryButton.Background = System.Windows.Media.Brushes.Transparent;

            // Set active button style
            var activeBrush = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(114, 137, 218));
            
            switch (activeButton)
            {
                case "Dashboard":
                    DashboardButton.Background = activeBrush;
                    break;
                case "Marketplace":
                    MarketplaceButton.Background = activeBrush;
                    break;
                case "Forum":
                    ForumButton.Background = activeBrush;
                    break;
                case "Advisory":
                    AdvisoryButton.Background = activeBrush;
                    break;
            }
        }

        private string BuildHtml(string type)
        {
            // Placeholder until we finalize the Templates and their pages
            string bodyCore;
            switch (type)
            {
                case "Marketplace":
                    bodyCore = "<h1>Marketplace Listing</h1><p>Sample product/service entries.</p>";
                    break;
                case "Forum":
                    bodyCore = "<h1>Forum Thread</h1><p>Simulated discussion content.</p>";
                    break;
                case "Advisory":
                    bodyCore = "<h1>Security Advisory</h1><p>Advisory summary placeholder.</p>";
                    break;
                default:
                    bodyCore = "<h1>Generated Page</h1><p>Generic content.</p>";
                    break;
            }

            return "<!DOCTYPE html><html><head><meta charset='utf-8'>" +
                   $"<title>{type} Page</title>" +
                   "<style>body{font-family:Arial,Helvetica,sans-serif;background:#111;color:#ddd;padding:20px;}h1{color:#7ab4ff;}</style>" +
                   "</head><body>" +
                   $"<small>Generated UTC: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}</small>" +
                   bodyCore +
                   "</body></html>";
        }
    }
}
