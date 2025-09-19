using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace Blood_Bank_ManagementSystem
{
    public static class DonorRepository
    {
        public static List<Donor> GetAll()
        {
            var list = new List<Donor>();
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM Donor";
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Donor
                        {
                            Id = (int)r["Id"],
                            FirstName = r["FirstName"] as string,
                            FatherName = r["FatherName"] as string,
                            MotherName = r["MotherName"] as string,
                            DateOfBirth = r["DateOfBirth"] == DBNull.Value ? DateTime.MinValue : (DateTime)r["DateOfBirth"],
                            Email = r["Email"] as string,
                            Mobile = r["Mobile"] as string,
                            Gender = r["Gender"] as string,
                            City = r["City"] as string,
                            BloodGroup = r["BloodGroup"] as string,
                            Address = r["Address"] as string
                        });
                    }
                }
            }
            return list;
        }

        // Returns: for insert -> newly created Id (>0), for update -> number of rows affected (>0), on failure -> -1
        public static int AddOrUpdate(Donor d)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                using (var cmd = conn.CreateCommand())
                {
                    if (d.Id > 0)
                    {
                        cmd.CommandText = @"UPDATE Donor SET FirstName=@FirstName, FatherName=@FatherName, MotherName=@MotherName, DateOfBirth=@DateOfBirth, Email=@Email, Mobile=@Mobile, Gender=@Gender, City=@City, BloodGroup=@BloodGroup, Address=@Address WHERE Id=@Id";
                        cmd.Parameters.AddWithValue("@Id", d.Id);
                        cmd.Parameters.AddWithValue("@FirstName", d.FirstName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@FatherName", d.FatherName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@MotherName", d.MotherName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@DateOfBirth", d.DateOfBirth == DateTime.MinValue ? (object)DBNull.Value : d.DateOfBirth);
                        cmd.Parameters.AddWithValue("@Email", d.Email ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Mobile", d.Mobile ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Gender", d.Gender ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@City", d.City ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@BloodGroup", d.BloodGroup ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Address", d.Address ?? (object)DBNull.Value);
                        conn.Open();
                        int affected = cmd.ExecuteNonQuery();
                        return affected > 0 ? affected : -1;
                    }
                    else
                    {
                        cmd.CommandText = @"INSERT INTO Donor (FirstName, FatherName, MotherName, DateOfBirth, Email, Mobile, Gender, City, BloodGroup, Address) VALUES (@FirstName, @FatherName, @MotherName, @DateOfBirth, @Email, @Mobile, @Gender, @City, @BloodGroup, @Address); SELECT CAST(SCOPE_IDENTITY() AS int);";
                        cmd.Parameters.AddWithValue("@FirstName", d.FirstName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@FatherName", d.FatherName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@MotherName", d.MotherName ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@DateOfBirth", d.DateOfBirth == DateTime.MinValue ? (object)DBNull.Value : d.DateOfBirth);
                        cmd.Parameters.AddWithValue("@Email", d.Email ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Mobile", d.Mobile ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Gender", d.Gender ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@City", d.City ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@BloodGroup", d.BloodGroup ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@Address", d.Address ?? (object)DBNull.Value);
                        conn.Open();
                        var obj = cmd.ExecuteScalar();
                        if (obj != null && int.TryParse(obj.ToString(), out int newId))
                            return newId;
                        return -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return -1;
            }
        }

        public static void Delete(int id)
        {
            using (var conn = DatabaseHelper.GetConnection())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Donor WHERE Id=@Id";
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
