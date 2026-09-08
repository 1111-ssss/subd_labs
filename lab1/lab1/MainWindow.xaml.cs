using Dapper;
using lab1.Model;
using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace lab1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string _connectionString = Environment.GetEnvironmentVariable("ConnectionString") ?? "ничего нет";
        public MainWindow()
        {
            InitializeComponent();
            LoadPeople();
        }

        private void LoadPeople()
        {
            using (var db = new SqlConnection(_connectionString))
            {
                try
                {
                    var people = db.Query<Person>("SELECT * FROM People").ToList();
                    dgPeople.ItemsSource = people;
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message + "\n" + ex.InnerException?.Message);

                }
            }
        }

        private void dgPeople_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgPeople.SelectedItem is Person selectedPerson)
            {
                using (var db = new SqlConnection(_connectionString))
                {
                    var phones = db.Query<Telephone>(
                        "SELECT * FROM Tel WHERE IDPeople = @id",
                        new { id = selectedPerson.IDPeople }
                    ).ToList();

                    dgPhones.ItemsSource = phones;
                }
            }
        }

        private void dgPeople_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgPeople.SelectedItem is Person selectedPerson)
            {
                Window1 editWin = new Window1(selectedPerson);
                editWin.ShowDialog();

                LoadPeople();
            }
        }

        private void Menu_Edit_Click(object sender, RoutedEventArgs e) { /* new EditForm().ShowDialog(); */ }
        private void Menu_Types_Click(object sender, RoutedEventArgs e) { /* new TypeForm().ShowDialog(); */ }
        private void Menu_Oplata_Click(object sender, RoutedEventArgs e) { /* new OplataForm().ShowDialog(); */ }


    }
}