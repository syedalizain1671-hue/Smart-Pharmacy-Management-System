using Microsoft.Data.SqlClient;
using SmartPharmacySystem.Data;

namespace SmartPharmacySystem.Services
{
    public class MedicineService
    {
        // ADD MEDICINE
        public void AddMedicine(
            int categoryID,
            string medicineName,
            string genericName,
            string manufacturer,
            string strength,
            string dosageForm,
            string unit,
            int reorderLevel)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            con.Open();

            string query = @"
                INSERT INTO Medicines
                (CategoryID, MedicineName, GenericName,
                 Manufacturer, Strength, DosageForm, Unit, ReorderLevel)
                VALUES
                (@CategoryID, @MedicineName, @GenericName,
                 @Manufacturer, @Strength, @DosageForm, @Unit, @ReorderLevel)";

            using SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@CategoryID", categoryID);
            cmd.Parameters.AddWithValue("@MedicineName", medicineName);
            cmd.Parameters.AddWithValue("@GenericName",
                string.IsNullOrWhiteSpace(genericName) ? DBNull.Value : genericName);
            cmd.Parameters.AddWithValue("@Manufacturer",
                string.IsNullOrWhiteSpace(manufacturer) ? DBNull.Value : manufacturer);
            cmd.Parameters.AddWithValue("@Strength",
                string.IsNullOrWhiteSpace(strength) ? DBNull.Value : strength);
            cmd.Parameters.AddWithValue("@DosageForm", dosageForm);
            cmd.Parameters.AddWithValue("@Unit", unit);
            cmd.Parameters.AddWithValue("@ReorderLevel", reorderLevel);

            cmd.ExecuteNonQuery();
        }

        // SEARCH MEDICINE
        public SqlDataReader SearchMedicine(string name)
        {
            SqlConnection con = DatabaseHelper.GetConnection();
            con.Open();

            string query = @"
                SELECT m.*, c.CategoryName
                FROM Medicines m
                INNER JOIN Categories c
                ON m.CategoryID = c.CategoryID
                WHERE m.MedicineName LIKE @Name
                AND m.IsActive = 1";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Name", "%" + name + "%");

            return cmd.ExecuteReader(System.Data.CommandBehavior.CloseConnection);
        }

        // UPDATE MEDICINE
        public void UpdateMedicine(
            int medicineID,
            int categoryID,
            string medicineName,
            string genericName,
            string manufacturer,
            string strength,
            string dosageForm,
            string unit,
            int reorderLevel)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            con.Open();

            string query = @"
                UPDATE Medicines
                SET CategoryID = @CategoryID,
                    MedicineName = @MedicineName,
                    GenericName = @GenericName,
                    Manufacturer = @Manufacturer,
                    Strength = @Strength,
                    DosageForm = @DosageForm,
                    Unit = @Unit,
                    ReorderLevel = @ReorderLevel
                WHERE MedicineID = @MedicineID";

            using SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@MedicineID", medicineID);
            cmd.Parameters.AddWithValue("@CategoryID", categoryID);
            cmd.Parameters.AddWithValue("@MedicineName", medicineName);
            cmd.Parameters.AddWithValue("@GenericName",
                string.IsNullOrWhiteSpace(genericName) ? DBNull.Value : genericName);
            cmd.Parameters.AddWithValue("@Manufacturer",
                string.IsNullOrWhiteSpace(manufacturer) ? DBNull.Value : manufacturer);
            cmd.Parameters.AddWithValue("@Strength",
                string.IsNullOrWhiteSpace(strength) ? DBNull.Value : strength);
            cmd.Parameters.AddWithValue("@DosageForm", dosageForm);
            cmd.Parameters.AddWithValue("@Unit", unit);
            cmd.Parameters.AddWithValue("@ReorderLevel", reorderLevel);

            cmd.ExecuteNonQuery();
        }

        // DELETE MEDICINE (SOFT DELETE)
        public void DeleteMedicine(int medicineID)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            con.Open();

            string query = @"
                UPDATE Medicines
                SET IsActive = 0
                WHERE MedicineID = @MedicineID";

            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@MedicineID", medicineID);

            cmd.ExecuteNonQuery();
        }
    }
}