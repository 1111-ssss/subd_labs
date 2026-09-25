using Dapper;
using lab2.Model;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace lab2
{
    public partial class Window3 : Window
    {
        private string _connectionString;

        public Window3()
        {
            DotNetEnv.Env.Load();
            _connectionString = Environment.GetEnvironmentVariable("ConnectionString") ?? throw new Exception("нет строки подключения");
            InitializeComponent();
            LoadTypes();
        }

        private void LoadTypes()
        {
            using (var db = new SqlConnection(_connectionString))
            {
                var types = db.Query<TypeTel>("SELECT IDType, TypeTel AS TypeTelName FROM TypeTel").ToList();
                dgTypes.ItemsSource = types;
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            string name = txtNewType.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введите название типа!");
                return;
            }
            using (var db = new SqlConnection(_connectionString))
            {
                db.Execute("INSERT INTO TypeTel (TypeTel) VALUES (@name)", new { name });
            }
            txtNewType.Clear();
            LoadTypes();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgTypes.SelectedItem is TypeTel selected)
            {
                using (var db = new SqlConnection(_connectionString))
                {
                    int cnt = db.QuerySingle<int>("SELECT COUNT(*) FROM Tel WHERE IDType = @id", new { id = selected.IDType });
                    if (cnt > 0)
                    {
                        MessageBox.Show("Тип используется телефонами!");
                        return;
                    }
                    db.Execute("DELETE FROM TypeTel WHERE IDType = @id", new { id = selected.IDType });
                }
                LoadTypes();
            }
        }
    }
}
