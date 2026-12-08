using System.Configuration;
using System.Data;
using System.Windows;

namespace lab2
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            var culture = System.Globalization.CultureInfo.GetCultureInfo("ru-RU");
            System.Globalization.CultureInfo.DefaultThreadCurrentCulture = culture;
            System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = culture;
            FrameworkElement.LanguageProperty.OverrideMetadata(typeof(FrameworkElement),
                new FrameworkPropertyMetadata(System.Windows.Markup.XmlLanguage.GetLanguage("ru-RU")));
            base.OnStartup(e);
        }
        public static bool Database(Action action)
        {
            try
            {
                action();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Операция не выполнена. Проверьте .env, доступность SQL Server и выполнение database.sql.\n" +
                    ex.GetBaseException().Message, "Ошибка работы с данными", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }

}
