using Npgsql;

namespace ClinicApp.Parashchenko.WPF.Data   
{
    public static partial class Db
    {
        
        static partial void ConfigureLocal(ref string connection);

        private static string ConnectionString
        {
            get
            {
                string connection = "Host=localhost;Port=5432;Database=clinic_parashchenko;Username=postgres";
                ConfigureLocal(ref connection);
                return Environment.GetEnvironmentVariable("CLINIC_DB") ?? connection;
            }
        }

        public static NpgsqlConnection Open()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        public static bool TestConnection()
        {
            try
            {
                using var conn = Open();
                using var cmd = new NpgsqlCommand("SELECT 1", conn);
                return cmd.ExecuteScalar() is 1;
            }
            catch
            {
                return false;
            }
        }
    }
}

