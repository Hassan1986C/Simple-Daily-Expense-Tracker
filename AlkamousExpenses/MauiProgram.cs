using AlkamousExpenses.Services;
using AlkamousExpenses.ViewModels;
using AlkamousExpenses.Views;
using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

namespace AlkamousExpenses;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		// 1. تسجيل الخدمات (Services)
		builder.Services.AddSingleton<IDatabaseService, DatabaseService>();

		// 2. تسجيل الـ ViewModels
		builder.Services.AddSingleton<ExpenseListViewModel>();
		builder.Services.AddTransient<AddEditExpenseViewModel>();
		builder.Services.AddSingleton<ReportsViewModel>();

		// 3. تسجيل الصفحات (Views)
		builder.Services.AddSingleton<ExpenseListPage>();
		builder.Services.AddTransient<AddEditExpensePage>();
		builder.Services.AddSingleton<ReportsPage>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
