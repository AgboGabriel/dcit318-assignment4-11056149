using System;
using System.Data;
using System.Data.SqlClient;
using PharmacyInventoryWinForms.Models;

namespace PharmacyInventoryWinForms.Data
{
    public class PharmacyRepository
    {
        public void AddMedicine(Medicine m)
        {
            using var conn = Db.GetConnection();
            using var cmd = new SqlCommand("AddMedicine", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Name", m.Name);
            cmd.Parameters.AddWithValue("@Category", m.Category);
            cmd.Parameters.AddWithValue("@Price", m.Price);
            cmd.Parameters.AddWithValue("@Quantity", m.Quantity);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public DataTable GetAllMedicines()
        {
            using var conn = Db.GetConnection();
            using var cmd = new SqlCommand("GetAllMedicines", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            conn.Open();
            using var reader = cmd.ExecuteReader();
            var dt = new DataTable();
            dt.Load(reader);
            return dt;
        }

        public DataTable SearchMedicines(string searchTerm)
        {
            using var conn = Db.GetConnection();
            using var cmd = new SqlCommand("SearchMedicine", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SearchTerm", searchTerm ?? string.Empty);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            var dt = new DataTable();
            dt.Load(reader);
            return dt;
        }

        public void UpdateStock(int medicineId, int quantity)
        {
            using var conn = Db.GetConnection();
            using var cmd = new SqlCommand("UpdateStock", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MedicineID", medicineId);
            cmd.Parameters.AddWithValue("@Quantity", quantity);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void RecordSale(int medicineId, int quantitySold)
        {
            using var conn = Db.GetConnection();
            using var cmd = new SqlCommand("RecordSale", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MedicineID", medicineId);
            cmd.Parameters.AddWithValue("@QuantitySold", quantitySold);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
