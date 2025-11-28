using System.Collections.Generic;
using System.Windows;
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
        }

        private void SaveTasks()
        {
            _dataService.SaveData(_tasks);
        }
    }
}