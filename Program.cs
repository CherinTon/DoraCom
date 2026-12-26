using Npgsql;

namespace DoraCom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var connStr = "Host=localhost;Port=1404;Database=DoraCom;Username=postgres;Password=1404";

            using var conn = new NpgsqlConnection(connStr);
            conn.Open();

            using var cmd = new NpgsqlCommand("Select staff_id, ho_ten, chuc_vu from Dora_employ", conn);
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                Console.WriteLine($"{rd.GetString(0)} - {rd.GetString(1)} - {rd.GetString(2)}");
            }
            Console.ReadLine();
        }
    }
}
