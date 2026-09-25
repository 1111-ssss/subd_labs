using Dapper;
using lab2.Model;
using Microsoft.Data.SqlClient;
using System.Windows;

namespace lab2
{
    public partial class Window4 : Window
    {
        private string _connectionString;

        public Window4()
        {
            DotNetEnv.Env.Load();
            _connectionString = Environment.GetEnvironmentVariable("ConnectionString") ?? throw new Exception("нет строки подключения");
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            using (var db = new SqlConnection(_connectionString))
            {
                try
                {
                    var data = db.Query<OplataFull>("SELECT * FROM View_Oplata_Full").ToList();
                    dgOplataFull.ItemsSource = data;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки данных (выполните database.sql):\n" + ex.Message);
                }
            }
        }
    }
}
