using AlkamousExpenses.ViewModels;

namespace AlkamousExpenses.Views
{
    public partial class AddEditExpensePage : ContentPage
    {
        public AddEditExpensePage(AddEditExpenseViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}
