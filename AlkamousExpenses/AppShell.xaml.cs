using AlkamousExpenses.Views;

namespace AlkamousExpenses;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(AddEditExpensePage), typeof(AddEditExpensePage));
	}
}
