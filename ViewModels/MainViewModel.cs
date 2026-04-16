using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MesonApp.Models;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;

namespace MesonApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {

        [ObservableProperty]
        private TaskViewModel? _selectedTask;//当前选中的任务

        [ObservableProperty]
        private ObservableCollection<Node> _nodes = new();//当前所有节点

        [ObservableProperty]
        private ObservableCollection<LinklineViewModel> _linklines = new();//连接线

        [ObservableProperty]
        private Node? _selectedNode;//当前选中的节点

        [ObservableProperty]
        private bool _isPanelVisible = true;//是否显示属性框


        // 布局参数
        private const double NodeSpacing = 20;
        private const double RowSpacing = 30;
        private double CanvasWidth = 800;
        private List<List<Node>> _rows = new();//存储行信息
        private List<bool> _rowDirections = new(); // true=从左到右, false=从右到左
        public MainViewModel()
        {

        }

        /// <summary>
        /// 布局节点
        /// </summary>
        public void PerformNodeLayout()
        {
            _rows.Clear();
            _rowDirections.Clear();
            if (Nodes.Count == 0) return;

            double currentX = 0;
            double currentY = 0;
            double rowHeight = Nodes.Max(n => n.Height);
            bool leftToRight = true;
            List<Node> currentRow = new();

            for (int i = 0; i < Nodes.Count; i++)
            {
                var node = Nodes[i];
                double nodeWidth = node.Width;

                if (currentX + nodeWidth > CanvasWidth && currentRow.Count > 0)
                {
                    // 完成当前行
                    DrawRow(currentRow, currentY, rowHeight, leftToRight);
                    _rows.Add(currentRow.ToList());
                    _rowDirections.Add(leftToRight);

                    // 准备下一行
                    currentY += rowHeight + RowSpacing;
                    currentX = 0;
                    currentRow.Clear();
                    leftToRight = !leftToRight;
                    rowHeight = Nodes.Skip(i).Max(n => n.Height);
                }

                currentRow.Add(node);
                currentX += nodeWidth + NodeSpacing;
            }

            // 最后一行
            if (currentRow.Count > 0)
            {
                DrawRow(currentRow, currentY, rowHeight, leftToRight);
                _rows.Add(currentRow.ToList());
                _rowDirections.Add(leftToRight);
            }

            UpdateLinkline();
        }

        private void DrawRow(List<Node> row, double y, double rowHeight, bool leftToRight)
        {
            double x = leftToRight ? 0 : CanvasWidth;
            double dx = leftToRight ? 1 : -1;

            foreach (var node in row)
            {
                if (leftToRight)
                    node.X = x;
                else
                    node.X = x - node.Width;

                node.Y = y + (rowHeight - node.Height) / 2;
                x += (node.Width + NodeSpacing) * dx;
            }
        }

        private void UpdateLinkline()
        {
            Linklines.Clear();
            if (_rows.Count == 0) return;

            // 1. 同一行内的连接
            for (int r = 0; r < _rows.Count; r++)
            {
                var row = _rows[r];
                bool leftToRight = _rowDirections[r];

                for (int i = 0; i < row.Count - 1; i++)
                {
                    var from = row[i];
                    var to = row[i + 1];
                    var link = new LinklineViewModel();

                    // 起点：根据方向选择出口侧
                    Point start = leftToRight
                        ? new Point(from.X + from.Width, from.Y + from.Height / 2)
                        : new Point(from.X, from.Y + from.Height / 2);
                    // 终点：根据方向选择入口侧
                    Point end = leftToRight
                        ? new Point(to.X, to.Y + to.Height / 2)
                        : new Point(to.X + to.Width, to.Y + to.Height / 2);

                    link.Points.Add(start);
                    link.Points.Add(end);
                    Linklines.Add(link);
                }
            }

            // 2. 跨行连接（上一行最后一个 → 下一行第一个）
            for (int r = 0; r < _rows.Count - 1; r++)
            {
                var currentRow = _rows[r];
                var nextRow = _rows[r + 1];
                bool currentDir = _rowDirections[r];
                bool nextDir = _rowDirections[r + 1];

                var from = currentRow.Last();
                var to = nextRow.First();

                Point start = currentDir
                    ? new Point(from.X + from.Width, from.Y + from.Height / 2)
                    : new Point(from.X, from.Y + from.Height / 2);
                Point end = nextDir
                    ? new Point(to.X, to.Y + to.Height / 2)
                    : new Point(to.X + to.Width, to.Y + to.Height / 2);

                var link = new LinklineViewModel();
                link.Points.Add(start);
                link.Points.Add(end);
                Linklines.Add(link);
            }
        }

        public void OnCanvasSizeChanged(double newWidth, double newHeight)
        {
            CanvasWidth = newWidth;
            PerformNodeLayout();
            UpdateLinkline();
        }


        // ---------- 按钮命令（无参数，操作 SelectedNode）----------
        [RelayCommand]
        private void AddNode()
        {
            if (this.SelectedTask == null) return;
            int maxSortIndex = Nodes.Any() ? Nodes.Max(n => n.SortIndex) : 0;
            var newNode = new Node
            {
                TaskId = SelectedTask.Id,
                Text = "New Node",
                Type = 2,
                Width = 100,
                Height = 60,
                SortIndex = maxSortIndex + 1
            };
            Nodes.Add(newNode);
            PerformNodeLayout();
        }

        [RelayCommand]
        private void DeleteNode()
        {
            if (SelectedNode == null) return;
            DeleteNodeCore(SelectedNode);
        }

        [RelayCommand]
        private void ViewNode()
        {
            if (SelectedNode == null) return;
            ViewNodeCore(SelectedNode);
        }

        // ---------- 右键菜单命令（带参数）----------
        [RelayCommand]
        private void DeleteNodeWithParam(Node node)
        {
            if (node == null) return;
            DeleteNodeCore(node);
        }

        [RelayCommand]
        private void ViewNodeWithParam(Node node)
        {
            if (node == null) return;
            ViewNodeCore(node);
        }

        // 核心实现
        private void DeleteNodeCore(Node node)
        {
            Nodes.Remove(node);
            PerformNodeLayout();
        }

        private void ViewNodeCore(Node node)
        {
            MessageBox.Show($"节点文本: {node.Text}\n类型: {node.Type}\n序号：{node.SortIndex}", "查看节点");
        }

        [RelayCommand]
        private void SelectNode(Node node)
        {
            SelectedNode = node;
        }

        [RelayCommand]
        private void ExportToJson()
        {
            if (SelectedTask == null)
            {
                MessageBox.Show("当前没有选择任务", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                DefaultExt = "json",
                FileName = $"{SelectedTask.Name}_{DateTime.Now:yyyyMMddHHmmss}.json"
            };
            if (saveFileDialog.ShowDialog() == true)
            {
                var exportData = new
                {
                    SelectedTask.Id,
                    SelectedTask.Name,
                    SelectedTask.Comment,
                    Nodes = Nodes.Select(n => new
                    {
                        n.Id,
                        n.TaskId,
                        n.SortIndex,
                        n.Text,
                        n.X,
                        n.Y,
                        n.Width,
                        n.Height,
                        n.Type
                    }).ToList()
                };
                string json = JsonSerializer.Serialize(exportData, new JsonSerializerOptions { WriteIndented = true, ReferenceHandler = ReferenceHandler.IgnoreCycles });
                File.WriteAllText(saveFileDialog.FileName, json);
                MessageBox.Show("导出成功！", "完成", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
