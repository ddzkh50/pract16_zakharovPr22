using System;
using System.Collections.Generic;
using System.Linq;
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
using System.Collections.ObjectModel;
using System.IO;

namespace pract16
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public class Student
    {
        public string Name { get; set; }
        public string Group { get; set; }
    }

    public partial class MainWindow : Window
    {
        private ObservableCollection<Student> students = new ObservableCollection<Student>();
        private List<string> groups = new List<string> { "P-22", "P-23", "IS-11" };

        public MainWindow()
        {
            InitializeComponent();
            StudentsData.ItemsSource = students;
            cbGroups.ItemsSource = groups;
            cbGroups.SelectedIndex = 0;
        }

        private void StudentsData_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void DeleteBtn(object sender, RoutedEventArgs e)
        {
            if (StudentsData.SelectedItem is Student selectedStudent)
            {
                students.Remove(selectedStudent);
            }
            else
            {
                MessageBox.Show("Выберите поле для удаления", "Уведомление");
            }
        }

        private void SearchText_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = SearchText.Text.ToLower();
            var filtered = students.Where(s => s.Name.ToLower().Contains(filter)).ToList();
            StudentsData.ItemsSource = filtered;
        }

        private void SortByGroupBtn(object sender, RoutedEventArgs e)
        {
            var sorted = students.OrderBy(s => s.Group).ThenBy(s => s.Name).ToList();
            RefreshData(sorted);
        }

        private void SortByNameBtn(object sender, RoutedEventArgs e)
        {
            var sorted = students.OrderBy(s => s.Name).ToList();
            RefreshData(sorted);
        }

        private void RefreshData(List<Student> list)
        {
            StudentsData.ItemsSource = null;
            StudentsData.ItemsSource = list;
        }

        private void ExportBtn(object sender, RoutedEventArgs e)
        {
            try
            {
                var lines = students.Select(s => $"{s.Name};{s.Group}");
                File.WriteAllLines("students.csv", new[] { "Name;Group" }.Concat(lines));
                MessageBox.Show("Эксопртировано в students.csv", "Выполнено");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void FamilyText_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void AddBtn(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(FamilyText.Text))
            {
                students.Add(new Student
                {
                    Name = FamilyText.Text.Trim(),
                    Group = cbGroups.SelectedItem.ToString()
                });
                FamilyText.Clear();
            }
        }
    }
}
