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
            services.AddSingleton<ServiceManager>();
            services.AddTransient<MainViewModel>();
            services.AddSingleton<MainWindow>();
        }
    }
}
