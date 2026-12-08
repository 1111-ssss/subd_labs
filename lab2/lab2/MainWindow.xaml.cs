using lab2.Model;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;

namespace lab2;

public partial class MainWindow : Window
{
    private List<Person> _people = new();

    public MainWindow()
    {
        InitializeComponent();
        LoadPeople();
    }

    private void LoadPeople() => App.Database(() =>
    {
        using var db = new PhoneBookContext();
        _people = db.People.AsNoTracking().OrderBy(p => p.Family).ThenBy(p => p.IDPeople).ToList();
        dgPeople.ItemsSource = _people;
        dgPhones.ItemsSource = null;
        if (_people.Count > 0) dgPeople.SelectedIndex = 0;
    });

    private void dgPeople_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        dgPhones.ItemsSource = null;
        if (dgPeople.SelectedItem is Person person)
            App.Database(() =>
            {
                using var db = new PhoneBookContext();
                dgPhones.ItemsSource = db.LoadPhones(person.IDPeople);
            });
    }

    private void dgPeople_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        => BtnEditPhones_Click(sender, e);

    private void BtnEditPhones_Click(object sender, RoutedEventArgs e)
    {
        if (dgPeople.SelectedItem is not Person person)
        {
            MessageBox.Show("Выберите человека.");
            return;
        }
        new Window1(person, _people) { Owner = this }.ShowDialog();
        LoadPeople();
    }

    private void Menu_Edit_Click(object sender, RoutedEventArgs e)
    {
        new Window2(dgPeople.SelectedItem as Person, _people) { Owner = this }.ShowDialog();
        LoadPeople();
    }

    private void Menu_Types_Click(object sender, RoutedEventArgs e)
    {
        new Window3 { Owner = this }.ShowDialog();
        LoadPeople();
    }

    private void Menu_Oplata_Click(object sender, RoutedEventArgs e)
        => new Window4 { Owner = this }.ShowDialog();
}
