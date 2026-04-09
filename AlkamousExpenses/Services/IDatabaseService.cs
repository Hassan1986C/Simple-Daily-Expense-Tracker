using AlkamousExpenses.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AlkamousExpenses.Services
{
    /// <summary>
    /// الواجهة المجردة لخدمة قاعدة البيانات.
    /// تحدد كل العمليات (CRUD) الخاصة بالمصروفات.
    /// </summary>
    public interface IDatabaseService
    {
        Task<List<Expense>> GetAllExpensesAsync();
        Task<List<Expense>> GetRecentExpensesAsync(int daysCount);
        Task<Expense> GetExpenseByIdAsync(int id);
        Task<int> SaveExpenseAsync(Expense expense);
        Task<int> DeleteExpenseAsync(Expense expense);
        Task<double> GetTotalExpensesForTodayAsync();
        Task<List<Expense>> GetExpensesByMonthAsync(int month, int year);
    }
}
