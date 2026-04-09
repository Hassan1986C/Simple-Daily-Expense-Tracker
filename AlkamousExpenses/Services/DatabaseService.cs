using AlkamousExpenses.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace AlkamousExpenses.Services
{
    /// <summary>
    /// خدمة قاعدة البيانات الأساسية لتعامل مع بيانات المصروفات باستخدام SQLite.
    /// يتم إعدادها كـ Singleton في حاوية الحقن (Dependency Injection).
    /// </summary>
    public class DatabaseService : IDatabaseService
    {
        private SQLiteAsyncConnection _database;

        /// <summary>
        /// يُهيئ الاتصال بقاعدة البيانات محلياً ويتأكد من توفر الجدول.
        /// </summary>
        private async Task InitAsync()
        {
            if (_database != null)
                return;

            // تحديد مسار حفظ قاعدة البيانات (في AppDataDirectory كما هو مطلوب في المواصفات)
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "AlkamousExpenses.db3");
            
            _database = new SQLiteAsyncConnection(dbPath);

            // إنشاء جدول المصروفات إذا لم يكن موجوداً
            await _database.CreateTableAsync<Expense>();
        }

        /// <summary>
        /// استدعاء جميع المصروفات الموجودة مرتبة من الأحدث إلى الأقدم.
        /// </summary>
        public async Task<List<Expense>> GetAllExpensesAsync()
        {
            await InitAsync();
            return await _database.Table<Expense>().OrderByDescending(e => e.CreatedAt).ToListAsync();
        }

        /// <summary>
        /// جلب المصروفات الخاصة بآخر N يوماً (مفيد لتقارير آخر 10 أيام).
        /// </summary>
        public async Task<List<Expense>> GetRecentExpensesAsync(int daysCount)
        {
            await InitAsync();
            DateTime limitDate = DateTime.Now.Date.AddDays(-daysCount);
            return await _database.Table<Expense>()
                                  .Where(e => e.CreatedAt >= limitDate)
                                  .OrderByDescending(e => e.CreatedAt)
                                  .ToListAsync();
        }

        /// <summary>
        /// الحصول على مصروف محدد عن طريق المعرف (Id).
        /// </summary>
        public async Task<Expense> GetExpenseByIdAsync(int id)
        {
            await InitAsync();
            return await _database.Table<Expense>().FirstOrDefaultAsync(e => e.Id == id);
        }

        /// <summary>
        /// حفظ مصروف جديد أو تحديث مصروف موجود.
        /// </summary>
        /// <param name="expense">كائن المصروف المراد حفظه</param>
        public async Task<int> SaveExpenseAsync(Expense expense)
        {
            await InitAsync();
            if (expense.Id != 0)
            {
                // تحديث بيانات مصروف موجود
                return await _database.UpdateAsync(expense);
            }
            else
            {
                // إدراج مصروف جديد
                return await _database.InsertAsync(expense);
            }
        }

        /// <summary>
        /// حذف مصروف من قاعدة البيانات.
        /// </summary>
        public async Task<int> DeleteExpenseAsync(Expense expense)
        {
            await InitAsync();
            return await _database.DeleteAsync(expense);
        }

        /// <summary>
        /// حساب إجمالي مصاريف اليوم الحالي.
        /// </summary>
        public async Task<double> GetTotalExpensesForTodayAsync()
        {
            await InitAsync();
            DateTime todayDate = DateTime.Now.Date;
            DateTime tomorrowDate = todayDate.AddDays(1);

            var todaysExpenses = await _database.Table<Expense>()
                                                .Where(e => e.CreatedAt >= todayDate && e.CreatedAt < tomorrowDate)
                                                .ToListAsync();
            double total = 0;
            foreach(var expense in todaysExpenses)
            {
               total += expense.Amount;
            }
            return total;
        }

        /// <summary>
        /// جلب المصاريف الخاصة بشهر وسنة محددين.
        /// </summary>
        public async Task<List<Expense>> GetExpensesByMonthAsync(int month, int year)
        {
            await InitAsync();
            DateTime startDate = new DateTime(year, month, 1);
            DateTime endDate = startDate.AddMonths(1);

            return await _database.Table<Expense>()
                                  .Where(e => e.CreatedAt >= startDate && e.CreatedAt < endDate)
                                  .OrderByDescending(e => e.CreatedAt)
                                  .ToListAsync();
        }
    }
}
