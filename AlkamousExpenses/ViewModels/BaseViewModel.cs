using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AlkamousExpenses.ViewModels
{
    /// <summary>
    /// الكلاس الأساسي لجميع الـ ViewModels.
    /// يرث من ObservableObject ليدعم تحديث الواجهات تلقائياً.
    /// </summary>
    public partial class BaseViewModel : ObservableObject
    {
        [ObservableProperty]
        private bool isBusy;

        [ObservableProperty]
        private string title;
    }
}
