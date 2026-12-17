using System.Data;
using Npgsql;

namespace Responsi
{
    public class Db
    {
        // Samakan port, password, dan nama database dengan pgAdmin.
        private static string cs = "Host=localhost;Port=5432;Username=postgres;" +
                                   "Password=informatika;Database=reponsi-eja";

        public static DataTable Get(string sql, params (string k, object v)[] ps)
        {
            using var conn = new NpgsqlConnection(cs);
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            foreach (var p in ps)
                cmd.Parameters.AddWithValue(p.k, p.v);
            var dt = new DataTable();
            dt.Load(cmd.ExecuteReader());
            return dt;
        }

        // Untuk fungsi yang mengembalikan 1 (berhasil) atau 0 (gagal).
        public static bool Run(string sql, params (string k, object v)[] ps)
        {
            return Convert.ToInt32(Get(sql, ps).Rows[0][0]) == 1;
        }
    }
}
