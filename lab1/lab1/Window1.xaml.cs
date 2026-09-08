using Dapper;
using lab1.Model;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace lab1
{
    /// <summary>
    /// Логика взаимодействия для Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        private Person _currentPerson;
        private string _connectionString = Environment.GetEnvironmentVariable("ConnectionString") ?? throw new Exception("нет строки подключения");

        public Window1(Person person)
        {
            InitializeComponent();
            _currentPerson = person;
            LoadData();
        }

        private void LoadData()
        {
            txtFamily.Text = _currentPerson.Family;
            txtName.Text = _currentPerson.Name;
            txtSecName.Text = _currentPerson.SecName;
            txtBirthday.Text = _currentPerson.Birthday.ToShortDateString();
            txtNotes.Text = _currentPerson.Notes;

            using (var db = new SqlConnection(_connectionString))
            {
                var phones = db.Query<Telephone>("SELECT * FROM Tel WHERE IDPeople = @id", new { id = _currentPerson.IDPeople }).ToList();
                dgPhones.ItemsSource = phones;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            _currentPerson.Family = txtFamily.Text;
            _currentPerson.Name = txtName.Text;
            _currentPerson.SecName = txtSecName.Text;

            if (DateTime.TryParse(txtBirthday.Text, out DateTime newDate))
            {
                _currentPerson.Birthday = newDate;
            }

            _currentPerson.Sex = (chkSex.IsChecked == true) ? true : false;
            _currentPerson.Notes = txtNotes.Text;

            using (var db = new SqlConnection(_connectionString))
            {
                string sql = @"UPDATE People 
                       SET Family = @Family, 
                           Name = @Name, 
                           SecName = @SecName, 
                           Birthday = @Birthday, 
                           Sex = @Sex, 
                           Notes = @Notes 
                       WHERE IDPeople = @IDPeople";

                db.Execute(sql, _currentPerson);
            }

            MessageBox.Show("Данные успешно сохранены!");
            this.Close(); 
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}

