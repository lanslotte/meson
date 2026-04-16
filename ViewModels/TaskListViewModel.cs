using CommunityToolkit.Mvvm.ComponentModel;
using MesonApp.Models;
using System.Collections.ObjectModel;

namespace MesonApp.ViewModels
{
    public partial class TaskListViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<CTask>? _allTasks;

        public TaskListViewModel()
        {
            AllTasks = CTask.loadAllObs();
        }
    }
}
