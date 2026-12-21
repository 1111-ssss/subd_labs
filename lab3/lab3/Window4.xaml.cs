using lab3.Model;
using Microsoft.EntityFrameworkCore;
using System.Windows;
using System.Windows.Controls;

namespace lab3;

public partial class Window4 : Window
{
    public Window4()
    {
        InitializeComponent();
        LoadFilterTypes();

        // Начальные значения фильтров: текущий месяц, сумма от 0 до 1000.
        dpFrom.SelectedDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        dpTo.SelectedDate = DateTime.Today;
        txtSumFrom.Text = "0";
        txtSumTo.Text = "1000";
    }

    private void Window4_Loaded(object sender, RoutedEventArgs e) => ApplyFilters();

    private void LoadFilterTypes() => App.Database(() =>
    {
        using var db = new PhoneBookContext();
        cbFilterType.ItemsSource = db.Types.AsNoTracking().OrderBy(t => t.TypeTelName)
            .Select(t => new { t.IDType, t.TypeTelName }).ToList();
        cbFilterType.SelectedIndex = 0;
    });

    // Фильтрация выполняется запросом к представлению View_Oplata_Full.
    private void ApplyFilters()
    {
        if (!IsLoaded) return;
        App.Database(() =>
        {
            using var db = new PhoneBookContext();
            var query = db.PaymentDetails.AsNoTracking().AsQueryable();

            // Задание 1: фильтрация по логическому полю Sex.
            if (rbMale.IsChecked == true)
                query = query.Where(o => o.Sex);
            else if (rbFemale.IsChecked == true)
                query = query.Where(o => !o.Sex);

            // Задание 2: фильтрация по первым буквам текстового поля Family.
            var prefix = txtPrefix.Text.Trim();
            if (chkPrefix.IsChecked == true && prefix.Length > 0)
                query = query.Where(o => o.Family.StartsWith(prefix));

            // Задание 3: фильтрация по диапазону дат.
            if (chkDate.IsChecked == true &&
                dpFrom.SelectedDate is DateTime from && dpTo.SelectedDate is DateTime to)
                query = query.Where(o => o.Date_Start >= from && o.Date_Start <= to);

            // Задание 4: фильтрация по числовому полю (сумма к оплате) в диапазоне.
            if (chkSum.IsChecked == true)
            {
                if (decimal.TryParse(txtSumFrom.Text, out var sumFrom))
                    query = query.Where(o => o.AbonentPlata + o.Stoimost_Min * o.Kol_Min >= sumFrom);
                if (decimal.TryParse(txtSumTo.Text, out var sumTo))
                    query = query.Where(o => o.AbonentPlata + o.Stoimost_Min * o.Kol_Min <= sumTo);
            }

            // Задание 5: фильтрация по подстановочному полю IDType.
            if (chkType.IsChecked == true && cbFilterType.SelectedValue is int typeId)
                query = query.Where(o => o.IDType == typeId);

            // Живой поиск по фамилии: фильтр действует сразу при вводе текста.
            var live = txtLive.Text.Trim();
            if (live.Length > 0)
                query = query.Where(o => o.Family.StartsWith(live));

            dgOplataFull.ItemsSource = query.OrderBy(o => o.Family).ThenBy(o => o.Number).ToList();
        });
    }

    private void Filter_Changed(object sender, RoutedEventArgs e) => ApplyFilters();

    private void FilterText_Changed(object sender, TextChangedEventArgs e) => ApplyFilters();

    private void FilterType_Changed(object sender, SelectionChangedEventArgs e) => ApplyFilters();
}
