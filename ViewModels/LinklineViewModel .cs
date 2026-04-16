using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Windows;

namespace MesonApp.ViewModels
{
    public partial class  LinklineViewModel : ObservableObject
    {

        [ObservableProperty]
        private ObservableCollection<Point> _points = new();//系列点（起点 → 终点）

    }
}
