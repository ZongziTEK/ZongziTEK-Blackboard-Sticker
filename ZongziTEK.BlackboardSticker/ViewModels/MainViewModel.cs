using System;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using ZongziTEK.BlackboardSticker.Models;
using ZongziTEK.BlackboardSticker.Services;

namespace ZongziTEK.BlackboardSticker.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public Settings Settings { get; }
        public TimetableViewModel Timetable { get; }

        [ObservableProperty]
        private string _currentTime;

        public MainViewModel(SettingsService settingsService, TimetableViewModel timetable)
        {
            Settings = settingsService.Settings;
            Timetable = timetable;

            var clockTimer = new DispatcherTimer()
            {
                Interval = TimeSpan.FromMilliseconds(1000 - DateTime.Now.Millisecond)
            };
            clockTimer.Tick += (sender, e) =>
            {
                var now = DateTime.Now;
                CurrentTime = now.ToString("HH:mm:ss");
                clockTimer.Interval = TimeSpan.FromMilliseconds(1000 - DateTime.Now.Millisecond);
            };
            clockTimer.Start();
        }
    }
}
