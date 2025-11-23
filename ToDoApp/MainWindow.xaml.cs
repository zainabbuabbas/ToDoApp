using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ToDoApp;
using ToDoAppLibrary.DTO;
using Task = ToDoAppLibrary.DTO.Task;

namespace ToDoApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            lstTask.ItemsSource = ToDoListDBContext.Instance.GetAllTask();
        }


        private void AddTask_Click(object sender, RoutedEventArgs e)
        {
            TaskWindow taskWindow = new TaskWindow();
            taskWindow.Owner = this;

            taskWindow.ShowDialog();

            lstTask.ItemsSource = null;
            lstTask.ItemsSource = ToDoListDBContext.Instance.GetAllTask();
        }

        private void btnDone_Click(object sender, RoutedEventArgs e)
        {
            var selected = lstTask.SelectedItem as Task;
            if (selected == null) return;

            selected.IsDone = true;
            ToDoListDBContext.Instance.UpdateTask(selected);

            lstTask.ItemsSource = null;
            lstTask.ItemsSource = ToDoListDBContext.Instance.GetAllTask();
        }
    }
}