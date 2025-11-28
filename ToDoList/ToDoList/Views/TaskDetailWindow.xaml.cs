using System.Windows;
using ToDoList.Models;

namespace ToDoList.Views
{
    public partial class TaskDetailWindow : Window
    {
        public ToDoItem Task { get; }

        public TaskDetailWindow(ToDoItem task)
        {
            InitializeComponent();
            Task = task;
            DataContext = Task;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Task.Title))
            {
                MessageBox.Show("Enter a title");
                return;
            }
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}