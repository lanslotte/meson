using MesonApp.Models;
using MesonApp.Utils;
using MesonApp.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace MesonApp.Views
{

    public partial class TaskListWindow : Window
    {

        TaskListViewModel model = new TaskListViewModel();
        public TaskListWindow()
        {
            InitializeComponent();
            DataContext = model;
        }

        private void Form_Loaded(object sender, RoutedEventArgs e)
        {
            //WindowUtil.RemoveWindowIcon(this);
        }

        private void EditTask(CTask task)
        {
            TaskInfoWindow taskInfoWindow = new TaskInfoWindow(task.Id);
            taskInfoWindow.Owner = this;
            if (taskInfoWindow.ShowDialog() == true)
            {
                model.AllTasks = CTask.loadAllObs();
                //同步主窗体任务修改
                MesonApp.App app = (MesonApp.App)Application.Current;
                MainWindow? mainWindow = app.GetMainWindow();
                MainViewModel? model2 = mainWindow?.model;
                if (model2 != null && mainWindow != null)
                {
                    if (!string.IsNullOrEmpty(taskInfoWindow.operateId) && model2.SelectedTask != null && taskInfoWindow.operateId == model2.SelectedTask.Id)
                    {
                        mainWindow.SwtichTask(taskInfoWindow.operateId);
                    }
                    mainWindow.MenuOpenTaskBuild();
                }
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var task = button?.DataContext as CTask;
            if (task == null) return;
            EditTask(task);
        }
        private void Del_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var task = button?.DataContext as CTask;
            if (task == null) return;
            if (MessageBox.Show($"该操作将删除任务：{task.Name}，是否继续进行？", "确认删除", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;
            CTask.delete(task);
            model.AllTasks = CTask.loadAllObs();
            //同步主窗体任务删除
            MesonApp.App app = (MesonApp.App)Application.Current;
            MainWindow? mainWindow = app.GetMainWindow();
            if (mainWindow != null)
            {
                mainWindow.TaskDelete(task.Id);
            }
            ToastUtil.Show("任务已删除！");
        }

        private void Grid_MouseDbclick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            var originalSource = e.OriginalSource as DependencyObject;
            if (originalSource == null) return;

            // 向上遍历可视树，直到找到 DataGridRow
            DependencyObject current = originalSource;
            while (current != null && !(current is DataGridRow))
            {
                current = VisualTreeHelper.GetParent(current);
            }

            var row = current as DataGridRow;
            if (row == null) return;
            var task = row.DataContext as CTask;
            if (task != null)
            {
                EditTask(task);
            }
        }
    }
}
