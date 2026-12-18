
using Microsoft.Data.SqlClient;
using SmartPharmacySystem.Data;

namespace SmartPharmacySystem.Services
{
    public class WastePredictionService
    {
        public class PredictionResult
        {
            public int PredictionID { get; set; }
            public int BatchID { get; set; }

            public DateTime PredictionDate { get; set; }

            public string MedicineName { get; set; } = "";
            public string BatchNumber { get; set; } = "";

            public DateTime ExpiryDate { get; set; }

            public int CurrentQuantity { get; set; }
            public decimal AvgDailySales { get; set; }
            public int DaysToExpiry { get; set; }

            public decimal ExpectedSales { get; set; }
            public decimal ExpectedWastage { get; set; }
            public decimal EstimatedLoss { get; set; }

            public string Recommendation { get; set; } = "";
        }

        // ==========================================
        // GENERATE CURRENT PREDICTIONS
        // ==========================================

        public List<PredictionResult> GeneratePredictions()
        {
            var results = new List<PredictionResult>();

            using SqlConnection con = DatabaseHelper.GetConnection();
            con.Open();

            string query = @"
                SELECT
                    mb.BatchID,
                    m.MedicineName,
                    mb.BatchNumber,
                    mb.ExpiryDate,
                    mb.CurrentQuantity,

                    CAST(
                        COALESCE(s.TotalSold, 0) / 30.0
                        AS DECIMAL(18,2)
                    ) AS AvgDailySales,

                    DATEDIFF(
                        DAY,
                        CAST(GETDATE() AS DATE),
                        mb.ExpiryDate
                    ) AS DaysToExpiry,

                    COALESCE(cost.UnitCost, 0) AS UnitCost

                FROM MedicineBatches mb

                INNER JOIN Medicines m
                    ON mb.MedicineID = m.MedicineID

                OUTER APPLY
                (
                    SELECT SUM(sd.Quantity) AS TotalSold
                    FROM SaleDetails sd
                    INNER JOIN Sales sa
                        ON sd.SaleID = sa.SaleID
                    WHERE sd.BatchID = mb.BatchID
                      AND sa.SaleDate >= DATEADD(DAY, -30, GETDATE())
                ) s

                OUTER APPLY
                (
                    SELECT TOP 1 pd.UnitCost
                    FROM PurchaseDetails pd
                    INNER JOIN Purchases p
                        ON pd.PurchaseID = p.PurchaseID
                    WHERE pd.BatchID = mb.BatchID
                    ORDER BY p.PurchaseDate DESC
                ) cost

                WHERE mb.CurrentQuantity > 0
                  AND mb.IsRecalled = 0
                  AND mb.ExpiryDate >= CAST(GETDATE() AS DATE)
                  AND m.IsActive = 1

                ORDER BY mb.ExpiryDate ASC;
            ";

            using SqlCommand cmd = new SqlCommand(query, con);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                int quantity =
                    Convert.ToInt32(reader["CurrentQuantity"]);

                decimal avgDailySales =
                    Convert.ToDecimal(reader["AvgDailySales"]);

                int daysToExpiry =
                    Convert.ToInt32(reader["DaysToExpiry"]);

                decimal unitCost =
                    Convert.ToDecimal(reader["UnitCost"]);

                decimal expectedSales = Math.Min(
                    quantity,
                    avgDailySales * daysToExpiry
                );

                decimal expectedWastage = Math.Max(
                    0,
                    quantity - expectedSales
                );

                decimal estimatedLoss =
                    expectedWastage * unitCost;

                string recommendation;

                if (expectedWastage <= 0)
                {
                    recommendation =
                        "Stock expected to sell before expiry.";
                }
                else if (daysToExpiry <= 7)
                {
                    recommendation =
                        "URGENT: Apply discount or prioritize sales.";
                }
                else if (expectedWastage >= quantity * 0.5m)
                {
                    recommendation =
                        "High waste risk: Reduce stock and promote sales.";
                }
                else
                {
                    recommendation =
                        "Monitor stock and increase sales.";
                }

                results.Add(new PredictionResult
                {
                    BatchID = Convert.ToInt32(reader["BatchID"]),

                    MedicineName =
                        reader["MedicineName"].ToString() ?? "",

                    BatchNumber =
                        reader["BatchNumber"].ToString() ?? "",

                    ExpiryDate =
                        Convert.ToDateTime(reader["ExpiryDate"]),

                    CurrentQuantity = quantity,
                    AvgDailySales = avgDailySales,
                    DaysToExpiry = daysToExpiry,

                    ExpectedSales = Math.Round(expectedSales, 2),
                    ExpectedWastage = Math.Round(expectedWastage, 2),
                    EstimatedLoss = Math.Round(estimatedLoss, 2),

                    Recommendation = recommendation
                });
            }

