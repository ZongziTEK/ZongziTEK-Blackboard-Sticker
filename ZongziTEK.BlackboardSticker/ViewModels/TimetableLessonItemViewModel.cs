using CommunityToolkit.Mvvm.ComponentModel;
using System;
using ZongziTEK.BlackboardSticker.Models;

namespace ZongziTEK.BlackboardSticker.ViewModels
{
    public partial class TimetableLessonItemViewModel : ObservableObject
    {
        public string Subject { get; }
        public string StartTimeText { get; }
        public bool IsSplitBelow { get; }

        [ObservableProperty]
        private string _timeText;

        [ObservableProperty]
        private bool _isActive;

        public TimetableLessonItemViewModel(Lesson lesson)
        {
            Subject = lesson.Subject;
            StartTimeText = lesson.StartTime.ToString(@"hh\:mm");
            TimeText = StartTimeText;
            IsSplitBelow = lesson.IsSplitBelow;
        }
    }
}
