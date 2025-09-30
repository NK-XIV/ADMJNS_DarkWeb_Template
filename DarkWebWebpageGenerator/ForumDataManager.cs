using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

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
}