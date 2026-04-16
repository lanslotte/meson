using CommunityToolkit.Mvvm.ComponentModel;
using MesonApp.Global;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace MesonApp.Models
{
    [Table("Task")]
    public partial class CTask : ObservableObject
    {
        [ObservableProperty]
        [property: System.ComponentModel.DataAnnotations.Key]
        private string _id = string.Empty;

        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _comment = string.Empty;

        [ObservableProperty]
        private ObservableCollection<Node> _nodes = new();

        public static List<CTask> loadAll()
        {
            using (var db = new DatabaseContext())
            {
                //db.Tasks.Load();
                return db.Tasks.ToList();
            }
        }
        public static ObservableCollection<CTask> loadAllObs()
        {
            ObservableCollection<CTask> ret = new ObservableCollection<CTask>();
            using (var db = new DatabaseContext())
            {
                //db.Tasks.Load();
                foreach (var item in db.Tasks)
                {
                    ret.Add(item);
                }
            }
            return ret;
        }


        public static CTask? findById(string taskId)
        {
            using (var db = new DatabaseContext())
            {
                return db.Tasks.Find(taskId);
            }
        }

        public static CTask add(CTask task)
        {
            task.Id = System.Guid.NewGuid().ToString();
            using (var db = new DatabaseContext())
            {
                db.Tasks.Add(task);
                db.SaveChanges();
                return task;
            }
        }

        public static CTask update(CTask task)
        {
            using (var db = new DatabaseContext())
            {
                db.Tasks.Update(task);
                db.SaveChanges();
                return task;
            }
        }

        public static CTask delete(CTask task)
        {
            using (var db = new DatabaseContext())
            {
                db.Tasks.Remove(task);
                db.SaveChanges();
                return task;
            }
        }
    }
}
