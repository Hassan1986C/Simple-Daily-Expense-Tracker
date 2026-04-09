using AlkamousExpenses.Models;
using AlkamousExpenses.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace AlkamousExpenses.ViewModels
{
    /// <summary>
    /// المسؤول عن عرض قائمة المصروفات.
    /// يدعم الـ Refresh والحذف السريع (Swipe Delete).
    /// </summary>
    public partial class ExpenseListViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        public ObservableCollection<Expense> Expenses { get; } = new();

        [ObservableProperty]
        private double totalToday;

        public ExpenseListViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "المصاريف اليومية";
        }

        /// <summary>
        /// جلب البيانات من قاعدة البيانات وتحديث القائمة.
        /// </summary>
        [RelayCommand]
        public async Task LoadExpensesAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                Expenses.Clear();
                var list = await _databaseService.GetAllExpensesAsync();
                foreach (var item in list)
                    Expenses.Add(item);

                TotalToday = await _databaseService.GetTotalExpensesForTodayAsync();
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// حذف مصروف معين مع طلب تأكيد من المستخدم.
        /// </summary>
        [RelayCommand]
        public async Task DeleteExpenseAsync(Expense expense)
        {
            if (expense == null) return;

            bool isConfirmed = await Shell.Current.DisplayAlert("تأكيد الحذف", "هل أنت متأكد من رغبتك في حذف هذا المصروف؟", "نعم", "إلغاء");
            
            if (isConfirmed)
            {
                var result = await _databaseService.DeleteExpenseAsync(expense);
                if (result > 0)
                {
                    Expenses.Remove(expense);
                    TotalToday = await _databaseService.GetTotalExpensesForTodayAsync();
                }
            }
        }

        /// <summary>
        /// الانتقال لصفحة الإضافة.
        /// </summary>
        [RelayCommand]
        public async Task GoToAddExpenseAsync()
        {
            await Shell.Current.GoToAsync("AddEditExpensePage");
        }

        /// <summary>
        /// الانتقال لصفحة التعديل.
        /// </summary>
        [RelayCommand]
        public async Task GoToEditExpenseAsync(Expense expense)
        {
            if (expense == null) return;

            var navigationParameter = new Dictionary<string, object>
            {
                { "Expense", expense }
            };
            await Shell.Current.GoToAsync("AddEditExpensePage", navigationParameter);
        }
    }
}
