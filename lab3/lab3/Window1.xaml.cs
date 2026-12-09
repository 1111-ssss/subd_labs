using lab3.Model;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;

namespace lab3;

public partial class Window1 : Window
{
    private readonly List<Person> _people;
    private List<TypeTel> _types = new();
    private int _currentIndex;
    private Person Current => _people[_currentIndex];

    public Window1(Person person, List<Person>? people = null)
    {
        InitializeComponent();
        _people = people is { Count: > 0 } ? people : new List<Person> { person };
        _currentIndex = Math.Max(0, _people.FindIndex(p => p.IDPeople == person.IDPeople));
        LoadData();
    }

    private void LoadData()
    {
        txtFamily.Text = Current.Family;
        txtName.Text = Current.Name;
        txtSecName.Text = Current.SecName;
        txtBirthday.Text = Current.Birthday?.ToString("dd.MM.yyyy") ?? "";
        txtNotes.Text = Current.Notes;
        chkSex.IsChecked = Current.Sex;
        Title = $"Телефоны — {Current.Family} {Current.Name} ({_currentIndex + 1}/{_people.Count})";
        App.Database(() =>
        {
            using var db = new PhoneBookContext();
            _types = db.Types.AsNoTracking().OrderBy(t => t.TypeTelName).ToList();
            colType.ItemsSource = _types;
            dgPhones.ItemsSource = db.LoadPhones(Current.IDPeople);
        });
    }

    private bool SavePhones()
    {
        if (!dgPhones.CommitEdit(DataGridEditingUnit.Cell, true) ||
            !dgPhones.CommitEdit(DataGridEditingUnit.Row, true))
        {
            MessageBox.Show("Исправьте значения в таблице перед сохранением.");
            return false;
        }
        if (dgPhones.ItemsSource is not List<Telephone> phones) return false;
        if (phones.Any(p => string.IsNullOrWhiteSpace(p.Number) || p.Number.Length > 20 ||
            p.AbonentPlata < 0 || p.Stoimost_Min < 0 || !_types.Any(t => t.IDType == p.IDType)))
        {
            MessageBox.Show("Введите номер до 20 символов, выберите тип и укажите неотрицательные суммы.");
            return false;
        }
        return App.Database(() =>
        {
            using var db = new PhoneBookContext();
            foreach (var phone in phones)
            {
                var stored = db.Phones.Single(p => p.IDTel == phone.IDTel && p.IDPeople == Current.IDPeople);
                stored.Number = phone.Number.Trim();
                stored.IDType = phone.IDType;
                stored.AbonentPlata = phone.AbonentPlata;
                stored.Stoimost_Min = phone.Stoimost_Min;
            }
            db.SaveChanges();
        });
    }

    private void BtnPrev_Click(object sender, RoutedEventArgs e)
    {
        if (!SavePhones()) return;
        _currentIndex = (_currentIndex + _people.Count - 1) % _people.Count;
        LoadData();
    }

    private void BtnNext_Click(object sender, RoutedEventArgs e)
    {
        if (!SavePhones()) return;
        _currentIndex = (_currentIndex + 1) % _people.Count;
        LoadData();
    }

    private void BtnAddPhone_Click(object sender, RoutedEventArgs e)
    {
        if (_types.Count == 0)
        {
            MessageBox.Show("Сначала добавьте тип телефона в справочник.");
            return;
        }
        if (!SavePhones()) return;
        if (App.Database(() =>
        {
            using var db = new PhoneBookContext();
            db.Phones.Add(new Telephone { IDPeople = Current.IDPeople, Number = "000", IDType = _types[0].IDType });
            db.SaveChanges();
        })) LoadData();
    }

    private void BtnSavePhones_Click(object sender, RoutedEventArgs e)
    {
        if (!SavePhones()) return;
        MessageBox.Show("Сохранено.");
        LoadData();
    }

    private void BtnDeletePhone_Click(object sender, RoutedEventArgs e)
    {
        if (dgPhones.SelectedItem is not Telephone phone) return;
        if (!ConfirmDelete.Ask(this, $"Удалить телефон {phone.Number} и все его оплаты?")) return;
        if (!SavePhones()) return;
        if (App.Database(() =>
        {
            using var db = new PhoneBookContext();
            db.Payments.RemoveRange(db.Payments.Where(o => o.IDTel == phone.IDTel));
            db.Phones.Remove(db.Phones.Single(p => p.IDTel == phone.IDTel));
            db.SaveChanges();
        })) LoadData();
    }

    private void BtnCancelPhones_Click(object sender, RoutedEventArgs e)
    {
        dgPhones.CancelEdit(DataGridEditingUnit.Cell);
        dgPhones.CancelEdit(DataGridEditingUnit.Row);
        LoadData();
    }
}
