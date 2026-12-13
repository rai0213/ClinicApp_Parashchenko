namespace ClinicApp.Parashchenko.WPF.Services;

using System.Security.Cryptography;

public static class AuthService
{
    static byte[] Key(string password, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(password, salt, 600000, HashAlgorithmName.SHA256, 32);

    public static User? Login(string login, string password)
    {
        using var c = Db.Open();
        var row = c.QuerySingleOrDefault<AuthRow>("""
            SELECT id, concat_ws(' ',last_name,first_name,middle_name) AS name,
                   role, login, email, password_hash
            FROM users WHERE login=@login OR email=@login
            """, new { login });
        if (row == null) return null;
        var bytes = Convert.FromBase64String(row.PasswordHash);
        if (bytes.Length != 48 || !CryptographicOperations.FixedTimeEquals(bytes[16..], Key(password, bytes[..16]))) return null;
        return new User { Id=row.Id, Name=row.Name, Role=row.Role, Login=row.Login, Email=row.Email };
    }
    private class AuthRow : User { public string PasswordHash { get; set; } = ""; }

    public static void Register(string last, string first, string login, string email, string password)
    {
        if (new[]{last,first,login,email,password}.Any(string.IsNullOrWhiteSpace)
            || login.Contains('@') || !System.Net.Mail.MailAddress.TryCreate(email,out var address)
            || address.Address != email || password.Length < 6)
            throw new InvalidOperationException("Укажите ФИО, логин без @, email и пароль от 6 символов.");
        var salt=RandomNumberGenerator.GetBytes(16);
        string hash=Convert.ToBase64String(salt.Concat(Key(password,salt)).ToArray());
        using var c=Db.Open();
        c.Execute("INSERT INTO users(last_name,first_name,login,email,password_hash) VALUES (@last,@first,@login,@email,@hash)",
            new {last,first,login,email,hash});
    }
}
