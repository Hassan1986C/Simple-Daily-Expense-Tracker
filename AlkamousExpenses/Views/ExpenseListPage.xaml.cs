using AlkamousExpenses.ViewModels;

namespace AlkamousExpenses.Views
{
    public partial class ExpenseListPage : ContentPage
    {
        private readonly ExpenseListViewModel _viewModel;

        public ExpenseListPage(ExpenseListViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
            _viewModel = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.LoadExpensesCommand.ExecuteAsync(null);
        }
    }
}
