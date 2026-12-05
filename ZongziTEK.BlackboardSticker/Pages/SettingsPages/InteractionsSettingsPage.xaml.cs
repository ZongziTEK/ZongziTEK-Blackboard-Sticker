using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using ZongziTEK.BlackboardSticker.Models;
using ZongziTEK.BlackboardSticker.Services;

namespace ZongziTEK.BlackboardSticker.Pages.SettingsPages
{
    /// <summary>
    /// InteractionsSettingsPage.xaml 的交互逻辑
    /// </summary>
    public partial class InteractionsSettingsPage : Page
    {
        private SettingsService SettingsService { get; } = App.GetService<SettingsService>();
        private ServiceManager ServiceManager { get; } = App.GetService<ServiceManager>();
        private ClassIslandConnectorService ClassIslandConnectorService { get; } = App.GetService<ClassIslandConnectorService>();
        public Interactions InteractionsSettings { get; set; }

        public InteractionsSettingsPage()
        {
            InitializeComponent();

            InteractionsSettings = SettingsService.Settings.Interactions;
            InteractionsSettings.PropertyChanged += InteractionsSettings_PropertyChanged;

            DataContext = this;
        }

        private void InteractionsSettings_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Interactions.IsClassIslandConnectorEnabled))
            {
                if (InteractionsSettings.IsClassIslandConnectorEnabled)
                {
                    ServiceManager.RegisterService(ClassIslandConnectorService);
                }
                else
                {
                    ServiceManager.RemoveService<ClassIslandConnectorService>();
                }
            }

            SettingsService.Save();
        }

        private void InteractionsSettingsPage_OnUnloaded(object sender, RoutedEventArgs e)
        {
            InteractionsSettings.PropertyChanged -= InteractionsSettings_PropertyChanged;
        }
    }
}
