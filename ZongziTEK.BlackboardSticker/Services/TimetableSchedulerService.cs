using System;
using System.Collections.Generic;
using System.Windows.Threading;
using ZongziTEK.BlackboardSticker.Models;

namespace ZongziTEK.BlackboardSticker.Services
{
    public sealed class TimetableSchedulerService : IDisposable
    {
        private readonly SettingsService _settingsService;
        private readonly TimetableService _timetableService;
        private readonly DispatcherTimer _timer;

        private bool _isRunning;
        private int _lessonIndex = -1;
        private bool _isInClass;
        private DayOfWeek _lastDay = DateTime.Today.DayOfWeek;

        public TimetableScheduleState State { get; private set; } = new();

        public bool IsRunning => _isRunning;

        public event EventHandler<TimetableScheduleStateChangedEventArgs> StateChanged;
        public event EventHandler<TimetableLessonEventArgs> LessonStarting;
        public event EventHandler<TimetableLessonEventArgs> LessonEnded;
        public event EventHandler<TimetableLessonEventArgs> LastLessonEnded;

        public TimetableSchedulerService(
            SettingsService settingsService,
            TimetableService timetableService)
        {
            _settingsService = settingsService;
            _timetableService = timetableService;

            _timer = new DispatcherTimer();
            _timer.Tick += Timer_Tick;
            _timetableService.TimetableChanged += TimetableService_TimetableChanged;
        }

        public void Start()
        {
            if (_isRunning) return;

            _isRunning = true;
            ResetState();
            _timer.Interval = TimeSpan.FromMilliseconds(1000);
            _timer.Start();
        }

        public void Stop()
        {
            _isRunning = false;
            _timer.Stop();
        }

        private void TimetableService_TimetableChanged(object sender, EventArgs e)
        {
            ResetState();
        }

        private void ResetState()
        {
            _lessonIndex = -1;
            _isInClass = false;
            _lastDay = DateTime.Today.DayOfWeek;
            State = new TimetableScheduleState();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (!_isRunning) return;

            _timer.Stop();

            try
            {
                if (_lastDay != DateTime.Now.DayOfWeek)
                {
                    _lastDay = DateTime.Now.DayOfWeek;
                    _timetableService.SelectDay((int)DateTime.Now.DayOfWeek);
                }

                IReadOnlyList<Lesson> lessons = _timetableService.CurrentLessons;
                TimeSpan currentTime = new TimeSpan(
                    DateTime.Now.TimeOfDay.Hours,
                    DateTime.Now.TimeOfDay.Minutes,
                    DateTime.Now.TimeOfDay.Seconds) +
                    TimeSpan.FromSeconds(_settingsService.Settings.TimetableSettings.TimeOffset);

                int lessonIndex = -1;
                bool isInClass = false;

                if (lessons != null && lessons.Count != 0)
                {
                    for (int i = 0; i < lessons.Count; i++)
                    {
                        Lesson lesson = lessons[i];

                        if (currentTime >= lesson.StartTime)
                        {
                            if (i + 1 < lessons.Count)
                            {
                                if (currentTime < lessons[i + 1].StartTime)
                                {
                                    lessonIndex = i;
                                    isInClass = currentTime < lesson.EndTime;
                                    break;
                                }
                            }
                            else
                            {
                                lessonIndex = lessons.Count - 1;
                                isInClass = currentTime < lesson.EndTime;
                                break;
                            }
                        }
                        else if (i == 0)
                        {
                            lessonIndex = -1;
                            isInClass = false;
                            break;
                        }
                    }
                }

                _lessonIndex = lessonIndex;
                _isInClass = isInClass;

                if (lessons != null && lessons.Count != 0)
                {
                    RaiseLessonEvents(lessons, currentTime);
                }

                int lessonToHighlightIndex = -1;
                if (_isInClass)
                {
                    lessonToHighlightIndex = _lessonIndex;
                }
                else if (lessons != null && _lessonIndex + 1 < lessons.Count)
                {
                    lessonToHighlightIndex = _lessonIndex + 1;
                }

                TimeSpan timeLeft = lessonToHighlightIndex >= 0
                    ? lessons[lessonToHighlightIndex].EndTime - currentTime
                    : TimeSpan.Zero;

                State = new TimetableScheduleState(
                    _lessonIndex,
                    _isInClass,
                    lessonToHighlightIndex,
                    timeLeft);

                StateChanged?.Invoke(
                    this,
                    new TimetableScheduleStateChangedEventArgs(State));
            }
            finally
            {
                if (_isRunning)
                {
                    _timer.Interval = TimeSpan.FromMilliseconds(1010 - DateTime.Now.Millisecond);
                    _timer.Start();
                }
            }
        }

        private void RaiseLessonEvents(IReadOnlyList<Lesson> lessons, TimeSpan currentTime)
        {
            if (_lessonIndex != -1 && currentTime == lessons[_lessonIndex].EndTime)
            {
                if (_lessonIndex + 1 < lessons.Count)
                {
                    LessonEnded?.Invoke(
                        this,
                        new TimetableLessonEventArgs(
                            lessons[_lessonIndex],
                            lessons[_lessonIndex + 1]));
                }
                else
                {
                    LastLessonEnded?.Invoke(
                        this,
                        new TimetableLessonEventArgs(lessons[_lessonIndex]));
                }
            }

            if (_lessonIndex + 1 < lessons.Count &&
                !_isInClass &&
                currentTime == lessons[_lessonIndex + 1].StartTime -
                    TimeSpan.FromSeconds(_settingsService.Settings.TimetableSettings.BeginNotificationTime))
            {
                LessonStarting?.Invoke(
                    this,
                    new TimetableLessonEventArgs(lessons[_lessonIndex + 1]));
            }
        }

        public void Dispose()
        {
            Stop();
            _timer.Tick -= Timer_Tick;
            _timetableService.TimetableChanged -= TimetableService_TimetableChanged;
        }
    }

    public sealed class TimetableScheduleState
    {
        public int LessonIndex { get; }
        public bool IsInClass { get; }
        public int HighlightIndex { get; }
        public TimeSpan TimeLeft { get; }

        public TimetableScheduleState()
        {
            LessonIndex = -1;
            HighlightIndex = -1;
        }

        public TimetableScheduleState(
            int lessonIndex,
            bool isInClass,
            int highlightIndex,
            TimeSpan timeLeft)
        {
            LessonIndex = lessonIndex;
            IsInClass = isInClass;
            HighlightIndex = highlightIndex;
            TimeLeft = timeLeft;
        }
    }

    public sealed class TimetableScheduleStateChangedEventArgs : EventArgs
    {
        public TimetableScheduleState State { get; }

        public TimetableScheduleStateChangedEventArgs(TimetableScheduleState state)
        {
            State = state;
        }
    }

    public sealed class TimetableLessonEventArgs : EventArgs
    {
        public Lesson Lesson { get; }
        public Lesson NextLesson { get; }

        public TimetableLessonEventArgs(Lesson lesson, Lesson nextLesson = null)
        {
            Lesson = lesson;
            NextLesson = nextLesson;
        }
    }
}
