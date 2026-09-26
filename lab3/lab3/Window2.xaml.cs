using Dapper;
using lab3.Model;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace lab3
{
    public partial class Window2 : Window
    {
        private List<Person> _people;
        private int _currentIndex;
        private Person _currentPerson;
        private string _connectionString;

        public Window2(Person person, List<Person> people = null)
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
            Title = $"Редактирование контактов - {_currentPerson.Family} {_currentPerson.Name} ({_currentIndex + 1}/{_people.Count})";

            using (var db = new SqlConnection(_connectionString))
            {
                var phones = db.Query<Telephone>(
                    "SELECT * FROM View_Tel_Details WHERE IDPeople = @id",
                    new { id = _currentPerson.IDPeople }).ToList();
                dgPhones.ItemsSource = phones;
            }
        }

        private void CollectInputs()
        {
            _currentPerson.Family = txtFamily.Text;
            _currentPerson.Name = txtName.Text;
            _currentPerson.SecName = txtSecName.Text;
            if (DateTime.TryParse(txtBirthday.Text, out DateTime d))
                _currentPerson.Birthday = d;
            _currentPerson.Sex = chkSex.IsChecked == true;
            _currentPerson.Notes = txtNotes.Text;
        }

        private void BtnPrev_Click(object sender, RoutedEventArgs e)
        {
            if (_people == null || _people.Count == 0)
                return;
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
            if (_currentIndex < _people.Count - 1)
                _currentIndex++;
            else
                _currentIndex = 0;
            _currentPerson = _people[_currentIndex];
            LoadData();
        }

        private void BtnSavePerson_Click(object sender, RoutedEventArgs e)
        {
            // Лаб.14: проверка обязательных полей перед сохранением
            if (string.IsNullOrWhiteSpace(txtFamily.Text) || string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Не все обязательные поля заполнены (Фамилия и Имя)!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            CollectInputs();
            try
            {
                using (var db = new SqlConnection(_connectionString))
                {
                    db.Execute(@"UPDATE People SET Family = @Family, Name = @Name, SecName = @SecName, Birthday = @Birthday, Sex = @Sex, Notes = @Notes WHERE IDPeople = @IDPeople", _currentPerson);
                }
                _people[_currentIndex] = _currentPerson;
                MessageBox.Show("Сохранено");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnAddPerson_Click(object sender, RoutedEventArgs e)
        {
            // Задание 2 (лаб.13): значение по умолчанию для Notes.
            // То же значение задано в БД: DEFAULT 'Сотрудник организации' (см. database.sql).
            const string defaultNotes = "Сотрудник организации";
            try
            {
                using (var db = new SqlConnection(_connectionString))
                {
                    int newId = db.QuerySingle<int>(@"INSERT INTO People (Family, Name, SecName, Birthday, Sex, Notes) VALUES (@Family, @Name, @SecName, @Birthday, @Sex, @Notes); SELECT CAST(SCOPE_IDENTITY() as int);",
                        new { Family = "Новый", Name = "Человек", SecName = "", Birthday = DateTime.Today, Sex = false, Notes = defaultNotes });
                    var created = new Person { IDPeople = newId, Family = "Новый", Name = "Человек", SecName = "", Birthday = DateTime.Today, Sex = false, Notes = defaultNotes };
                    _people.Add(created);
                    _currentIndex = _people.Count - 1;
                    _currentPerson = created;
                }
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDeletePerson_Click(object sender, RoutedEventArgs e)
        {
            // Лаб.14: подтверждение удаления модальным окном
            if (!ConfirmDelete.Ask($"Удалить {_currentPerson.Family} {_currentPerson.Name} и все его телефоны?"))
                return;
            try
            {
                int id = _currentPerson.IDPeople;
                using (var db = new SqlConnection(_connectionString))
                {
                    db.Execute("DELETE FROM Oplata WHERE IDTel IN (SELECT IDTel FROM Tel WHERE IDPeople = @id)", new { id });
                    db.Execute("DELETE FROM Tel WHERE IDPeople = @id", new { id });
                    db.Execute("DELETE FROM People WHERE IDPeople = @id", new { id });
                }
                _people.RemoveAt(_currentIndex);
                if (_people.Count == 0)
                {
                    MessageBox.Show("Список пуст");
                    Close();
                    return;
                }
                if (_currentIndex >= _people.Count)
                    _currentIndex = _people.Count - 1;
                _currentPerson = _people[_currentIndex];
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
