using AlkamousExpenses.Models;
using AlkamousExpenses.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Linq;
using AlkamousExpenses;

namespace AlkamousExpenses.ViewModels
{
    /// <summary>
    /// إضافة وتعديل المصروف.
    /// يدعم تمرير كائن المصروف عبر Shell.
    /// </summary>
    [QueryProperty(nameof(CurrentExpense), "Expense")]
    public partial class AddEditExpenseViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        [ObservableProperty]
        private Expense currentExpense;

        [ObservableProperty]
        private double amount;

        [ObservableProperty]
        private string category;

        public ObservableCollection<string> FilteredCategories { get; } = new();

        [ObservableProperty]
        private bool isSuggestionsVisible;

        [ObservableProperty]
        private string note;

        [ObservableProperty]
        private DateTime createdAt = DateTime.Now;

        [ObservableProperty]
        private bool isEditMode;

        public AddEditExpenseViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "إضافة مصروف جديد";
            IsEditMode = false;
            
            // تهيئة القائمة بالكامل في البداية
            foreach (var item in Constants.SuggestedCategories)
                FilteredCategories.Add(item);
        }

        /// <summary>
        /// منطق الفلترة عند تغيير النص في حقل الفئة.
        /// </summary>
        partial void OnCategoryChanged(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                FilteredCategories.Clear();
                foreach (var item in Constants.SuggestedCategories)
                    FilteredCategories.Add(item);
                IsSuggestionsVisible = true;
                return;
            }

            var filtered = Constants.SuggestedCategories
                .Where(x => x.Contains(value, StringComparison.OrdinalIgnoreCase))
                .ToList();

            FilteredCategories.Clear();
            foreach (var item in filtered)
                FilteredCategories.Add(item);

            IsSuggestionsVisible = FilteredCategories.Count > 0;
        }

        /// <summary>
        /// اختيار فئة من القائمة المقترحة.
        /// </summary>
        [RelayCommand]
        public void SelectCategory(string selectedCategory)
        {
            if (string.IsNullOrEmpty(selectedCategory)) return;
            
            category = selectedCategory; // استخدام الحقل لتجنب تكرار الفلترة
            OnPropertyChanged(nameof(Category));
            IsSuggestionsVisible = false;
        }

        /// <summary>
        /// يُنفذ عند تمرير بيانات الصفحة (في حالة التعديل).
        /// </summary>
        partial void OnCurrentExpenseChanged(Expense value)
        {
            if (value != null)
            {
                Amount = value.Amount;
                Category = value.Category;
                Note = value.Note;
                CreatedAt = value.CreatedAt;
                Title = "تعديل مصروف";
                IsEditMode = true;
            }
        }

        /// <summary>
        /// حذف المصروف الحالي في حالة التعديل.
        /// </summary>
        [RelayCommand]
        public async Task DeleteAsync()
        {
            if (CurrentExpense == null) return;

            bool isConfirmed = await Shell.Current.DisplayAlert("تأكيد الحذف", "هل أنت متأكد من رغبتك في حذف هذا المصروف؟", "نعم", "إلغاء");
            
            if (isConfirmed)
            {
                await _databaseService.DeleteExpenseAsync(CurrentExpense);
                await Shell.Current.GoToAsync("..");
            }
        }

        /// <summary>
        /// حفظ البيانات في قاعدة البيانات.
        /// </summary>
        [RelayCommand]
        public async Task SaveAsync()
        {
            if (Amount <= 0)
            {
                await Shell.Current.DisplayAlert("خطأ", "يرجى إدخال مبلغ صحيح", "موافق");
                return;
            }

            if (string.IsNullOrWhiteSpace(Category))
            {
                await Shell.Current.DisplayAlert("خطأ", "يرجى إدخال فئة للمصروف", "موافق");
                return;
            }

            IsBusy = true;
            try
            {
                var expenseToSave = CurrentExpense ?? new Expense();
                expenseToSave.Amount = Amount;
                expenseToSave.Category = Category;
                expenseToSave.Note = Note;
                expenseToSave.CreatedAt = CreatedAt;

                await _databaseService.SaveExpenseAsync(expenseToSave);
                await Shell.Current.GoToAsync(".."); // الرجوع للخلف
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// الإلغاء والرجوع للخلف.
        /// </summary>
        [RelayCommand]
        public async Task CancelAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
