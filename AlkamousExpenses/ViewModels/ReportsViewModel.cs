using AlkamousExpenses.Models;
using AlkamousExpenses.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace AlkamousExpenses.ViewModels
{
    /// <summary>
    /// عرض تقرير آخر 10 أيام.
    /// يدعم عرض ملخص للمبالغ في تلك الفترة.
    /// </summary>
    public partial class ReportsViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;

        public ObservableCollection<Expense> RecentExpenses { get; } = new();

        public ObservableCollection<string> MonthNames { get; } = new()
        {
            "كانون الثاني (يناير)", "شباط (فبراير)", "آذار (مارس)", "نيسان (أبريل)", 
            "أيار (مايو)", "حزيران (يونيو)", "تموز (يوليو)", "آب (أغسطس)", 
            "أيلول (سبتمبر)", "تشرين الأول (أكتوبر)", "تشرين الثاني (نوفمبر)", "كانون الأول (ديسمبر)"
        };

        [ObservableProperty]
        private double totalRecent;

        [ObservableProperty]
        private int selectedMonthIndex = DateTime.Now.Month - 1;

        [ObservableProperty]
        private double monthlyTotal;

        [ObservableProperty]
        private string monthStatusMessage;

        [ObservableProperty]
        private bool isMonthlyDataVisible = true;

        [ObservableProperty]
        private string recentPeriodDates;

        [ObservableProperty]
        private string selectedMonthYearLabel;

        public ReportsViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;
            Title = "التقارير المالية";
        }

        /// <summary>
        /// جلب البيانات من قاعدة البيانات وتحديث التقرير.
        /// </summary>
        [RelayCommand]
        public async Task LoadRecentExpensesAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            try
            {
                RecentExpenses.Clear();
                var list = await _databaseService.GetRecentExpensesAsync(10);
                foreach (var item in list)
                    RecentExpenses.Add(item);

                TotalRecent = RecentExpenses.Sum(e => e.Amount);
                
                DateTime today = DateTime.Now.Date;
                DateTime start = today.AddDays(-9);
                RecentPeriodDates = $"{start:yyyy/MM/dd} - {today:yyyy/MM/dd}";

                // تحميل التقرير الشهري أيضاً بشكل تلقائي
                await LoadMonthlyReportAsync();
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("خطأ", "فشل جلب التقارير: " + ex.Message, "موافق");
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// يُنفذ عند تغيير الشهر المختار.
        /// </summary>
        partial void OnSelectedMonthIndexChanged(int value)
        {
            _ = LoadMonthlyReportAsync();
        }

        /// <summary>
        /// جلب بيانات التقرير الشهري والتأكد من منطق الشهور المستقبلية.
        /// </summary>
        [RelayCommand]
        public async Task LoadMonthlyReportAsync()
        {
            int currentMonth = DateTime.Now.Month;
            int selectedMonthOrdinal = SelectedMonthIndex + 1;

            if (selectedMonthOrdinal > currentMonth)
            {
                IsMonthlyDataVisible = false;
                MonthStatusMessage = "هذا الشهر لم يأتي بعد، لا توجد بيانات.";
                MonthlyTotal = 0;
                SelectedMonthYearLabel = $"{DateTime.Now.Year}/{selectedMonthOrdinal:D2}";
            }
            else
            {
                IsMonthlyDataVisible = true;
                MonthStatusMessage = string.Empty;
                SelectedMonthYearLabel = $"{DateTime.Now.Year}/{selectedMonthOrdinal:D2}";
                
                var monthlyList = await _databaseService.GetExpensesByMonthAsync(selectedMonthOrdinal, DateTime.Now.Year);
                MonthlyTotal = monthlyList.Sum(e => e.Amount);
                
                if (monthlyTotal == 0)
                {
                    MonthStatusMessage = "لا توجد مصاريف مسجلة لهذا الشهر.";
                }
            }
        }
    }
}
