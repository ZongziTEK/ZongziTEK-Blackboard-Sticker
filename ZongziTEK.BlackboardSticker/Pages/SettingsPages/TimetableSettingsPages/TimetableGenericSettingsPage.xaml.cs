using ZongziTEK.BlackboardSticker.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ZongziTEK.BlackboardSticker.Pages.SettingsPages.TimetableSettingsPages
{
    /// <summary>
    /// TimetableGenericSettingsPage.xaml 的交互逻辑
    /// </summary>
    public partial class TimetableGenericSettingsPage : Page
    {
        private SettingsService SettingsService { get; } = App.GetService<SettingsService>();
        private TimetableService TimetableService { get; } = App.GetService<TimetableService>();
        public TimetableGenericSettingsPage()
        {
            InitializeComponent();

            DataContext = SettingsService.Settings.TimetableSettings;
        }

        private void ToggleSwitchUseTimetable_Toggled(object sender, RoutedEventArgs e)
        {
            SettingsService.Save();

            TimetableService.Refresh();
        }

        private void ToggleSwitchIsTimetableNotificationEnabled_Toggled(object sender, RoutedEventArgs e)
        {
            SettingsService.Save();
        }

        private void SliderBeginNotificationTime_ValueChanged(object sender, RoutedEventArgs e)
        {
            SettingsService.Save();
        }

        private void SliderOverNotificationTime_ValueChanged(object sender, RoutedEventArgs e)
        {
            SettingsService.Save();
        }

        private void SliderFontSize_ValueChanged(object sender, RoutedEventArgs e)
        {
            SettingsService.Save();

            TimetableService.Refresh();
        }

        private void SliderTimeOffset_ValueChanged(object sender, RoutedEventArgs e)
        {
            SettingsService.Save();
        }

        private void ToggleSwitchIsClickToHideNotificationEnabled_Toggled(object sender, RoutedEventArgs e)
        {
            SettingsService.Save();
        }
    }
}
