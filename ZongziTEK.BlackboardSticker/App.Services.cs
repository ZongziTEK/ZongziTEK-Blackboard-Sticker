using Microsoft.Extensions.DependencyInjection;
using ZongziTEK.BlackboardSticker.Services;
using ZongziTEK.BlackboardSticker.ViewModels;

namespace ZongziTEK.BlackboardSticker
{
    public partial class App
    {
        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<SettingsService>();
            services.AddSingleton<TimetableService>();
            services.AddSingleton<TimetableNotificationService>();
            services.AddSingleton<TimetableSchedulerService>();
            services.AddSingleton<ClassIslandConnectorService>();
            services.AddSingleton<AutoHideSeewoServiceAssistantService>();
            services.AddSingleton<ServiceManager>();
            services.AddSingleton<TimetableViewModel>();
            services.AddTransient<MainViewModel>();
            services.AddSingleton<MainWindow>();
        }
    }
}
