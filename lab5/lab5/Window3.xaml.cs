using lab5.Model;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace lab5;

public partial class Window3 : Window
{
    public Window3()
    {
        InitializeComponent();
        LoadTypes();
    }

    private void LoadTypes() => App.Database(() =>
    {
        using var db = new PhoneBookContext();
        dgTypes.ItemsSource = db.Types.AsNoTracking().OrderBy(t => t.TypeTelName).ToList();
    });

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        string name = txtNewType.Text.Trim();
        if (name.Length == 0 || name.Length > 50)
        {
            MessageBox.Show("Введите название типа от 1 до 50 символов.");
            return;
        }
        if (!App.Database(() =>
        {
            using var db = new PhoneBookContext();
            db.Types.Add(new TypeTel { TypeTelName = name });
            db.SaveChanges();
        })) return;
        txtNewType.Clear();
        LoadTypes();
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (dgTypes.SelectedItem is not TypeTel selected) return;
        if (MessageBox.Show("Удалить выбранный тип?", "Подтверждение",
            MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;
        App.Database(() =>
        {
            using var db = new PhoneBookContext();
            if (db.Phones.Any(p => p.IDType == selected.IDType))
            {
                MessageBox.Show("Тип используется телефонами и не может быть удалён.");
                return;
            }
            db.Types.Remove(db.Types.Single(t => t.IDType == selected.IDType));
            db.SaveChanges();
        });
        LoadTypes();
    }
}
