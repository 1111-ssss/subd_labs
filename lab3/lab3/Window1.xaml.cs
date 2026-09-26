using Dapper;
using lab3.Model;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace lab3
{
    public partial class Window1 : Window
    {
        private List<Person> _people;
        private List<TypeTel> _types = new();
        private int _currentIndex;
        private Person _currentPerson;
        private string _connectionString;

        public Window1(Person person, List<Person> people = null)
        {
            DotNetEnv.Env.Load();
            _connectionString = Environment.GetEnvironmentVariable("ConnectionString") ?? throw new Exception("нет строки подключения");
            InitializeComponent();
            _people = (people == null || people.Count == 0) ? new List<Person> { person } : people;
            _currentIndex = _people.FindIndex(p => p.IDPeople == person.IDPeople);
            if (_currentIndex < 0)
                _currentIndex = 0;
            _currentPerson = _people[_currentIndex];
            LoadData();
        }

        private void LoadData()
        {
            txtFamily.Text = _currentPerson.Family;
            txtName.Text = _currentPerson.Name;
            txtSecName.Text = _currentPerson.SecName;
            txtBirthday.Text = _currentPerson.Birthday.ToShortDateString();
            txtNotes.Text = _currentPerson.Notes;
            chkSex.IsChecked = _currentPerson.Sex;
            Title = $"Телефонная книжка - {_currentPerson.Family} {_currentPerson.Name} ({_currentIndex + 1}/{_people.Count})";

            using (var db = new SqlConnection(_connectionString))
            {
                _types = db.Query<TypeTel>("SELECT IDType, TypeTel AS TypeTelName FROM TypeTel").ToList();
                colType.ItemsSource = _types;
                var phones = db.Query<Telephone>(
                    "SELECT * FROM View_Tel_Details WHERE IDPeople = @id",
                    new { id = _currentPerson.IDPeople }).ToList();
                dgPhones.ItemsSource = phones;
            }
        }

        private void BtnPrev_Click(object sender, RoutedEventArgs e)
        {
            if (_people == null || _people.Count == 0)
                return;
            dgPhones.CommitEdit(System.Windows.Controls.DataGridEditingUnit.Row, true);
            dgPhones.CancelEdit();
            if (_currentIndex > 0)
                _currentIndex--;
            else
                _currentIndex = _people.Count - 1;
            _currentPerson = _people[_currentIndex];
            LoadData();
        }

        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            if (_people == null || _people.Count == 0)
                return;
            dgPhones.CommitEdit(System.Windows.Controls.DataGridEditingUnit.Row, true);
            dgPhones.CancelEdit();
            if (_currentIndex < _people.Count - 1)
                _currentIndex++;
            else
                _currentIndex = 0;
            _currentPerson = _people[_currentIndex];
            LoadData();
        }

        private void BtnAddPhone_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int typeId = _types.Count > 0 ? _types[0].IDType : 1;
                using (var db = new SqlConnection(_connectionString))
                {
                    db.Execute("INSERT INTO Tel (IDPeople, Number, IDType) VALUES (@IDPeople, @Number, @IDType)",
                        new { IDPeople = _currentPerson.IDPeople, Number = "000", IDType = typeId });
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnSavePhones_Click(object sender, RoutedEventArgs e)
        {
            if (dgPhones.ItemsSource is List<Telephone> phones)
            {
                // Лаб.14: проверка обязательных полей перед сохранением
                if (phones.Any(p => string.IsNullOrWhiteSpace(p.Number)))
                {
                    MessageBox.Show("Не все обязательные поля заполнены (Номер телефона)!", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                try
                {
                    using (var db = new SqlConnection(_connectionString))
                    {
                        foreach (var phone in phones)
                        {
                            db.Execute(@"UPDATE Tel SET Number = @Number, AbonentPlata = @AbonentPlata, Stoimost_Min = @Stoimost_Min, IDType = @IDType WHERE IDTel = @IDTel", phone);
                        }
                    }
                    MessageBox.Show("Сохранено");
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnDeletePhone_Click(object sender, RoutedEventArgs e)
        {
            if (dgPhones.SelectedItem is Telephone selectedPhone)
            {
                // Лаб.14: подтверждение удаления модальным окном
                if (!ConfirmDelete.Ask($"Удалить телефон {selectedPhone.Number}?"))
                    return;
                try
                {
                    using (var db = new SqlConnection(_connectionString))
                    {
                        db.Execute("DELETE FROM Oplata WHERE IDTel = @ID; DELETE FROM Tel WHERE IDTel = @ID", new
                        {
                            ID = selectedPhone.IDTel,
                        });
                    }
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите телефон для удаления!");
            }
        }

    }
}

