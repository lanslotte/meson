using CommunityToolkit.Mvvm.Input;
using MesonApp.Models;
using MesonApp.Utils;
using MesonApp.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MesonApp.Views
{
    public partial class MainWindow : Window
    {

        public MainViewModel model = new MainViewModel();
        private PropWindow? _propWindow;//属性窗口
        public ICommand TogglePropCommand { get; }//切换属性窗口命令
        public ICommand SaveCommand { get; }//保存命令

        public MainWindow()
        {
            InitializeComponent();
            string lastTaskId = Properties.Settings.Default.LastTaskId;
            if(!string.IsNullOrEmpty(lastTaskId))
            {
                SwtichTask(lastTaskId);
            }
            MenuOpenTaskBuild();
            DataContext = model; //设置DataContext
            TogglePropCommand = new RelayCommand(TogglePropCommandExec);//属性窗口命令
            SaveCommand = new RelayCommand(SaveCommandExec);//属性窗口命令
            InputBindings.Add(new KeyBinding { Command = TogglePropCommand, Key = Key.F4 });
            InputBindings.Add(new KeyBinding(SaveCommand, Key.S, ModifierKeys.Control));
        }
        

        #region 菜单
        /// <summary>
        /// 文件-新增
        /// </summary>
        private void MenuNewTask_Click(object sender, RoutedEventArgs e)
        {
            TaskInfoWindow taskInfoWindow = new TaskInfoWindow("");
            taskInfoWindow.Owner = this;
            if (taskInfoWindow.ShowDialog() == true)
            {
                if (!string.IsNullOrEmpty(taskInfoWindow.operateId))
                {
                    SwtichTask(taskInfoWindow.operateId);
                }
                MenuOpenTaskBuild();
            }
        }

        /// <summary>
        /// 文件-打开，动态任务的构建
        /// </summary>
        public void MenuOpenTaskBuild()
        {
            List<CTask> tasks = CTask.loadAll();
            MenuOpenTask.Items.Clear();
            string selectedId = "";
            if (model.SelectedTask != null)
            {
                selectedId = model.SelectedTask.Id;
            }
            foreach (CTask task in tasks)
            {
                var mi = new MenuItem { Header = task.Name, Tag = task.Id };
                mi.IsChecked = task.Id == selectedId;
                mi.Click += MenuOpenTask_Click;
                MenuOpenTask.Items.Add(mi);
            }
            if (tasks.Count > 0)
            {
                MenuOpenTask.Items.Add(new Separator());
            }
            var MenuOpenTaskList = new MenuItem { Name = "MenuOpenTaskList", Header = "任务管理" };
            MenuOpenTaskList.Click += (s, e) =>
            {
                TaskListWindow taskListWindow = new TaskListWindow();
                taskListWindow.Owner = this;
                taskListWindow.ShowDialog();
            };
            MenuOpenTask.Items.Add(MenuOpenTaskList);

        }

        /// <summary>
        /// 文件-打开，切换到指定任务
        /// </summary>
        private void MenuOpenTask_Click(object sender, RoutedEventArgs e)
        {
            if (e.Source is MenuItem mi && mi.Tag is string taskId)
            {
                if (model.SelectedTask != null && model.SelectedTask.Id == taskId)
                {
                    return;
                }
                foreach (var item in MenuOpenTask.Items)
                {
                    if (item is not MenuItem) continue;
                    MenuItem menuItem = (MenuItem)item;
                    if (menuItem.Name == "MenuOpenTaskList") continue;
                    menuItem.IsChecked = menuItem.Equals(e.Source);
                }
                SwtichTask(taskId);
                ToastUtil.Show(model?.SelectedTask?.Name??"" + "，已打开");
            }
        }

        #endregion

        public void SwtichTask(string taskId)
        {
            model.SelectedTask = TaskViewModel.findById(taskId);
            if (model.SelectedTask != null)
            {
                model.Nodes = Node.loadAllObs(model.SelectedTask.Id);
            }
        }

        /// <summary>
        /// 删除任务同步model
        /// </summary>
        public void TaskDelete(string taskId)
        {
            if (model.SelectedTask != null && model.SelectedTask.Id == taskId)
            {
                model.SelectedTask = null;
                model.Nodes = new();
            }
            MenuOpenTaskBuild();
        }

        /// <summary>
        /// 右键菜单
        /// </summary>
        private void Border_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement element && element.DataContext is Node node)
            {
                ((MainViewModel)DataContext).SelectNodeCommand.Execute(node);
            }
        }

        /// <summary>
        /// 窗口变化
        /// </summary>
        private void ScrollViewer_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            model.OnCanvasSizeChanged(e.NewSize.Width, e.NewSize.Height);
        }

        /// <summary>
        /// 保存命令
        /// </summary>
        private void SaveCommandExec()
        {
            if (model.SelectedTask != null)
            {
                Node.saveAll(model.SelectedTask, model.Nodes);
                ToastUtil.Show("已保存当前任务");
            }
        }

        /// <summary>
        /// 显示主界面
        /// </summary>
        private void taskbarIconMenu1_Click(object sender, RoutedEventArgs e)
        {
            if (!this.IsVisible) this.Show();
            if (this.WindowState == WindowState.Minimized) this.WindowState = WindowState.Normal;
            this.Activate();
        }

        /// <summary>
        /// 弹出/隐藏属性窗口
        /// </summary>
        private void TogglePropCommandExec()
        {
            if (_propWindow == null || !_propWindow.IsVisible)
            {
                model.IsPanelVisible = false;
                propColumnDefinition.Width = new GridLength(0);
                _propWindow = new PropWindow
                {
                    Owner = this,
                    DataContext = this.DataContext
                };
                _propWindow.Closed += (s, e) =>
                {
                    model.IsPanelVisible = true;
                    propColumnDefinition.Width = GridLength.Auto;
                    _propWindow = null;
                };
                _propWindow.Show();
            }
            else
            {
                _propWindow.Activate();
            }
        }


        /// <summary>
        /// 退出前
        /// </summary>
        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!Global.Config.IsDebug)
            {
                e.Cancel = true;// 取消关闭操作
                taskbarIcon.Visibility = Visibility.Visible;
                if (!model.IsPanelVisible && _propWindow != null)
                {
                    _propWindow.Close();
                }
                this.Hide();// 隐藏窗口
            }
        }

        /// <summary>
        /// 退出系统
        /// </summary>
        private void taskbarIconMenu2_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

    }
}