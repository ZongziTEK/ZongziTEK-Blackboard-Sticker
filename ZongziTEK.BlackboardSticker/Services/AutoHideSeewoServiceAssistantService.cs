using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Threading;
using ZongziTEK.BlackboardSticker.Models;

namespace ZongziTEK.BlackboardSticker.Services
{
    public sealed class AutoHideSeewoServiceAssistantService : IDisposable
    {
        private const int SwMinimize = 6;
        private const int DesktopHorizontalResolution = 118;
        private const int DesktopVerticalResolution = 117;

        private readonly SettingsService _settingsService;
        private readonly DispatcherTimer _timer;

        public bool IsSeewoServiceAssistantHidden { get; private set; }

        public AutoHideSeewoServiceAssistantService(SettingsService settingsService)
        {
            _settingsService = settingsService;

            _timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += Timer_Tick;

            _settingsService.Settings.Automation.PropertyChanged += Automation_PropertyChanged;
            ApplySettings();
        }

        private void Automation_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Automation.IsAutoHideHugoAssistantEnabled))
            {
                ApplySettings();
            }
        }

        private void ApplySettings()
        {
            if (_settingsService.Settings.Automation.IsAutoHideHugoAssistantEnabled &&
                !IsSeewoServiceAssistantHidden)
            {
                _timer.Start();
            }
            else
            {
                _timer.Stop();
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (MinimizeSeewoServiceAssistant())
            {
                _timer.Stop();
                IsSeewoServiceAssistantHidden = true;
            }
        }

        private static bool MinimizeSeewoServiceAssistant()
        {
            double screenWidth = GetScreenResolution().Width;

            foreach (var process in Process.GetProcessesByName("SeewoServiceAssistant"))
            {
                IntPtr windowHandle = FindWindow("Chrome_WidgetWin_0", "希沃管家");

                if (windowHandle != IntPtr.Zero &&
                    GetWindowRect(windowHandle, out Rect rect))
                {
                    int windowWidth = rect.Right - rect.Left;

                    if (windowWidth < screenWidth / 3)
                    {
                        ShowWindow(windowHandle, SwMinimize);
                        return true;
                    }
                }
            }

            return false;
        }

        private static System.Windows.Size GetScreenResolution()
        {
            IntPtr hdc = GetDC(IntPtr.Zero);
            int width = GetDeviceCaps(hdc, DesktopHorizontalResolution);
            int height = GetDeviceCaps(hdc, DesktopVerticalResolution);
            return new System.Windows.Size(width, height);
        }

        public void Dispose()
        {
            _settingsService.Settings.Automation.PropertyChanged -= Automation_PropertyChanged;
            _timer.Stop();
            _timer.Tick -= Timer_Tick;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GetWindowRect(IntPtr hWnd, out Rect lpRect);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr hwnd);

        [DllImport("gdi32.dll")]
        private static extern int GetDeviceCaps(IntPtr hdc, int nIndex);

        [StructLayout(LayoutKind.Sequential)]
        private struct Rect
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }
    }
}
