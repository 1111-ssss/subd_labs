using Dapper;
using lab3.Model;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace lab3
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
                MessageBox.Show("Не все обязательные поля заполнены (Название типа)!", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            try
            {
                using (var db = new SqlConnection(_connectionString))
                {
                    db.Execute("INSERT INTO TypeTel (TypeTel) VALUES (@name)", new { name });
                }
                txtNewType.Clear();
                LoadTypes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgTypes.SelectedItem is TypeTel selected)
            {
                // Лаб.14: подтверждение удаления модальным окном
                if (!ConfirmDelete.Ask($"Удалить тип \"{selected.TypeTelName}\"?"))
                    return;
                try
                {
                    using (var db = new SqlConnection(_connectionString))
                    {
                        int cnt = db.QuerySingle<int>("SELECT COUNT(*) FROM Tel WHERE IDType = @id", new { id = selected.IDType });
                        if (cnt > 0)
                        {
                            MessageBox.Show("Тип не может быть удален, так как он используется!", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                            return;
                        }
                        db.Execute("DELETE FROM TypeTel WHERE IDType = @id", new { id = selected.IDType });
                    }
                    LoadTypes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Выберите тип для удаления!");
            }
        }
    }
}
