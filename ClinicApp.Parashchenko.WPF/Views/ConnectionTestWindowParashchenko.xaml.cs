using System.Windows;
using ClinicApp.Parashchenko.WPF.Data;   // ← правильный namespace

namespace ClinicApp.Parashchenko.WPF.Views
{
    public partial class ConnectionTestWindowParashchenko : Window
    {
        public ConnectionTestWindowParashchenko()
        {
            InitializeComponent();
        }

        private void OnTestClick(object sender, RoutedEventArgs e)
        {
            bool ok = Db.TestConnection();

            if (ok)
            {
                ResultText.Text = "OK — подключение работает!";
                ResultText.Foreground = System.Windows.Media.Brushes.Green;
            }
            else
            {
                ResultText.Text = "Ошибка подключения!\nПроверь строку в Db.cs";
                ResultText.Foreground = System.Windows.Media.Brushes.Red;
            }
        }
    }
}