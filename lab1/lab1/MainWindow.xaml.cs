using Dapper;
using lab1.Model;
using lab1.Persistense.Constants;
using Microsoft.Data.SqlClient;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace lab1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private string _connectionString = DatabaseConfig.ConnectionString;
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

        private void Menu_Edit_Click(object sender, RoutedEventArgs e) { /* new EditForm().ShowDialog(); */ }
        private void Menu_Types_Click(object sender, RoutedEventArgs e) { /* new TypeForm().ShowDialog(); */ }
        private void Menu_Oplata_Click(object sender, RoutedEventArgs e) { /* new OplataForm().ShowDialog(); */ }


    }
}