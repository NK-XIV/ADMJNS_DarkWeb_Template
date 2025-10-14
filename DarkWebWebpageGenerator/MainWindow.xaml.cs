using System;
using System.IO;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Runtime.InteropServices;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly string _outputDir;

        // Store original window dimensions and position before maximizing
        private double _originalLeft;
        private double _originalTop;
        private double _originalWidth;
        private double _originalHeight;
        private bool _hasStoredDimensions = false;

        // Settings management (embedded - no separate file needed)
        private bool _isInitializing = false;
        private readonly string _settingsFilePath;

        // Win32 API for getting proper screen working area
        [DllImport("user32.dll")]
        private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

        [DllImport("user32.dll")]
        private static extern IntPtr MonitorFromPoint(POINT pt, uint dwFlags);

        // Win32 API for cursor management
        [DllImport("user32.dll")]
        private static extern bool SetCursor(IntPtr hCursor);

        [DllImport("user32.dll")]
        private static extern IntPtr LoadCursor(IntPtr hInstance, int lpCursorName);

        // Cursor constants
        private const int IDC_ARROW = 32512;
        private const int IDC_SIZEWE = 32644;  // Left-right resize cursor
        private const int IDC_SIZENS = 32645;  // Up-down resize cursor
        private const int IDC_SIZENWSE = 32642; // Diagonal resize cursor (NW-SE)
        private const int IDC_SIZENESW = 32643; // Diagonal resize cursor (NE-SW)

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MONITORINFO
        {
            public uint cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        private const uint MONITOR_DEFAULTTONEAREST = 2;

        // Resize tracking variables
        private bool _isResizing = false;
        private ResizeDirection _resizeDirection = ResizeDirection.None;
        private Point _lastMousePosition;
        private const int ResizeBorderThickness = 8;
        private const int TitleBarHeight = 32; // Height of the title bar

        private enum ResizeDirection
        {
            None,
            Left,
            Right,
            Top,
            Bottom,
            TopLeft,
            TopRight,
            BottomLeft,
            BottomRight
        }

        public MainWindow()
        {
            InitializeComponent();
            _outputDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Output");
            if (!Directory.Exists(_outputDir))
                Directory.CreateDirectory(_outputDir);

            // Initialize settings file path
            _settingsFilePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "DarkWebWebpageGenerator",
                "WindowSettings.txt"
            );

            // Set reasonable minimum sizes
            this.MinWidth = 400;
            this.MinHeight = 300;

            // Load and apply saved window settings
            LoadWindowSettings();

            // Subscribe to events
            this.StateChanged += MainWindow_StateChanged;
            this.LocationChanged += MainWindow_LocationChanged;
            this.SizeChanged += MainWindow_SizeChanged;
            this.Closing += MainWindow_Closing;
            
            // Add mouse event handlers for resize functionality
            this.MouseMove += MainWindow_MouseMove;
            this.MouseLeftButtonDown += MainWindow_MouseLeftButtonDown;
            this.MouseLeftButtonUp += MainWindow_MouseLeftButtonUp;
        }

        #region Window Settings Management (Embedded)

        /// <summary>
        /// Loads window settings and applies them to the window
        /// </summary>
        private void LoadWindowSettings()
        {
            _isInitializing = true;
            
            try
            {
                // Calculate default 80% screen size
                var screenWidth = SystemParameters.WorkArea.Width;
                var screenHeight = SystemParameters.WorkArea.Height;
                var defaultWidth = screenWidth * 0.8;
                var defaultHeight = screenHeight * 0.8;
                
                if (!File.Exists(_settingsFilePath))
                {
                    System.Diagnostics.Debug.WriteLine("Settings file does not exist, using 80% screen size defaults");
                    this.Width = defaultWidth;
                    this.Height = defaultHeight;
                    this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                    return;
                }

                var lines = File.ReadAllLines(_settingsFilePath);
                double left = double.NaN, top = double.NaN, width = defaultWidth, height = defaultHeight;
                bool isMaximized = false;
                
                foreach (var line in lines)
                {
                    var parts = line.Split('=');
                    if (parts.Length == 2)
                    {
                        var key = parts[0].Trim();
                        var value = parts[1].Trim();
                        
                        switch (key)
                        {
                            case "Left":
                                double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out left);
                                break;
                            case "Top":
                                double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out top);
                                break;
                            case "Width":
                                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var w))
                                    width = w;
                                break;
                            case "Height":
                                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var h))
                                    height = h;
                                break;
                            case "IsMaximized":
                                bool.TryParse(value, out isMaximized);
                                break;
                        }
                    }
                }

                // Validate settings
                if (ValidateWindowSettings(left, top, width, height))
                {
                    // Apply loaded settings
                    if (!double.IsNaN(left) && !double.IsNaN(top))
                    {
                        this.Left = left;
                        this.Top = top;
                    }
                    else
                    {
                        this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                    }
                    
                    this.Width = width;
                    this.Height = height;

                    if (isMaximized)
                    {
                        this.WindowState = WindowState.Maximized;
                    }

                    System.Diagnostics.Debug.WriteLine($"Applied saved settings - Left: {this.Left}, Top: {this.Top}, Width: {this.Width}, Height: {this.Height}, Maximized: {isMaximized}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Loaded settings were invalid, using 80% screen size defaults");
                    this.Width = defaultWidth;
                    this.Height = defaultHeight;
                    this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to load settings: {ex.Message}");
                // Fallback to 80% screen size instead of hardcoded values
                var screenWidth = SystemParameters.WorkArea.Width;
                var screenHeight = SystemParameters.WorkArea.Height;
                this.Width = screenWidth * 0.8;
                this.Height = screenHeight * 0.8;
                this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }
            finally
            {
                _isInitializing = false;
            }
        }

        /// <summary>
        /// Saves current window settings
        /// </summary>
        private void SaveWindowSettings()
        {
            if (_isInitializing) return;

            try
            {
                var directory = Path.GetDirectoryName(_settingsFilePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var isMaximized = (WindowState == WindowState.Maximized);
                double left = this.Left, top = this.Top, width = this.Width, height = this.Height;
                
                // Only save position and size if not maximized
                if (WindowState == WindowState.Normal)
                {
                    left = this.Left;
                    top = this.Top;
                    width = this.Width;
                    height = this.Height;
                }

                var lines = new[]
                {
                    $"Left={left.ToString(CultureInfo.InvariantCulture)}",
                    $"Top={top.ToString(CultureInfo.InvariantCulture)}",
                    $"Width={width.ToString(CultureInfo.InvariantCulture)}",
                    $"Height={height.ToString(CultureInfo.InvariantCulture)}",
                    $"IsMaximized={isMaximized}"
                };
                
                File.WriteAllLines(_settingsFilePath, lines);
                
                System.Diagnostics.Debug.WriteLine($"Saved settings - Left: {left}, Top: {top}, Width: {width}, Height: {height}, Maximized: {isMaximized}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to save window settings: {ex.Message}");
            }
        }

        /// <summary>
        /// Validates window settings
        /// </summary>
        private bool ValidateWindowSettings(double left, double top, double width, double height)
        {
            // If position is not set (NaN), consider it valid (will center window)
            if (double.IsNaN(left) || double.IsNaN(top))
            {
                return true;
            }

            // Check if window would be completely off-screen
            var screenWidth = SystemParameters.VirtualScreenWidth;
            var screenHeight = SystemParameters.VirtualScreenHeight;
            var screenLeft = SystemParameters.VirtualScreenLeft;
            var screenTop = SystemParameters.VirtualScreenTop;

            // Window is valid if at least part of it is visible on screen
            bool isVisible = left < screenLeft + screenWidth &&
                           left + width > screenLeft &&
                           top < screenTop + screenHeight &&
                           top + height > screenTop;

            // Also check for reasonable size constraints
            bool isSizeReasonable = width >= 400 && height >= 300 &&
                                  width <= screenWidth && height <= screenHeight;

            return isVisible && isSizeReasonable;
        }

        /// <summary>
        /// Handles window closing event to save settings
        /// </summary>
        private void MainWindow_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            SaveWindowSettings();
        }

        /// <summary>
        /// Handles location changes to save position
        /// </summary>
        private void MainWindow_LocationChanged(object sender, EventArgs e)
        {
            if (!_isInitializing && WindowState == WindowState.Normal)
            {
                StoreCurrentDimensions();
            }
        }

        /// <summary>
        /// Handles size changes to save dimensions
        /// </summary>
        private void MainWindow_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (!_isInitializing && WindowState == WindowState.Normal)
            {
                StoreCurrentDimensions();
            }
        }

        #endregion

        /// <summary>
        /// Stores the current window dimensions if in normal state
        /// </summary>
        private void StoreCurrentDimensions()
        {
            if (WindowState == WindowState.Normal && !_isInitializing)
            {
                _originalLeft = this.Left;
                _originalTop = this.Top;
                _originalWidth = this.Width;
                _originalHeight = this.Height;
                _hasStoredDimensions = true;
                
                System.Diagnostics.Debug.WriteLine($"Stored dimensions - Left: {_originalLeft}, Top: {_originalTop}, Width: {_originalWidth}, Height: {_originalHeight}");
            }
        }

        /// <summary>
        /// Restores the previously stored window dimensions
        /// </summary>
        private void RestoreStoredDimensions()
        {
            if (_hasStoredDimensions)
            {
                this.Left = _originalLeft;
                this.Top = _originalTop;
                this.Width = _originalWidth;
                this.Height = _originalHeight;
                
                System.Diagnostics.Debug.WriteLine($"Restored dimensions - Left: {this.Left}, Top: {this.Top}, Width: {this.Width}, Height: {this.Height}");
            }
        }

        /// <summary>
        /// Handles window state changes to properly handle maximized state for borderless window
        /// Simplified to not interfere with direct sizing
        /// </summary>
        private void MainWindow_StateChanged(object sender, EventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                // Remove border and add margin when maximized to preserve proper spacing
                MainBorder.BorderThickness = new Thickness(0);
                MainBorder.Margin = new Thickness(8); // Add margin to simulate border spacing
                
                // Update maximize button icon and tooltip
                MaximizeButton.Content = "\uE923"; // Restore icon  
                MaximizeButton.ToolTip = "Restore";
                
                // Get the window handle for proper maximize behavior
                var hwnd = new WindowInteropHelper(this).Handle;
                
                if (hwnd != IntPtr.Zero)
                {
                    // Get monitor info for the monitor containing this window
                    var monitor = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);
                    var monitorInfo = new MONITORINFO { cbSize = (uint)Marshal.SizeOf<MONITORINFO>() };
                    
                    if (GetMonitorInfo(monitor, ref monitorInfo))
                    {
                        var workArea = monitorInfo.rcWork;
                        
                        // Convert to WPF coordinates
                        var source = PresentationSource.FromVisual(this);
                        if (source?.CompositionTarget != null)
                        {
                            var transform = source.CompositionTarget.TransformFromDevice;
                            var corner1 = transform.Transform(new Point(workArea.Left, workArea.Top));
                            var corner2 = transform.Transform(new Point(workArea.Right, workArea.Bottom));

                            this.Left = corner1.X;
                            this.Top = corner1.Y;
                            this.Width = corner2.X - corner1.X;
                            this.Height = corner2.Y - corner1.Y;
                        }
                    }
                }
            }
            else
            {
                // Restore border and remove margin when not maximized
                MainBorder.BorderThickness = new Thickness(1);
                MainBorder.Margin = new Thickness(0);
                
                // Update maximize button icon and tooltip
                MaximizeButton.Content = "\uE922"; // Maximize icon
                MaximizeButton.ToolTip = "Maximize";
                
                // Don't automatically restore dimensions - let MaximizeButton_Click handle sizing
                System.Diagnostics.Debug.WriteLine("Window state changed to Normal - not auto-restoring dimensions");
            }
        }

        /// <summary>
        /// Gets the monitor bounds for a given point
        /// </summary>
        private RECT GetMonitorBounds(Point point)
        {
            var pt = new POINT { X = (int)point.X, Y = (int)point.Y };
            var monitor = MonitorFromPoint(pt, MONITOR_DEFAULTTONEAREST);
            var monitorInfo = new MONITORINFO { cbSize = (uint)Marshal.SizeOf<MONITORINFO>() };
            
            if (GetMonitorInfo(monitor, ref monitorInfo))
            {
                return monitorInfo.rcWork;
            }
            
            // Fallback to primary screen
            return new RECT 
            { 
                Left = 0, 
                Top = 0, 
                Right = (int)SystemParameters.PrimaryScreenWidth, 
                Bottom = (int)SystemParameters.PrimaryScreenHeight 
            };
        }

        #region Resize Functionality

        /// <summary>
        /// Handles mouse movement for resize cursor changes and resize operations
        /// </summary>
        private void MainWindow_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isResizing)
            {
                HandleResize(e);
                return;
            }

            // Only show resize cursors when not maximized
            if (WindowState != WindowState.Maximized)
            {
                var mousePosition = e.GetPosition(this);
                var direction = GetResizeDirection(mousePosition);
                SetResizeCursor(direction);
            }
            else
            {
                // Reset cursor when maximized
                SetResizeCursor(ResizeDirection.None);
            }
        }

        /// <summary>
        /// Handles mouse down for starting resize operations
        /// </summary>
        private void MainWindow_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            // Don't handle resize if we're already handling this event elsewhere
            if (e.Handled) return;
            
            var mousePosition = e.GetPosition(this);
            
            // Check if we're in a resize area and not maximized
            if (WindowState != WindowState.Maximized)
            {
                _resizeDirection = GetResizeDirection(mousePosition);
                if (_resizeDirection != ResizeDirection.None)
                {
                    _isResizing = true;
                    _lastMousePosition = PointToScreen(mousePosition);
                    this.CaptureMouse();
                    e.Handled = true;
                    return;
                }
            }
        }

        /// <summary>
        /// Handles mouse up for stopping resize operations
        /// Store dimensions after resize is complete
        /// </summary>
        private void MainWindow_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_isResizing)
            {
                _isResizing = false;
                _resizeDirection = ResizeDirection.None;
                this.ReleaseMouseCapture();
                
                // Store dimensions after resize is complete
                StoreCurrentDimensions();
                
                e.Handled = true;
            }
        }

        /// <summary>
        /// Determines the resize direction based on mouse position
        /// Enhanced to better handle title bar exclusion
        /// </summary>
        private ResizeDirection GetResizeDirection(Point mousePosition)
        {
            var threshold = ResizeBorderThickness;
            
            // Define edge areas
            bool isLeft = mousePosition.X <= threshold;
            bool isRight = mousePosition.X >= this.ActualWidth - threshold;
            bool isTop = mousePosition.Y <= threshold;
            bool isBottom = mousePosition.Y >= this.ActualHeight - threshold;
            
            // More restrictive title bar exclusion - exclude the entire title bar except for corners
            bool isInTitleBar = mousePosition.Y <= TitleBarHeight;
            bool isInTitleBarCorner = isInTitleBar && (isLeft || isRight) && isTop;
            
            // If we're in the title bar but not in a corner that allows top resize, return None
            if (isInTitleBar && !isInTitleBarCorner && !isTop)
            {
                return ResizeDirection.None;
            }
            
            // Corner resize detection (check corners first for priority)
            if (isTop && isLeft) return ResizeDirection.TopLeft;
            if (isTop && isRight) return ResizeDirection.TopRight;
            if (isBottom && isLeft) return ResizeDirection.BottomLeft;
            if (isBottom && isRight) return ResizeDirection.BottomRight;
            
            // Edge resize detection
            if (isLeft) return ResizeDirection.Left;
            if (isRight) return ResizeDirection.Right;
            if (isTop) return ResizeDirection.Top;
            if (isBottom) return ResizeDirection.Bottom;

            return ResizeDirection.None;
        }

        /// <summary>
        /// Sets the appropriate cursor based on resize direction
        /// </summary>
        private void SetResizeCursor(ResizeDirection direction)
        {
            IntPtr cursor = IntPtr.Zero;

            switch (direction)
            {
                case ResizeDirection.Left:
                case ResizeDirection.Right:
                    cursor = LoadCursor(IntPtr.Zero, IDC_SIZEWE);
                    break;
                case ResizeDirection.Top:
                case ResizeDirection.Bottom:
                    cursor = LoadCursor(IntPtr.Zero, IDC_SIZENS);
                    break;
                case ResizeDirection.TopLeft:
                case ResizeDirection.BottomRight:
                    cursor = LoadCursor(IntPtr.Zero, IDC_SIZENWSE);
                    break;
                case ResizeDirection.TopRight:
                case ResizeDirection.BottomLeft:
                    cursor = LoadCursor(IntPtr.Zero, IDC_SIZENESW);
                    break;
                default:
                    cursor = LoadCursor(IntPtr.Zero, IDC_ARROW);
                    break;
            }

            if (cursor != IntPtr.Zero)
            {
                SetCursor(cursor);
            }
        }

        /// <summary>
        /// Handles the actual resize operation
        /// Enhanced with debugging and improved logic
        /// </summary>
        private void HandleResize(MouseEventArgs e)
        {
            var currentMousePosition = PointToScreen(e.GetPosition(this));
            var deltaX = currentMousePosition.X - _lastMousePosition.X;
            var deltaY = currentMousePosition.Y - _lastMousePosition.Y;

            var newLeft = this.Left;
            var newTop = this.Top;
            var newWidth = this.Width;
            var newHeight = this.Height;

            // Debug output to see what's happening
            System.Diagnostics.Debug.WriteLine($"Resize Direction: {_resizeDirection}, DeltaX: {deltaX}, DeltaY: {deltaY}");

            switch (_resizeDirection)
            {
                case ResizeDirection.Left:
                    newLeft += deltaX;
                    newWidth -= deltaX;
                    break;
                case ResizeDirection.Right:
                    newWidth += deltaX;
                    break;
                case ResizeDirection.Top:
                    newTop += deltaY;
                    newHeight -= deltaY;
                    break;
                case ResizeDirection.Bottom:
                    newHeight += deltaY;
                    break;
                case ResizeDirection.TopLeft:
                    newLeft += deltaX;
                    newTop += deltaY;
                    newWidth -= deltaX;
                    newHeight -= deltaY;
                    break;
                case ResizeDirection.TopRight:
                    newTop += deltaY;
                    newWidth += deltaX;
                    newHeight -= deltaY;
                    break;
                case ResizeDirection.BottomLeft:
                    newLeft += deltaX;
                    newWidth -= deltaX;
                    newHeight += deltaY;
                    break;
                case ResizeDirection.BottomRight:
                    newWidth += deltaX;
                    newHeight += deltaY;
                    break;
            }

            // Debug the calculated values
            System.Diagnostics.Debug.WriteLine($"Calculated - Left: {newLeft}, Top: {newTop}, Width: {newWidth}, Height: {newHeight}");
            System.Diagnostics.Debug.WriteLine($"MinWidth: {this.MinWidth}, MinHeight: {this.MinHeight}");

            // Apply minimum size constraints (ensure we have reasonable minimums)
            double minWidth = Math.Max(this.MinWidth, 200);
            double minHeight = Math.Max(this.MinHeight, 100);
            
            if (newWidth >= minWidth && newHeight >= minHeight)
            {
                // Apply the changes
                this.Left = newLeft;
                this.Top = newTop;
                this.Width = newWidth;
                this.Height = newHeight;
                
                System.Diagnostics.Debug.WriteLine($"Applied - Left: {this.Left}, Top: {this.Top}, Width: {this.Width}, Height: {this.Height}");
                
                // Update last mouse position only if resize was successful
                _lastMousePosition = currentMousePosition;
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"Resize blocked by constraints - NewWidth: {newWidth}, NewHeight: {newHeight}");
            }
        }

        #endregion

        #region Window Control Event Handlers

        /// <summary>
        /// Handles dragging the window when the title bar is clicked and dragged
        /// Also handles restoring from maximized state when dragging
        /// Fixed to properly handle window dragging and restore to 80% screen size
        /// </summary>
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                // Check for double-click to toggle maximize/restore
                if (e.ClickCount == 2)
                {
                    MaximizeButton_Click(sender, e);
                    e.Handled = true;
                    return;
                }
                
                // Mark this event as handled to prevent resize logic from interfering
                e.Handled = true;
                
                try
                {
                    if (WindowState == WindowState.Maximized)
                    {
                        // Store the mouse position before any changes
                        var mousePosition = PointToScreen(e.GetPosition(this));
                        var titleBarClickPosition = e.GetPosition(sender as FrameworkElement);
                        var titleBarWidth = (sender as FrameworkElement).ActualWidth;
                        var relativePosition = titleBarClickPosition.X / titleBarWidth;
                        
                        // Get the current monitor bounds for 80% sizing
                        var hwnd = new WindowInteropHelper(this).Handle;
                        var monitor = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);
                        var monitorInfo = new MONITORINFO { cbSize = (uint)Marshal.SizeOf<MONITORINFO>() };
                        
                        if (GetMonitorInfo(monitor, ref monitorInfo))
                        {
                            var workArea = monitorInfo.rcWork;
                            
                            // Convert to WPF coordinates
                            var source = PresentationSource.FromVisual(this);
                            if (source?.CompositionTarget != null)
                            {
                                var transform = source.CompositionTarget.TransformFromDevice;
                                var topLeft = transform.Transform(new Point(workArea.Left, workArea.Top));
                                var bottomRight = transform.Transform(new Point(workArea.Right, workArea.Bottom));
                                
                                // Calculate 80% of screen size
                                var screenWidth = bottomRight.X - topLeft.X;
                                var screenHeight = bottomRight.Y - topLeft.Y;
                                var targetWidth = screenWidth * 0.8;
                                var targetHeight = screenHeight * 0.8;
                                
                                // Position the window so the mouse stays at the same relative position
                                var newLeft = mousePosition.X - (targetWidth * relativePosition);
                                var newTop = mousePosition.Y - titleBarClickPosition.Y;
                                
                                // Make sure the window doesn't go off the current monitor
                                newLeft = Math.Max(topLeft.X, Math.Min(newLeft, bottomRight.X - targetWidth));
                                newTop = Math.Max(topLeft.Y, Math.Min(newTop, bottomRight.Y - targetHeight));
                                
                                // Store these as the "original" dimensions
                                _originalLeft = newLeft;
                                _originalTop = newTop;
                                _originalWidth = targetWidth;
                                _originalHeight = targetHeight;
                                _hasStoredDimensions = true;
                                
                                System.Diagnostics.Debug.WriteLine($"Drag restore to 80% - Width: {targetWidth}, Height: {targetHeight}, Left: {newLeft}, Top: {newTop}");
                            }
                        }
                        
                        // Restore the window to normal state (this will trigger RestoreStoredDimensions)
                        WindowState = WindowState.Normal;
                    }
                    
                    // Always call DragMove() for both maximized restore and normal drag
                    this.DragMove();
                    
                    // Store position after dragging if in normal state
                    if (WindowState == WindowState.Normal)
                    {
                        StoreCurrentDimensions();
                    }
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
        /// Simplified to directly set 80% dimensions without complex state management
        /// </summary>
        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                // Get the current monitor bounds
                var hwnd = new WindowInteropHelper(this).Handle;
                var monitor = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);
                var monitorInfo = new MONITORINFO { cbSize = (uint)Marshal.SizeOf<MONITORINFO>() };
                
                if (GetMonitorInfo(monitor, ref monitorInfo))
                {
                    var workArea = monitorInfo.rcWork;
                    
                    // Convert to WPF coordinates
                    var source = PresentationSource.FromVisual(this);
                    if (source?.CompositionTarget != null)
                    {
                        var transform = source.CompositionTarget.TransformFromDevice;
                        var topLeft = transform.Transform(new Point(workArea.Left, workArea.Top));
                        var bottomRight = transform.Transform(new Point(workArea.Right, workArea.Bottom));
                        
                        // Calculate 80% of screen size
                        var screenWidth = bottomRight.X - topLeft.X;
                        var screenHeight = bottomRight.Y - topLeft.Y;
                        var targetWidth = screenWidth * 0.8;
                        var targetHeight = screenHeight * 0.8;
                        
                        // Center the window on the screen
                        var targetLeft = topLeft.X + (screenWidth - targetWidth) / 2;
                        var targetTop = topLeft.Y + (screenHeight - targetHeight) / 2;
                        
                        System.Diagnostics.Debug.WriteLine($"Restoring to 80% - Width: {targetWidth}, Height: {targetHeight}, Left: {targetLeft}, Top: {targetTop}");
                        
                        // Set to normal state first
                        WindowState = WindowState.Normal;
                        
                        // Then directly set the size and position
                        this.Left = targetLeft;
                        this.Top = targetTop;
                        this.Width = targetWidth;
                        this.Height = targetHeight;
                        
                        // Store these dimensions for future use
                        _originalLeft = targetLeft;
                        _originalTop = targetTop;
                        _originalWidth = targetWidth;
                        _originalHeight = targetHeight;
                        _hasStoredDimensions = true;
                    }
                }
                else
                {
                    // Fallback if GetMonitorInfo fails
                    WindowState = WindowState.Normal;
                    var screenWidth = SystemParameters.WorkArea.Width;
                    var screenHeight = SystemParameters.WorkArea.Height;
                    this.Width = screenWidth * 0.8;
                    this.Height = screenHeight * 0.8;
                    this.Left = (screenWidth - this.Width) / 2 + SystemParameters.WorkArea.Left;
                    this.Top = (screenHeight - this.Height) / 2 + SystemParameters.WorkArea.Top;
                }
            }
            else
            {
                // Store current dimensions before maximizing
                StoreCurrentDimensions();
                WindowState = WindowState.Maximized;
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

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            
            // Hook into the window messages for more reliable resize handling
            var hwndSource = PresentationSource.FromVisual(this) as HwndSource;
            hwndSource?.AddHook(WndProc);
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            const int WM_NCHITTEST = 0x0084;
            const int HTLEFT = 10;
            const int HTRIGHT = 11;
            const int HTTOP = 12;
            const int HTTOPLEFT = 13;
            const int HTTOPRIGHT = 14;
            const int HTBOTTOM = 15;
            const int HTBOTTOMLEFT = 16;
            const int HTBOTTOMRIGHT = 17;

            if (msg == WM_NCHITTEST && WindowState != WindowState.Maximized)
            {
                var point = new Point(lParam.ToInt32() & 0xFFFF, lParam.ToInt32() >> 16);
                point = PointFromScreen(point);
                
                var direction = GetResizeDirection(point);
                
                switch (direction)
                {
                    case ResizeDirection.Left: handled = true; return new IntPtr(HTLEFT);
                    case ResizeDirection.Right: handled = true; return new IntPtr(HTRIGHT);
                    case ResizeDirection.Top: handled = true; return new IntPtr(HTTOP);
                    case ResizeDirection.Bottom: handled = true; return new IntPtr(HTBOTTOM);
                    case ResizeDirection.TopLeft: handled = true; return new IntPtr(HTTOPLEFT);
                    case ResizeDirection.TopRight: handled = true; return new IntPtr(HTTOPRIGHT);
                    case ResizeDirection.BottomLeft: handled = true; return new IntPtr(HTBOTTOMLEFT);
                    case ResizeDirection.BottomRight: handled = true; return new IntPtr(HTBOTTOMRIGHT);
                }
            }
            
            return IntPtr.Zero;
        }
    }
}