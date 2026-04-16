using CommunityToolkit.Mvvm.ComponentModel;
using MesonApp.Global;
using MesonApp.ViewModels;
using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace MesonApp.Models
{
    public partial class Node : ObservableObject
    {
        [ObservableProperty]
        [property: System.ComponentModel.DataAnnotations.Key]
        private string _id = string.Empty;

        [ObservableProperty]
        private string? _taskId; // 外键

        [ObservableProperty]
        private int _sortIndex;//用于排序

        [ObservableProperty]
        private string _text = string.Empty;

        [ObservableProperty]
        private double _x;

        [ObservableProperty]
        private double _y;

        [ObservableProperty]
        private double _width = 100;

        [ObservableProperty]
        private double _height = 60;

        [ObservableProperty]
        private int _type = 2;   // 1开始,0结束,2中间

        [ObservableProperty]
        [property: JsonIgnore]
        private CTask? _task;

        public static List<Node> loadAll(string taskId)
        {
            using (var db = new DatabaseContext())
            {
                return db.Nodes.Where(n => n.TaskId == taskId)
                .OrderBy(n => n.SortIndex)
                .ToList();
            }
        }


        public static ObservableCollection<Node> loadAllObs(string taskId)
        {
            ObservableCollection<Node> ret = new ObservableCollection<Node>();
            List<Node> nodes = loadAll(taskId);
            if (nodes == null) return ret;
            foreach (Node node in nodes)
            {
                ret.Add(node);
            }
            return ret;
        }

        public static Node? findById(string nodeId)
        {
            using (var db = new DatabaseContext())
            {
                return db.Nodes.Find(nodeId);
            }
        }

        public static Node add(Node node)
        {
            node.Id = System.Guid.NewGuid().ToString();
            using (var db = new DatabaseContext())
            {
                db.Nodes.Add(node);
                db.SaveChanges();
                return node;
            }
        }

        public static Node update(Node node)
        {
            using (var db = new DatabaseContext())
            {
                db.Nodes.Update(node);
                db.SaveChanges();
                return node;
            }
        }

        public static Node delete(Node node)
        {
            using (var db = new DatabaseContext())
            {
                db.Nodes.Remove(node);
                db.SaveChanges();
                return node;
            }
        }

        public static ObservableCollection<Node> saveAll(TaskViewModel? selectedTask,ObservableCollection<Node> nodes)
        {
            if (selectedTask == null) return nodes;
            using (var db = new DatabaseContext())
            {
                var existing = db.Nodes.Where(n => n.TaskId == selectedTask.Id);
                db.Nodes.RemoveRange(existing);
                int sortIndex = 1;
                foreach (var node in nodes)
                {
                    if (string.IsNullOrEmpty(node.Id))
                    {
                        node.Id = System.Guid.NewGuid().ToString();
                    }
                    node.SortIndex = sortIndex;
                    db.Nodes.Add(node);
                    sortIndex++;
                }
                db.SaveChanges();
            }
            return nodes;
        }
    }
}
