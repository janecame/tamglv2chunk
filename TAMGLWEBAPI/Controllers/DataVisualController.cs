using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HJPCGLWebAPI.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class DataVisualController : ControllerBase
    {
        SqlConnection myconnection;
        SqlCommand mycommand;
        SqlDataReader myreader;


        [HttpGet]
        [Route("API/WEBAPI/Get/GetTotalCounts")]
        public async Task<IActionResult> GetTotal()
        {
            var totalCounts = new TotalCounts();

            var ProductsQuery = "SELECT COUNT(*) FROM tblStocks";
            var DeliveryQuery = "SELECT COUNT(*) FROM tblMain1 WHERE Voucher = 'PD' AND " +
                "TDate >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)  AND TDate < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))";
            var SOQuery = @"SELECT COALESCE(ROUND(SUM(GrossAmt), 2), 0) AS TotalSales  
               FROM ViewDetailsBookCS  
               WHERE TDate >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)  
               AND TDate < DATEADD(MONTH, 1, DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1))";



            // Modified queries to calculate totals by the current month
            //    var main1Query = @"
            //SELECT ROUND(SUM(Balance), 2) AS TotalReceivable
            //FROM ViewReceivableSummary
            //WHERE MONTH(TDate) = MONTH(GETDATE()) AND YEAR(TDate) = YEAR(GETDATE());";

            //    var collectionQuery = @"
            //SELECT ROUND(SUM(NetAmount), 2) AS TotalPayment
            //FROM ViewCollectionSummary
            //WHERE MONTH(TDate) = MONTH(GETDATE()) AND YEAR(TDate) = YEAR(GETDATE());";

            using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                await connection.OpenAsync(); // Explicitly open the connection

                try
                {
                    totalCounts.TotalProducts = await ExecuteCountQuery(connection, ProductsQuery);
                    totalCounts.TotalDelivery = await ExecuteCountQuery(connection, DeliveryQuery);
                    totalCounts.TotalSales = await ExecuteDecimalQuery(connection, SOQuery);

                    //totalCounts.TotalCollection = await ExecuteDecimalQuery(connection, collectionQuery); // Use decimal query execution
                }
                catch (Exception ex)
                {
                    // Optional: Log the error and return an error response if needed
                    return StatusCode(500, $"Internal server error: {ex.Message}");
                }
            }
            return Ok(totalCounts);
        }

        // Method to execute count queries (int values)
        private async Task<int> ExecuteCountQuery(SqlConnection connection, string query)
        {
            using (var command = new SqlCommand(query, connection))
            {
                return (int)await command.ExecuteScalarAsync();
            }
        }

        // Method to execute sum queries (decimal values)
        private async Task<decimal> ExecuteDecimalQuery(SqlConnection connection, string query)
        {
            using (var command = new SqlCommand(query, connection))
            {
                var result = await command.ExecuteScalarAsync();
                return result != DBNull.Value ? Convert.ToDecimal(result) : 0;  // Convert the result to decimal and handle DBNull
            }
        }


        [HttpGet]
        [Route("API/WEBAPI/Get/SalesData")]
        public async Task<IActionResult> GetSalesData([FromQuery] string filter)
        {
            var salesData = new List<SalesDataPoint>();
            string query = "";

            // Select query based on filter type
            if (filter == "week")
            {
                query = @"
            SELECT CONVERT(VARCHAR, TDate, 23) AS Date, SUM(GrossAmt) AS Sales 
            FROM ViewDetailsBookSO 
            WHERE TDate >= DATEADD(DAY, -6, CAST(GETDATE() AS DATE))  
            GROUP BY TDate 
            ORDER BY TDate";
            }
            else if (filter == "month")
            {
                query = @"
            SELECT FORMAT(TDate, 'MM-dd-yyyy') AS Date, SUM(GrossAmt) AS Sales 
            FROM ViewDetailsBookSO 
            WHERE TDate >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1) 
            GROUP BY TDate 
            ORDER BY TDate";
            }
            else if (filter == "year")
            {
                query = @"
            SELECT FORMAT(TDate, 'MM-yyyy') AS Date, SUM(GrossAmt) AS Sales 
            FROM ViewDetailsBookSO 
            WHERE TDate >= DATEFROMPARTS(YEAR(GETDATE()), 1, 1) 
            GROUP BY FORMAT(TDate, 'yyyy-MM') 
            ORDER BY Date";
            }
            else
            {
                return BadRequest("Invalid filter. Use 'week', 'month', or 'year'.");
            }

            using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                await connection.OpenAsync();
                using (var command = new SqlCommand(query, connection))
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        salesData.Add(new SalesDataPoint
                        {
                            Date = reader["Date"].ToString(),
                            Sales = Convert.ToDecimal(reader["Sales"])
                        });
                    }
                }
            }

            return Ok(new { dates = salesData.Select(d => d.Date), sales = salesData.Select(d => d.Sales) });
        }



        /// Recent Transasction
        [HttpGet]
        [Route("API/WEBAPI/Get/RecentTransaction")]
        public async Task<IActionResult> GetRecentTransactions()
        {
            List<RecentTransactions> recentTransactions = new List<RecentTransactions>();

            // Automatically set date range: past 3 days or a week (you can adjust this)
            DateTime startDate = DateTime.Now.AddDays(-60);  // Default to 7 days ago
            DateTime endDate = DateTime.Now;  // Default to current date

            // SQL query to get transactions within the date range
            string sqlStatement = "SELECT TDate, Reference, Voucher, CustName, UserName, CAmount " +
                                  "FROM ViewTransaction WHERE TDate >= @StartDate AND TDate <= @EndDate " +
                                  "ORDER BY TDate DESC"; // Filter by date range

            // Using 'using' block to ensure connection is closed after use
            using (SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                await myconnection.OpenAsync();

                // Using parameterized query to avoid SQL injection
                using (SqlCommand mycommand = new SqlCommand(sqlStatement, myconnection))
                {
                    mycommand.Parameters.AddWithValue("@StartDate", startDate);
                    mycommand.Parameters.AddWithValue("@EndDate", endDate);

                    using (SqlDataReader myreader = await mycommand.ExecuteReaderAsync())
                    {
                        while (await myreader.ReadAsync())
                        {
                            RecentTransactions transaction = new RecentTransactions
                            {
                                Reference = myreader["Reference"].ToString(),
                                TDate = DateTime.Parse(myreader["TDate"].ToString()),
                                CustName = myreader["CustName"].ToString(),
                                UserName = myreader["UserName"].ToString(),
                                Voucher = myreader["Voucher"].ToString(),
                                CAmount = Decimal.Parse(myreader["CAmount"].ToString()),
                            };
                            recentTransactions.Add(transaction);
                        }
                    }
                }
            }

            return Ok(recentTransactions); // Return the list of recent transactions
        }
    }
}
