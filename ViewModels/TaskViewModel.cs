using CommunityToolkit.Mvvm.ComponentModel;
using MesonApp.Global;
using MesonApp.Models;

namespace MesonApp.ViewModels
{
    public partial class TaskViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _id = string.Empty;
        [ObservableProperty]
        private string _name = string.Empty;
        [ObservableProperty]
        private string _comment = string.Empty;

        public TaskViewModel() 
        {
           
        }

        public static TaskViewModel? findById(String taskId)
        {
            TaskViewModel? ret = null;
            using (var db = new DatabaseContext())
            {
                CTask? task = db.Tasks.Find(taskId);
                if (task != null)
                {
                    ret = new TaskViewModel() { Id = task.Id, Name = task.Name, Comment = task.Comment };
                }
            }
            return ret;
        }
    }
}
