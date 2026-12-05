using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using ZongziTEK.BlackboardSticker.Models;
using ZongziTEK.BlackboardSticker.Services;

namespace ZongziTEK.BlackboardSticker.ViewModels
{
    public partial class TimetableViewModel : ObservableObject
    {
        private readonly SettingsService _settingsService;
        private readonly TimetableService _timetableService;
        private readonly TimetableSchedulerService _timetableScheduler;

        public ObservableCollection<TimetableLessonItemViewModel> Lessons { get; } = new();

        [ObservableProperty]
        private bool _isStructuredMode;

        [ObservableProperty]
        private bool _isCurriculumMode;

        [ObservableProperty]
        private bool _hasNoLessons;

        [ObservableProperty]
        private string _curriculumText = "";

        [ObservableProperty]
        private double _scale = 1;

        [ObservableProperty]
        private bool _isDaySelectionEnabled;

        [ObservableProperty]
        private bool _isAutoScrollEnabled = true;

        [ObservableProperty]
        private bool _isCurriculumEditing;

        [ObservableProperty]
        private int _currentLessonIndex = -1;

        public Curriculums Curriculums => _timetableService.Curriculums;

        public bool IsMondaySelected => _timetableService.SelectedDayIndex == 1;
        public bool IsTuesdaySelected => _timetableService.SelectedDayIndex == 2;
        public bool IsWednesdaySelected => _timetableService.SelectedDayIndex == 3;
        public bool IsThursdaySelected => _timetableService.SelectedDayIndex == 4;
        public bool IsFridaySelected => _timetableService.SelectedDayIndex == 5;
        public bool IsSaturdaySelected => _timetableService.SelectedDayIndex == 6;
        public bool IsSundaySelected => _timetableService.SelectedDayIndex == 0;
        public bool IsTempSelected => _timetableService.SelectedDayIndex == 7;

        public TimetableViewModel(
            SettingsService settingsService,
            TimetableService timetableService,
            TimetableSchedulerService timetableScheduler)
        {
            _settingsService = settingsService;
            _timetableService = timetableService;
            _timetableScheduler = timetableScheduler;

            _timetableService.TimetableChanged += TimetableService_TimetableChanged;
            _timetableScheduler.StateChanged += TimetableScheduler_StateChanged;

            Refresh();
        }

        [RelayCommand]
        private void SelectDay(string dayIndex)
        {
            if (int.TryParse(dayIndex, out int index))
            {
                _timetableService.SelectDay(index);
            }
        }

        [RelayCommand]
        private void BeginCurriculumEditing()
        {
            IsCurriculumEditing = true;
        }

        [RelayCommand]
        private void SaveCurriculum()
        {
            if (_timetableService.SaveCurriculums(Curriculums))
            {
                IsCurriculumEditing = false;
            }
        }

        private void TimetableService_TimetableChanged(object sender, EventArgs e)
        {
            Refresh();
        }

        private void TimetableScheduler_StateChanged(
            object sender,
            TimetableScheduleStateChangedEventArgs e)
        {
            TimetableScheduleState state = e.State;
            int highlightIndex = state.HighlightIndex;

            for (int i = 0; i < Lessons.Count; i++)
            {
                TimetableLessonItemViewModel lesson = Lessons[i];
                bool isActive = i == highlightIndex;

                lesson.IsActive = isActive;
                if (isActive && state.IsInClass)
                {
                    TimeSpan timeLeft = state.TimeLeft;
                    lesson.TimeText = timeLeft.Hours == 0
                        ? timeLeft.ToString(@"mm\:ss")
                        : timeLeft.ToString(@"hh\:mm\:ss");
                }
                else
                {
                    lesson.TimeText = lesson.StartTimeText;
                }
            }

            CurrentLessonIndex = state.LessonIndex;
        }

        public void RefreshTimetable()
        {
            Refresh();
        }

        private void Refresh()
        {
            IsStructuredMode = _timetableService.IsStructuredMode;
            IsCurriculumMode = !IsStructuredMode;
            IsDaySelectionEnabled = _timetableService.IsDaySelectionEnabled;
            CurriculumText = _timetableService.CurrentCurriculumText;
            IsAutoScrollEnabled = IsStructuredMode;
            OnPropertyChanged(nameof(Curriculums));

            double scale =
                (0.5 / 16) * _settingsService.Settings.TimetableSettings.FontSize +
                (1 - (0.5 / 16) * 24);
            if (scale < 0.5) scale = 0.5;
            else if (scale > 1.6) scale = 1.6;
            Scale = scale;

            Lessons.Clear();
            foreach (Lesson lesson in _timetableService.CurrentLessons)
            {
                Lessons.Add(new TimetableLessonItemViewModel(lesson));
            }

            HasNoLessons = IsStructuredMode
                ? Lessons.Count == 0
                : string.IsNullOrWhiteSpace(CurriculumText);

            OnPropertyChanged(nameof(IsMondaySelected));
            OnPropertyChanged(nameof(IsTuesdaySelected));
            OnPropertyChanged(nameof(IsWednesdaySelected));
            OnPropertyChanged(nameof(IsThursdaySelected));
            OnPropertyChanged(nameof(IsFridaySelected));
            OnPropertyChanged(nameof(IsSaturdaySelected));
            OnPropertyChanged(nameof(IsSundaySelected));
            OnPropertyChanged(nameof(IsTempSelected));
        }
    }
}
