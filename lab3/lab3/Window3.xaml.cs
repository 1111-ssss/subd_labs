using lab3.Model;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace lab3;

public partial class Window3 : Window
{
    private int? _editingId;

    public Window3()
    {
        InitializeComponent();
        SetEditing(false);
        LoadTypes();
    }

    private void LoadTypes() => App.Database(() =>
    {
        using var db = new PhoneBookContext();
        dgTypes.ItemsSource = db.Types.AsNoTracking().OrderBy(t => t.TypeTelName).ToList();
    });

    private void SetEditing(bool editing)
    {
        editor.Visibility = editing ? Visibility.Visible : Visibility.Collapsed;
        btnApply.Visibility = btnCancel.Visibility = editor.Visibility;
        dgTypes.IsEnabled = btnAdd.IsEnabled = btnEdit.IsEnabled = btnDelete.IsEnabled = !editing;
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        _editingId = null;
        txtNewType.Clear();
        SetEditing(true);
        txtNewType.Focus();
    }

    private void BtnEdit_Click(object sender, RoutedEventArgs e)
    {
        if (dgTypes.SelectedItem is not TypeTel selected)
        {
            MessageBox.Show("Выберите тип для изменения.");
            return;
        }
        _editingId = selected.IDType;
        txtNewType.Text = selected.TypeTelName;
        SetEditing(true);
        txtNewType.Focus();
    }

    private void BtnApply_Click(object sender, RoutedEventArgs e)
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
            if (_editingId is int id)
                db.Types.Single(t => t.IDType == id).TypeTelName = name;
            else
                db.Types.Add(new TypeTel { TypeTelName = name });
            db.SaveChanges();
        })) return;
        SetEditing(false);
        LoadTypes();
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e) => SetEditing(false);

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (dgTypes.SelectedItem is not TypeTel selected)
        {
            MessageBox.Show("Выберите тип для удаления.");
            return;
        }
        if (!ConfirmDelete.Ask(this, $"Удалить тип «{selected.TypeTelName}»?")) return;
        if (App.Database(() =>
        {
            using var db = new PhoneBookContext();
            if (db.Phones.Any(p => p.IDType == selected.IDType))
                throw new InvalidOperationException("Тип используется телефонами. Сначала смените их тип.");
            db.Types.Remove(db.Types.Single(t => t.IDType == selected.IDType));
            db.SaveChanges();
        })) LoadTypes();
    }
}
