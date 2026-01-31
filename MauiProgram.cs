using Microsoft.Extensions.Logging;
using Informatics.FinancingDepartmentClient.Interfaces;
using Informatics.FinancingDepartmentClient.Services;
using Informatics.FinancingDepartmentClient.ViewModels;
using Informatics.FinancingDepartmentClient.Pages;
using CommunityToolkit.Maui;
using Maui.NullableDateTimePicker;

namespace Informatics.FinancingDepartmentClient
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureNullableDateTimePicker()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Logging.AddDebug();

            //Add model services to builder services:
            builder.Services.AddScoped<ICustomerService, CustomerService>();
            builder.Services.AddScoped<IFinanceAgreementService, FinanceAgreementService>();
            builder.Services.AddScoped<ICarService, CarService>();


            //Add regular ViewModels with Singletons:
            builder.Services.AddSingleton<StartViewModel>();
            builder.Services.AddSingleton<CustomersViewModel>();
            builder.Services.AddSingleton<CarViewModel>();
            builder.Services.AddSingleton<FinanceAgreementViewModel>();

            //Add detail ViewModels with Transient:
            builder.Services.AddTransient<CustomerDetailsViewModel>();
            builder.Services.AddTransient<CarDetailsViewModel>();
            builder.Services.AddTransient<FinanceAgreementDetailsViewModel>();

            //Add pages to the builder:
            builder.Services.AddSingleton<StartPage>();
            builder.Services.AddSingleton<CustomersPage>();
            builder.Services.AddTransient<CustomerDetailsViewModel>();
            builder.Services.AddSingleton<CarPage>();
            builder.Services.AddTransient<CarDetailsViewModel>();
            builder.Services.AddSingleton<FinanceAgreementPage>();
            builder.Services.AddTransient<FinanceAgreementDetailsViewModel>();


#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
