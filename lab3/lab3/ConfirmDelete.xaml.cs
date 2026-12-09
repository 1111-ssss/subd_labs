using System.Windows;

namespace lab3
{
    public partial class ConfirmDelete : Window
    {
        public ConfirmDelete(string question)
        {
            InitializeComponent();
            txtQuestion.Text = question;
        }

        private void BtnYes_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void BtnNo_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        public static bool Ask(Window owner, string question)
        {
            return new ConfirmDelete(question) { Owner = owner }.ShowDialog() == true;
        }
    }
}
