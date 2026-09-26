using Dapper;
using lab3.Model;
using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace lab3
{
    public partial class MainWindow : Window
    {
        private List<Person> _people;
        private string _connectionString;

        public MainWindow()
        {
            DotNetEnv.Env.Load();
            _connectionString = Environment.GetEnvironmentVariable("ConnectionString") ?? throw new Exception("нет строки подключения");
            InitializeComponent();
            LoadPeople();
        }

        private void LoadPeople()
        {
            using (var db = new SqlConnection(_connectionString))
            {
                try
                {
                    _people = db.Query<Person>("SELECT * FROM People").ToList();
                    dgPeople.ItemsSource = _people;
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
                try
                {
                    using (var db = new SqlConnection(_connectionString))
                    {
                        var phones = db.Query<Telephone>(
                            "SELECT * FROM View_Tel_Details WHERE IDPeople = @id",
                            new { id = selectedPerson.IDPeople }
                        ).ToList();

                        dgPhones.ItemsSource = phones;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void dgPeople_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (dgPeople.SelectedItem is Person selectedPerson)
            {
                Window1 editWin = new Window1(selectedPerson, _people);
                editWin.ShowDialog();
                LoadPeople();
            }
        }

        private void BtnEditPhones_Click(object sender, RoutedEventArgs e)
        {
            if (dgPeople.SelectedItem is Person selectedPerson)
            {
                Window1 editWin = new Window1(selectedPerson, _people);
                editWin.ShowDialog();
                LoadPeople();
            }
            else
            {
                MessageBox.Show("Выберите человека!");
            }
        }

        private void Menu_Edit_Click(object sender, RoutedEventArgs e)
        {
            if (dgPeople.SelectedItem is Person selectedPerson)
            {
                Window2 contactsWin = new Window2(selectedPerson, _people);
                contactsWin.ShowDialog();
                LoadPeople();
            }
            else
            {
                MessageBox.Show("Выберите человека!");
            }
        }
        private void Menu_Types_Click(object sender, RoutedEventArgs e)
        {
            Window3 typesWin = new Window3();
            typesWin.ShowDialog();
        }
        private void Menu_Oplata_Click(object sender, RoutedEventArgs e)
        {
            Window4 oplataWin = new Window4();
            oplataWin.ShowDialog();
        }


    }
}