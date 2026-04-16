using CommunityToolkit.Mvvm.ComponentModel;
using MesonApp.Models;
using MesonApp.Utils;
using MesonApp.ViewModels;
using System.Windows;

namespace MesonApp.Views
{
    public partial class TaskInfoWindow : Window
    {

        public string? operateId;//操作的id
        private TaskInfoViewModel? model;
        public TaskInfoWindow(string taskId)
        {
            InitializeComponent();
            model = new TaskInfoViewModel(taskId);
            DataContext = model;
            if (string.IsNullOrEmpty(taskId))//新增时
            {
                cbSelectThisTask.Visibility = Visibility.Visible;
                cbSelectThisTask.IsChecked = true;
                this.Title = "新建任务";
            }
            else
            {
                cbSelectThisTask.Visibility = Visibility.Collapsed;
                cbSelectThisTask.IsChecked = false;
                this.Title = "任务信息";
                if (model != null && model.TaskInfo != null)
                {
                    this.Title += " - " + model.TaskInfo.Name;
                }
            }
            operateId = null;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (model == null) return;
            CTask? task = model.TaskInfo;
            if (task == null) return;

            // 验证任务名称
            if (string.IsNullOrWhiteSpace(task.Name))
            {
                ToastUtil.Show("请输入任务名称");
                tbTaskName.Focus();
                return;
            }

            try
            {
                bool editMode = !string.IsNullOrEmpty(task.Id);
                if (!editMode)
                {
                    CTask.add(task);
                }
                else
                {
                    CTask.update(task);
                }
                ToastUtil.Show("保存成功！");
                if (!editMode)//是新增
                {
                    if (cbSelectThisTask.IsChecked == true)
                    {
                        this.operateId = task.Id;
                    }
                }
                else//修改
                {
                    this.operateId = task.Id;
                }
                this.DialogResult = true;
                this.Close();
            }
            catch (System.Exception ex)
            {
                LogUtil.Error(ex, $"保存失败: {task?.Name ?? "未知"}");
            }
        }


        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


    }
}
