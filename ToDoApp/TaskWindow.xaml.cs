using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ToDoAppLibrary;
using ToDoAppLibrary.DTO;
using Task = ToDoAppLibrary.DTO.Task;

namespace ToDoApp
{
    /// <summary>
    /// Interaction logic for TaskWindow.xaml
    /// </summary>
    public partial class TaskWindow : Window
    {
        Task task;

        public TaskWindow()
        {
            InitializeComponent();
        }

        public TaskWindow(Task t)
        {
            InitializeComponent();

            task = t;
            this.DataContext = task;

        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (task != null)
            {
                ToDoListDBContext.Instance.UpdateTask(task);
                MessageBox.Show("Task information saved successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            else
            {
                //Validation can be added here
                Task newTask = new Task
                {
                    Title = txtTitle.Text,
                    Description = txtDescription.Text,
                    IsDone = false
                };

                ToDoListDBContext.Instance.AddTask(newTask);
                MessageBox.Show("New Task was added successfully.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
        }
    }
}
