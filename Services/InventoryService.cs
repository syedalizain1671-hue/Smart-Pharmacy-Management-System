using System;
using System.Data;
using Microsoft.Data.SqlClient;
using SmartPharmacySystem.Data;

namespace SmartPharmacySystem.Services
{
    public class InventoryService
    {
        public DataTable GetBatches(int? medicineId = null)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            string sql = @"
                SELECT
                    b.BatchID,
                    b.MedicineID,
                    m.MedicineName,
                    b.BatchNumber,
                    b.ExpiryDate,
                    b.CurrentQuantity,
                    m.ReorderLevel,
                    b.SellingPrice,
                    b.IsRecalled
                FROM MedicineBatches b
                INNER JOIN Medicines m ON m.MedicineID = b.MedicineID
                WHERE (@MedicineID IS NULL OR b.MedicineID = @MedicineID)
                ORDER BY b.ExpiryDate ASC;";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@MedicineID", SqlDbType.Int).Value =
                medicineId.HasValue ? medicineId.Value : DBNull.Value;

            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public void AddBatch(
            int medicineId,
            string batchNumber,
            DateTime expiryDate,
            int quantity,
            decimal sellingPrice)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            string sql = @"
                INSERT INTO MedicineBatches
                    (MedicineID, BatchNumber, ExpiryDate, CurrentQuantity, SellingPrice, IsRecalled)
                VALUES
                    (@MedicineID, @BatchNumber, @ExpiryDate, @CurrentQuantity, @SellingPrice, 0);";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@MedicineID", SqlDbType.Int).Value = medicineId;
            cmd.Parameters.Add("@BatchNumber", SqlDbType.NVarChar, 60).Value = batchNumber.Trim();
            cmd.Parameters.Add("@ExpiryDate", SqlDbType.Date).Value = expiryDate.Date;
            cmd.Parameters.Add("@CurrentQuantity", SqlDbType.Int).Value = quantity;
            cmd.Parameters.Add("@SellingPrice", SqlDbType.Decimal).Value = sellingPrice;

            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public DataTable GetStockAndExpiryAlerts(int nearExpiryDays = 30)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            string sql = @"
                SELECT
                    m.MedicineID,
                    m.MedicineName,
                    b.BatchID,
                    b.BatchNumber,
                    b.CurrentQuantity,
                    m.ReorderLevel,
                    b.ExpiryDate,
                    CASE
                        WHEN b.ExpiryDate < CAST(GETDATE() AS DATE) THEN 'Expired'
                        WHEN b.ExpiryDate <= DATEADD(DAY, @Days, CAST(GETDATE() AS DATE)) THEN 'Near Expiry'
                        WHEN b.CurrentQuantity <= m.ReorderLevel THEN 'Low Stock'
                        ELSE 'OK'
                    END AS AlertType
                FROM MedicineBatches b
                INNER JOIN Medicines m ON m.MedicineID = b.MedicineID
                WHERE b.IsRecalled = 0
                  AND (
                      b.CurrentQuantity <= m.ReorderLevel
                      OR b.ExpiryDate <= DATEADD(DAY, @Days, CAST(GETDATE() AS DATE))
                  )
                ORDER BY b.ExpiryDate ASC;";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@Days", SqlDbType.Int).Value = nearExpiryDays;

            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        public int GenerateAndSaveAlerts(int nearExpiryDays = 30)
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            string sql = @"
                INSERT INTO StockAlerts (MedicineID, BatchID, AlertType, Message, CreatedAt, IsResolved)
                SELECT
                    b.MedicineID,
                    b.BatchID,
                    CASE
                        WHEN b.ExpiryDate < CAST(GETDATE() AS DATE) THEN 'Expired'
                        WHEN b.ExpiryDate <= DATEADD(DAY, @Days, CAST(GETDATE() AS DATE)) THEN 'NearExpiry'
                        ELSE 'LowStock'
                    END,
                    CONCAT(
                        m.MedicineName, ' (Batch ', b.BatchNumber, ') - Qty: ',
                        b.CurrentQuantity, ', Exp: ', CONVERT(varchar(10), b.ExpiryDate, 23)
                    ),
                    GETDATE(),
                    0
                FROM MedicineBatches b
                INNER JOIN Medicines m ON m.MedicineID = b.MedicineID
                WHERE b.IsRecalled = 0
                  AND (
                      b.CurrentQuantity <= m.ReorderLevel
                      OR b.ExpiryDate <= DATEADD(DAY, @Days, CAST(GETDATE() AS DATE))
                  )
                  AND NOT EXISTS (
                      SELECT 1
                      FROM StockAlerts sa
                      WHERE sa.BatchID = b.BatchID
                        AND sa.IsResolved = 0
                  );";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            cmd.Parameters.Add("@Days", SqlDbType.Int).Value = nearExpiryDays;

            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        public DataTable GetInventoryReport()
        {
            using SqlConnection conn = DatabaseHelper.GetConnection();
            string sql = @"
                SELECT
                    m.MedicineID,
                    m.MedicineName,
                    c.CategoryName,
                    ISNULL(SUM(CASE WHEN b.IsRecalled = 0 THEN b.CurrentQuantity ELSE 0 END), 0) AS TotalStock,
                    m.ReorderLevel,
                    MIN(CASE WHEN b.IsRecalled = 0 THEN b.ExpiryDate END) AS NearestExpiry,
                    ISNULL(SUM(CASE WHEN b.IsRecalled = 0 THEN b.CurrentQuantity * b.SellingPrice ELSE 0 END), 0) AS StockValue
                FROM Medicines m
                LEFT JOIN Categories c ON c.CategoryID = m.CategoryID
                LEFT JOIN MedicineBatches b ON b.MedicineID = m.MedicineID
                GROUP BY m.MedicineID, m.MedicineName, c.CategoryName, m.ReorderLevel
                ORDER BY m.MedicineName;";

            using SqlCommand cmd = new SqlCommand(sql, conn);
            using SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }
}