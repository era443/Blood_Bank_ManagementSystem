using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace Blood_Bank_ManagementSystem
{
    public static class StockRepository
    {
        public static Dictionary<string, int> GetAll()
        {
            var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT BloodGroup, Units FROM Stock";
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        dict[r["BloodGroup"] as string] = (int)r["Units"];
                    }
                }
            }
            return dict;
        }

        public static void Update(string bloodGroup, int units)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE Stock SET Units=@Units WHERE BloodGroup=@BloodGroup";
                cmd.Parameters.AddWithValue("@Units", units);
                cmd.Parameters.AddWithValue("@BloodGroup", bloodGroup);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
