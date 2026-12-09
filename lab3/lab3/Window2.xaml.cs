using lab3.Model;
using System.Globalization;
using System.Windows;

namespace lab3;

public partial class Window2 : Window
{
    private readonly List<Person> _people;
    private int _currentIndex;
    private Person? _draft;
    private Person? Current => _people.Count == 0 ? null : _people[_currentIndex];

    public Window2(Person? person, List<Person> people)
    {
        InitializeComponent();
        _people = people;
        _currentIndex = Math.Max(0, people.FindIndex(p => p.IDPeople == person?.IDPeople));
        LoadData();
    }

    private void LoadData()
    {
        var displayed = _draft ?? Current;
        txtFamily.Text = displayed?.Family ?? "";
        txtName.Text = displayed?.Name ?? "";
        txtSecName.Text = displayed?.SecName ?? "";
        txtBirthday.Text = displayed?.Birthday?.ToString("dd.MM.yyyy") ?? "";
        txtNotes.Text = displayed?.Notes ?? "";
        chkSex.IsChecked = displayed?.Sex ?? false;
        btnPrev.IsEnabled = btnNext.IsEnabled = btnAdd.IsEnabled = btnDelete.IsEnabled = _draft == null;
        Title = $"Редактирование контактов ({(Current == null ? 0 : _currentIndex + 1)}/{_people.Count})";
        dgPhones.ItemsSource = null;
        if (_draft == null && Current != null) App.Database(() =>
        {
            using var db = new PhoneBookContext();
            dgPhones.ItemsSource = db.LoadPhones(Current.IDPeople);
        });
    }

    private bool SavePerson()
    {
        if (Current == null && _draft == null) return true;
        DateTime? birthday = null;
        if (!string.IsNullOrWhiteSpace(txtBirthday.Text))
        {
            if (!DateTime.TryParseExact(txtBirthday.Text.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var date) || date > DateTime.Today)
            {
                MessageBox.Show("Введите дату рождения в формате дд.мм.гггг, не позднее сегодняшней, или оставьте поле пустым.");
                return false;
            }
            birthday = date;
        }
        if (string.IsNullOrWhiteSpace(txtFamily.Text) || string.IsNullOrWhiteSpace(txtName.Text) ||
            txtFamily.Text.Length > 50 || txtName.Text.Length > 50 || txtSecName.Text.Length > 50 || txtNotes.Text.Length > 200)
        {
            MessageBox.Show("Фамилия и имя обязательны. ФИО — до 50 символов на поле, сведения — до 200.");
            return false;
        }
        return App.Database(() =>
        {
            using var db = new PhoneBookContext();
            var stored = _draft ?? db.People.Single(p => p.IDPeople == Current!.IDPeople);
            if (_draft != null) db.People.Add(stored);
            stored.Family = txtFamily.Text.Trim();
            stored.Name = txtName.Text.Trim();
            stored.SecName = txtSecName.Text.Trim();
            stored.Birthday = birthday;
            stored.Sex = chkSex.IsChecked == true;
            stored.Notes = txtNotes.Text.Trim();
            db.SaveChanges();
            if (_draft != null)
            {
                _people.Add(stored);
                _currentIndex = _people.Count - 1;
                _draft = null;
            }
            else _people[_currentIndex] = stored;
        });
    }

    private void BtnPrev_Click(object sender, RoutedEventArgs e)
    {
        if ((Current == null && _draft == null) || !SavePerson()) return;
        _currentIndex = (_currentIndex + _people.Count - 1) % _people.Count;
        LoadData();
    }

    private void BtnNext_Click(object sender, RoutedEventArgs e)
    {
        if (Current == null || !SavePerson()) return;
        _currentIndex = (_currentIndex + 1) % _people.Count;
        LoadData();
    }

    private void BtnSavePerson_Click(object sender, RoutedEventArgs e)
    {
        if ((Current == null && _draft == null) || !SavePerson()) return;
        MessageBox.Show("Сохранено.");
        LoadData();
    }

    private void BtnAddPerson_Click(object sender, RoutedEventArgs e)
    {
        if (!SavePerson()) return;
        _draft = new Person();
        LoadData();
    }

    private void BtnDeletePerson_Click(object sender, RoutedEventArgs e)
    {
        if (Current == null) return;
        if (!ConfirmDelete.Ask(this, $"Удалить контакт {Current.Family} {Current.Name}, его телефоны и оплаты?")) return;
        if (App.Database(() =>
        {
            using var db = new PhoneBookContext();
            var phones = db.Phones.Where(p => p.IDPeople == Current.IDPeople);
            db.Payments.RemoveRange(db.Payments.Where(o => phones.Select(p => p.IDTel).Contains(o.IDTel)));
            db.Phones.RemoveRange(phones);
            db.People.Remove(db.People.Single(p => p.IDPeople == Current.IDPeople));
            db.SaveChanges();
            _people.RemoveAt(_currentIndex);
            _currentIndex = Math.Max(0, Math.Min(_currentIndex, _people.Count - 1));
        })) LoadData();
    }

    private void BtnCancelPerson_Click(object sender, RoutedEventArgs e)
    {
        _draft = null;
        LoadData();
    }
}
