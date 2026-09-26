using System.Windows;

namespace lab3
{
    // Модальное окно подтверждения удаления (лаб.14, часть I, пункт VI).
    // Использование: if (ConfirmDelete.Ask("...")) { /* удалять */ }
    public partial class ConfirmDelete : Window
    {
        public static bool Confirmed = false;

        public ConfirmDelete(string question)
        {
            InitializeComponent();
            txtQuestion.Text = question;
            Confirmed = false;
        }

        private void BtnYes_Click(object sender, RoutedEventArgs e)
        {
            Confirmed = true;
            Close();
        }

        private void BtnNo_Click(object sender, RoutedEventArgs e)
        {
            Confirmed = false;
            Close();
        }

        public static bool Ask(string question)
        {
            new ConfirmDelete(question).ShowDialog();
            return Confirmed;
        }
    }
}
