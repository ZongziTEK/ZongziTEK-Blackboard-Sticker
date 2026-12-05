using Microsoft.Extensions.DependencyInjection;
using Sentry;
using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows;
using ZongziTEK.BlackboardSticker.Helpers;
using ZongziTEK.BlackboardSticker.Services;
using MessageBox = iNKORE.UI.WPF.Modern.Controls.MessageBox;

namespace ZongziTEK.BlackboardSticker
{
    /// <summary>
    /// App.xaml 的交互逻辑
    /// </summary>
    public partial class App : Application
    {
        Mutex mutex;
        private ServiceProvider _serviceProvider;

        public static IServiceProvider Services =>
            ((App)Current)._serviceProvider
            ?? throw new InvalidOperationException("服务容器尚未初始化。");

        public static T GetService<T>() where T : notnull =>
            Services.GetRequiredService<T>();

        public static T TryGetService<T>()
        {
            var services = ((App)Current)._serviceProvider;
            return services == null ? default : services.GetService<T>();
        }

        public App()
        {
            ConsoleHelper.WriteZongziTEK();

            SentrySdk.Init(o =>
            {
                // Tells which project in Sentry to send events to:
                o.Dsn = "https://be9e01f3b4459566b40b8bbc1ce7f8be@o4508149744140288.ingest.de.sentry.io/4508149746040912";
                // When configuring for the first time, to see what the SDK is doing:
                o.Debug = true;
                // Set TracesSampleRate to 1.0 to capture 100% of transactions for tracing.
                // We recommend adjusting this value in production.
                o.TracesSampleRate = 1.0;
            });
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            bool ret;
            mutex = new(true, "ZongziTEK_Blackboard_Sticker", out ret);

            if (!ret && !e.Args.Contains("-m"))
            {
                MessageBox.Show("已有一个黑板贴正在运行", "ZongziTEK 黑板贴", MessageBoxButton.OK, MessageBoxImage.Warning);
                Shutdown();
                return;
            }

            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();

            GetService<SettingsService>().Load();
            GetService<TimetableService>().Load();
            GetService<AutoHideSeewoServiceAssistantService>();

            var mainWindow = GetService<MainWindow>();
            MainWindow = mainWindow;
            mainWindow.Show();

            GetService<TimetableSchedulerService>().UpdateRunningState();

            if (GetService<SettingsService>().Settings.Interactions.IsClassIslandConnectorEnabled)
            {
                GetService<ServiceManager>().RegisterService(
                    GetService<ClassIslandConnectorService>());
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                TryGetService<ServiceManager>()?.RemoveAllServicesAsync().GetAwaiter().GetResult();
            }
            finally
            {
                try
                {
                    TryGetService<SettingsService>()?.Save();
                }
                finally
                {
                    _serviceProvider?.Dispose();
                }
            }

            base.OnExit(e);
        }

        private void Application_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            try
            {
                e.Handled = true;
                SentrySdk.CaptureException(e.Exception);
                LogHelper.WriteLogToFile(e.Exception.Message, LogHelper.LogType.Error);
            }
            catch
            {
                Process.Start(System.Windows.Forms.Application.ExecutablePath, "-m");
                Shutdown();
            }
        }
    }
}
