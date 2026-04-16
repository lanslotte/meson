using CommunityToolkit.Mvvm.ComponentModel;
using MesonApp.Models;

namespace MesonApp.ViewModels
{
    public partial class TaskInfoViewModel : ObservableObject
    {

        [ObservableProperty]
        private CTask? _taskInfo;//当前任务

        public TaskInfoViewModel(string id)
        {
            if (!string.IsNullOrEmpty(id))
            {
                TaskInfo = CTask.findById(id);
            }
            else
            {
                TaskInfo = new CTask() { Id = "" };
            }
        }

        

    }
}
