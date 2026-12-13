using ClinicApp.Parashchenko.WPF.Services;
using System.Windows;
using System.Windows.Controls;

namespace ClinicApp.Parashchenko.WPF.Views
{
    public partial class LoginWindowParashchenko : Window
    {
        public LoginWindowParashchenko()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            // 1. Берём текст из полей
            string login = LoginTextBox.Text;
            string password = PasswordBox.Password;

            // 2. Проверяем, не пустые ли поля
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                ErrorText.Text = "Заполните все поля!";
                return;
            }

            Try(() =>
            {
                var user = AuthService.Login(login.Trim(), password);
                if (user == null) ErrorText.Text = "Неверный логин или пароль";
                else Enter(user);
            });
        }

        private void Register_Click(object sender,RoutedEventArgs e) => Try(() =>
        {
            var form=new RegisterWindowParashchenko { Owner=this };
            if(form.ShowDialog()==true) Enter(form.Patient);
        });
        private void Guest_Click(object sender,RoutedEventArgs e) => Try(()=>Enter(null));
        private void Enter(User? user)
        {
            App.CurrentUser=user;
            var main=new MainWindowParashchenko();
            Application.Current.MainWindow=main;
            main.Show();
            Close();
        }
    }
}
