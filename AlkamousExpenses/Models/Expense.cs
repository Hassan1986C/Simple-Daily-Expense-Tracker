using SQLite;
using System;

namespace AlkamousExpenses.Models
{
    /// <summary>
    /// يمثل هذا الكلاس نموذج المصروف اليومي في قاعدة البيانات.
    /// تم استخدام مكتبة SQLite لتعريف بنية الجدول.
    /// </summary>
    [Table("Expenses")]
    public class Expense
    {
        /// <summary>
        /// المعرف الفريد للمصروف. يكون مفتاحاً رئيسياً ويتم زيادة قيمته تلقائياً.
        /// </summary>
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        /// <summary>
        /// قيمة المصروف. (تخزن كعشري للتعامل الدقيق مع الأموال).
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// فئة المصروف الأساسية (مثال: طعام، وقود، إيجار).
        /// </summary>
        [MaxLength(100)]
        public string Category { get; set; }

        /// <summary>
        /// ملاحظات إضافية اختيارية حول المصروف.
        /// </summary>
        [MaxLength(255)]
        public string Note { get; set; }

        /// <summary>
        /// تاريخ وتوقيت تسجيل العملية المالية.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}
