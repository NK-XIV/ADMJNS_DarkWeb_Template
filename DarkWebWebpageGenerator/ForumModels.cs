using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace DarkWebWebpageGenerator
{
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