using lab2.Model;
using Microsoft.EntityFrameworkCore;
using System.Windows;

namespace lab2;

public partial class Window4 : Window
{
    public Window4()
    {
        InitializeComponent();
        LoadData();
    }

    private void LoadData() => App.Database(() =>
    {
        using var db = new PhoneBookContext();
        dgOplataFull.ItemsSource = db.PaymentDetails.AsNoTracking()
            .OrderBy(o => o.Family).ThenBy(o => o.Number).ToList();
    });
}
