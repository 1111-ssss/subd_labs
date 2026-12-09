using lab3.Model;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace lab3;

public partial class Window4 : Window
{
    private int? _editingId;

    public Window4()
    {
        InitializeComponent();
        SetEditing(false);
        LoadData();
    }

    private void LoadData() => App.Database(() =>
    {
        using var db = new PhoneBookContext();
        dgOplataFull.ItemsSource = db.PaymentDetails.AsNoTracking()
            .OrderBy(o => o.Family).ThenBy(o => o.Number).ToList();
        cbPhone.ItemsSource = (from phone in db.Phones.AsNoTracking()
                              join person in db.People on phone.IDPeople equals person.IDPeople
                              orderby person.Family, phone.Number
                              select new { phone.IDTel, Caption = person.Family + " " + person.Name + " — " + phone.Number }).ToList();
    });

    private void SetEditing(bool editing)
    {
        editor.Visibility = editing ? Visibility.Visible : Visibility.Collapsed;
        btnApply.Visibility = btnCancel.Visibility = editor.Visibility;
        dgOplataFull.IsEnabled = btnAdd.IsEnabled = btnEdit.IsEnabled = btnDelete.IsEnabled = !editing;
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        if (cbPhone.Items.Count == 0)
        {
            MessageBox.Show("Сначала добавьте контакт и телефон.");
            return;
        }
        _editingId = null;
        cbPhone.SelectedIndex = 0;
        dateStart.SelectedDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        dateEnd.SelectedDate = DateTime.Today;
        txtMinutes.Text = "0";
        SetEditing(true);
    }

    private void BtnEdit_Click(object sender, RoutedEventArgs e)
    {
        if (dgOplataFull.SelectedItem is not OplataFull selected)
        {
            MessageBox.Show("Выберите оплату для изменения.");
            return;
        }
        _editingId = selected.IDOplata;
        cbPhone.SelectedValue = selected.IDTel;
        dateStart.SelectedDate = selected.Date_Start;
        dateEnd.SelectedDate = selected.Date_End;
        txtMinutes.Text = selected.Kol_Min.ToString();
        SetEditing(true);
    }

    private void BtnApply_Click(object sender, RoutedEventArgs e)
    {
        var phoneId = cbPhone.SelectedValue as int?;
        var error = PaymentInput.Error(phoneId, dateStart.SelectedDate, dateEnd.SelectedDate, txtMinutes.Text);
        if (error != null)
        {
            MessageBox.Show(error, "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (!App.Database(() =>
        {
            using var db = new PhoneBookContext();
            if (!db.Phones.Any(t => t.IDTel == phoneId!.Value))
                throw new InvalidOperationException("Телефон больше не существует. Обновите окно.");
            var payment = _editingId is int id
                ? db.Payments.Single(o => o.IDOplata == id) : new Oplata();
            payment.IDTel = phoneId!.Value;
            payment.Date_Start = dateStart.SelectedDate;
            payment.Date_End = dateEnd.SelectedDate;
            payment.Kol_Min = int.Parse(txtMinutes.Text);
            if (_editingId == null) db.Payments.Add(payment);
            db.SaveChanges();
        })) return;
        SetEditing(false);
        LoadData();
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e) => SetEditing(false);

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (dgOplataFull.SelectedItem is not OplataFull selected)
        {
            MessageBox.Show("Выберите оплату для удаления.");
            return;
        }
        if (!ConfirmDelete.Ask(this, $"Удалить оплату телефона {selected.Number} за {selected.Date_Start:dd.MM.yyyy}?")) return;
        if (App.Database(() =>
        {
            using var db = new PhoneBookContext();
            db.Payments.Remove(db.Payments.Single(o => o.IDOplata == selected.IDOplata));
            db.SaveChanges();
        })) LoadData();
    }
}
