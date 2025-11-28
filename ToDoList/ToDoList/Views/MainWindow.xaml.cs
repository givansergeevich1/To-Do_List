using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ToDoList.Models;
using ToDoList.Services;

namespace ToDoList.Views
{
    public partial class MainWindow : Window
    {
        private readonly DataService _dataService = new DataService();
        private List<ToDoItem> _tasks;

        public MainWindow()
        {
            InitializeComponent();
            LoadTasks();
        }

        private void LoadTasks()
        {
            _tasks = _dataService.LoadData();
            TasksGrid.ItemsSource = _tasks;
            UpdateStatus();
        }

        private void SaveTasks()
        {
            _dataService.SaveData(_tasks);
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            int total = _tasks.Count;
            int completed = _tasks.Count(t => t.IsCompleted);
            StatusText.Text = $"Tasks: {total} | Done: {completed} | Left: {total - completed}";
        }

        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            var newTask = new ToDoItem();
            var editWindow = new TaskDetailWindow(newTask) { Owner = this };

            if (editWindow.ShowDialog() == true)
            {
                _tasks.Add(newTask);
                RefreshView();
                SaveTasks();
            }
        }

        private void DeleteTask_Click(object sender, RoutedEventArgs e)
        {
            if (TasksGrid.SelectedItem is ToDoItem task)
            {
                if (MessageBox.Show($"Delete '{task.Title}'?", "Confirm",
                    MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    _tasks.Remove(task);
                    RefreshView();
                    SaveTasks();
                }
            }
            else
            {
                MessageBox.Show("Select a task first");
            }
        }

        private void OnCellEdit(object sender, DataGridCellEditEndingEventArgs e)
        {
            SaveTasks();
        }

        private void OnTaskDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (TasksGrid.SelectedItem is ToDoItem task)
            {
                var editWindow = new TaskDetailWindow(task) { Owner = this };
                if (editWindow.ShowDialog() == true)
                {
                    RefreshView();
                    SaveTasks();
                }
            }
        }

        private void RefreshView()
        {
            TasksGrid.ItemsSource = null;
            TasksGrid.ItemsSource = _tasks;
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            SaveTasks();
            base.OnClosing(e);
        }
    }
}