            return results;
        }

        // ==========================================
        // SAVE PREDICTIONS TO DATABASE
        // ==========================================

        public void SavePredictions(
            List<PredictionResult> predictions)
        {
            using SqlConnection con = DatabaseHelper.GetConnection();
            con.Open();

            using SqlTransaction transaction = con.BeginTransaction();

            try
            {
                foreach (var item in predictions)
                {
                    string query = @"
                        INSERT INTO WastePredictions
                        (
                            BatchID,
                            PredictionDate,
                            CurrentQuantity,
                            AvgDailySales,
                            DaysToExpiry,
                            ExpectedSales,
                            ExpectedWastage,
                            EstimatedLoss,
                            Recommendation
                        )
                        VALUES
                        (
                            @BatchID,
                            GETDATE(),
                            @CurrentQuantity,
                            @AvgDailySales,
                            @DaysToExpiry,
                            @ExpectedSales,
                            @ExpectedWastage,
                            @EstimatedLoss,
                            @Recommendation
                        );
                    ";

                    using SqlCommand cmd =
                        new SqlCommand(query, con, transaction);

                    cmd.Parameters.AddWithValue(
                        "@BatchID", item.BatchID);

                    cmd.Parameters.AddWithValue(
                        "@CurrentQuantity", item.CurrentQuantity);

                    cmd.Parameters.AddWithValue(
                        "@AvgDailySales", item.AvgDailySales);

                    cmd.Parameters.AddWithValue(
                        "@DaysToExpiry", item.DaysToExpiry);

                    cmd.Parameters.AddWithValue(
                        "@ExpectedSales", item.ExpectedSales);

                    cmd.Parameters.AddWithValue(
                        "@ExpectedWastage", item.ExpectedWastage);

                    cmd.Parameters.AddWithValue(
                        "@EstimatedLoss", item.EstimatedLoss);

                    cmd.Parameters.AddWithValue(
                        "@Recommendation", item.Recommendation);

                    cmd.ExecuteNonQuery();
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        // ==========================================
        // LOAD PREVIOUS PREDICTION HISTORY
        // ==========================================

        public List<PredictionResult> GetPredictionHistory()
        {
            var results = new List<PredictionResult>();

            using SqlConnection con = DatabaseHelper.GetConnection();
            con.Open();

            string query = @"
                SELECT
                    wp.PredictionID,
                    wp.BatchID,
                    wp.PredictionDate,
                    m.MedicineName,
                    mb.BatchNumber,
                    mb.ExpiryDate,
                    wp.CurrentQuantity,
                    wp.AvgDailySales,
                    wp.DaysToExpiry,
                    wp.ExpectedSales,
                    wp.ExpectedWastage,
                    wp.EstimatedLoss,
                    wp.Recommendation

                FROM WastePredictions wp

                INNER JOIN MedicineBatches mb
                    ON wp.BatchID = mb.BatchID

                INNER JOIN Medicines m
                    ON mb.MedicineID = m.MedicineID

                ORDER BY wp.PredictionDate DESC;
            ";

            using SqlCommand cmd = new SqlCommand(query, con);
            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                results.Add(new PredictionResult
                {
                    PredictionID =
                        Convert.ToInt32(reader["PredictionID"]),

                    BatchID =
                        Convert.ToInt32(reader["BatchID"]),

                    PredictionDate =
                        Convert.ToDateTime(reader["PredictionDate"]),

                    MedicineName =
                        reader["MedicineName"].ToString() ?? "",

                    BatchNumber =
                        reader["BatchNumber"].ToString() ?? "",

                    ExpiryDate =
                        Convert.ToDateTime(reader["ExpiryDate"]),

                    CurrentQuantity =
                        Convert.ToInt32(reader["CurrentQuantity"]),

                    AvgDailySales =
                        Convert.ToDecimal(reader["AvgDailySales"]),

                    DaysToExpiry =
                        Convert.ToInt32(reader["DaysToExpiry"]),

                    ExpectedSales =
                        Convert.ToDecimal(reader["ExpectedSales"]),

                    ExpectedWastage =
                        Convert.ToDecimal(reader["ExpectedWastage"]),

                    EstimatedLoss =
                        Convert.ToDecimal(reader["EstimatedLoss"]),

                    Recommendation =
                        reader["Recommendation"].ToString() ?? ""
                });
            }

            return results;
        }
    }
}