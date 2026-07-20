using System.Data;
using System.Data.SqlClient;
using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace TAMGLWebAPI.Controllers
{
	
	[ApiController]
    [Route("API/Reports")]
	public class RodrigoReportsController : ControllerBase
	{

        //[HttpGet]
        //[Route("GetInventorySummary")]
        ////[Authorize]
        //public IEnumerable<ClsModelInvetorySummary> GetInventorySummary([FromQuery] string wh_code, [FromQuery] string t_date, [FromQuery] string cn_code)

        //{
        //    List<ClsModelInvetorySummary> MSSQLClsInvetorySummary = new List<ClsModelInvetorySummary>();

        //    using (SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
        //    {
        //        myconnection.Open();

        //        using (SqlCommand mycommand = new SqlCommand("SELECT * FROM ViewInventory WHERE WHCode = @_whcode AND TDate <= @_tdate AND CNCode = @_cncode", myconnection))
        //        {
        //            // Add the parameter to the command
        //            mycommand.Parameters.Add(new SqlParameter("@_whcode", SqlDbType.VarChar, 50) { Value = wh_code });
        //            mycommand.Parameters.Add(new SqlParameter("@_cncode", SqlDbType.VarChar, 50) { Value = cn_code });
        //            mycommand.Parameters.Add(new SqlParameter("@_tdate", SqlDbType.Date) { Value = DateTime.Parse(t_date) });

        //            using (SqlDataReader dr = mycommand.ExecuteReader())
        //            {
        //                while (dr.Read())
        //                {
        //                    ClsModelInvetorySummary ClsInvetorySummary1 = new ClsModelInvetorySummary()
        //                    {
        //                        productNo = dr["StockNumber"].ToString(),
        //                        productDesc = dr["StockDesc"].ToString(),
        //                        balance = dr["ConvertedQty"] != DBNull.Value ? Convert.ToDecimal(dr["ConvertedQty"]) : (decimal?)null,
        //                        currentCost = dr["TotalCost"] != DBNull.Value ? Convert.ToDecimal(dr["TotalCost"]) : (decimal?)null
        //                    };
        //                    MSSQLClsInvetorySummary.Add(ClsInvetorySummary1);
        //                }
        //            }
        //        }
        //    }

        //    return MSSQLClsInvetorySummary;
        //}



        [HttpGet]
        [Route("GetStockCardReport")]
        public IActionResult GetStockCardReport([FromQuery] StockCardReportParams queryParams)
        {
            List<StockCardReportModel> stockCardReport = new List<StockCardReportModel>();

            using (SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                myconnection.Open();

                using (SqlCommand mycommand = new SqlCommand("usp_stockcard2", myconnection))
                {
                    mycommand.CommandType = CommandType.StoredProcedure;
                    mycommand.Parameters.Add(new SqlParameter("@Parambegindate2", SqlDbType.DateTime) { Value = queryParams.beginDate });
                    mycommand.Parameters.Add(new SqlParameter("@Paramenddate2", SqlDbType.DateTime) { Value = queryParams.endDate });
                    mycommand.Parameters.Add(new SqlParameter("@ParamStockNumber2", SqlDbType.VarChar) { Value = queryParams.stockNumber });
                    mycommand.Parameters.Add(new SqlParameter("@ParamWHCode2", SqlDbType.VarChar) { Value = queryParams.whCode });
                    mycommand.Parameters.Add(new SqlParameter("@ParamCNCode2", SqlDbType.VarChar) { Value = queryParams.cnCode });

                    using (SqlDataReader reader = mycommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            StockCardReportModel reportItem = new StockCardReportModel
                            {
                                TDate = Convert.ToDateTime(reader["TDate"]),
                                CSeries = reader["CSeries"].ToString(),
                                Reference = reader["Reference"].ToString(),
                                CustName = reader["CustName"].ToString(),
                                PIn = reader["PIn"] != DBNull.Value ? Convert.ToInt32(reader["PIn"]) : (int?)null,
                                POut = reader["POut"] != DBNull.Value ? Convert.ToInt32(reader["POut"]) : (int?)null,
                                QtyBal = reader["QtyBal"] != DBNull.Value ? Convert.ToDecimal(reader["QtyBal"]) : (decimal?)null,
                                TotalCost = reader["TotalCost"] != DBNull.Value ? Convert.ToDecimal(reader["TotalCost"]) : (decimal?)null
                            };


                            stockCardReport.Add(reportItem);
                        }
                    }
                }
            }

            if (!stockCardReport.Any())
            {
                return NotFound(new { message = "No data found" });
            }

            return Ok(stockCardReport);
        }

	}

    





}