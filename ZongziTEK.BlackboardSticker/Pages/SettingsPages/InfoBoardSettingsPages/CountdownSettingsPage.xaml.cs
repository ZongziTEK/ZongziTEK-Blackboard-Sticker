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

namespace ZongziTEK.BlackboardSticker.Pages.SettingsPages.InfoBoardSettingsPages
{
    /// <summary>
    /// CountdownSettingsPage.xaml 的交互逻辑
    /// </summary>
    public partial class CountdownSettingsPage : Page
    {
        private SettingsService SettingsService { get; } = App.GetService<SettingsService>();
        public CountdownSettingsPage()
        {
            InitializeComponent();

            DataContext = SettingsService.Settings.InfoBoard;
        }

        private void TextBoxName_TextChanged(object sender, RoutedEventArgs e)
        {
            SettingsService.Save();
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            SettingsService.Save();
        }

        private void SliderWarnThreshold_ValueChanged(object sender, RoutedEventArgs e)
        {
            SettingsService.Save();
        }
    }
}
