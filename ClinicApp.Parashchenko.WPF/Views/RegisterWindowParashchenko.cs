namespace ClinicApp.Parashchenko.WPF.Views;

public class RegisterWindowParashchenko : ClinicWindow
{
    public User? Patient { get; private set; }
    public RegisterWindowParashchenko() : base("Регистрация пациента",660)
    {
        var last=Field("Фамилия");
        var first=Field("Имя");
        var login=Field("Логин");
        var email=Field("Электронная почта");
        var password=new PasswordBox{Padding=new Thickness(7),Margin=new Thickness(5)};
        Add(LabelText("Пароль • от 6 символов"),password,Btn("Зарегистрироваться",()=>{
            AuthService.Register(last.Text.Trim(),first.Text.Trim(),login.Text.Trim(),email.Text.Trim(),password.Password);
            Patient=AuthService.Login(login.Text.Trim(),password.Password);
            DialogResult=Patient!=null;
        },true));
    }
}
