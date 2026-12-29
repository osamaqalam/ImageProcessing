using ImageProcessing.App.Services.Imaging;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;
using ImageProcessing.App.ViewModels;
using ImageProcessing.App.ViewModels.Flowchart;
using ImageProcessing.App.Services;
using ImageProcessing.App.ViewModels.Flowchart.Abstractions;

namespace ImageProcessing.App
{
    public partial class App : Application
    {
        public App()
        {
            Services = ConfigureServices();
        }

        public IServiceProvider Services { get; }

        private static IServiceProvider ConfigureServices()
        {
            var services = new ServiceCollection();

            // Register the service
            services.AddSingleton<IImageService, ImageService>();
            services.AddSingleton<IDialogService, DialogService>();
            services.AddSingleton<IFlowchartSerializationService, FlowchartSerializationService>();

            // Register ViewModels
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<InsertNodeDialogViewModel>();
            services.AddTransient<IFlowchartNode, FlowchartNodeViewModel>();
            services.AddTransient<BinarizeNodeViewModel>(sp =>
                new BinarizeNodeViewModel(
                    sp.GetRequiredService<IImageService>(),
                    sp.GetRequiredService<MainViewModel>().OutputImages
                )
            );
            services.AddTransient<LoadImageNodeViewModel>();
            services.AddTransient<GrayscaleNodeViewModel>(sp =>
                new GrayscaleNodeViewModel(
                    sp.GetRequiredService<IImageService>(),       
                    sp.GetRequiredService<MainViewModel>().OutputImages 
                )
            );
            services.AddTransient<ResizeNodeViewModel>(sp =>
                new ResizeNodeViewModel(
                    sp.GetRequiredService<IImageService>(),
                    sp.GetRequiredService<MainViewModel>().OutputImages
                )
            );
            services.AddTransient<FilterNodeViewModel>(sp =>
                new FilterNodeViewModel(
                    sp.GetRequiredService<IImageService>(),
                    sp.GetRequiredService<MainViewModel>().OutputImages
                )
            );
            return services.BuildServiceProvider();
        }
    }
}
