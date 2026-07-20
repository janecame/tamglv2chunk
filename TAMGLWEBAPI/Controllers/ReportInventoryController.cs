using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Windows.Input;
using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;

namespace TAMGLWebAPI.Controllers
{
	[ApiController]
	public class ReportInventoryController : ControllerBase
	{
		SqlConnection myconnection;
		SqlCommand mycommand;
		SqlDataReader myreader;
		ClsFrancisVarious ClsFrancisVarious1 = new ClsFrancisVarious();

		[HttpGet]
		[Route("API/InvReports/GetInventorySummary")]
		//[Authorize]
		public IEnumerable<ModelInventorySummary> GetInventorySummary([FromQuery] string wh_code, [FromQuery] string t_date, [FromQuery] string cn_code)
		{
			List<ModelInventorySummary> ModelInventorySummaryMSSQL = new List<ModelInventorySummary>();
			using (SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
			{
				myconnection.Open();
				using (SqlCommand mycommand = new SqlCommand("SELECT StockNumber, StockDesc, IB, Piece,  SUM(ConvertedQty) AS ConvertedQty, " +
					" SUM(TotalCost) AS TotalCost FROM ViewInventory WHERE WHCode = @_whcode AND TDate <= @_tdate" +
					" AND CNCode = @_cncode GROUP BY StockNumber, StockDesc, IB, Piece ORDER BY StockDesc", myconnection))
				{
					// Add the parameter to the command
					mycommand.Parameters.Add(new SqlParameter("@_whcode", SqlDbType.VarChar, 50) { Value = wh_code });
					mycommand.Parameters.Add(new SqlParameter("@_cncode", SqlDbType.VarChar, 50) { Value = cn_code });
					mycommand.Parameters.Add(new SqlParameter("@_tdate", SqlDbType.Date) { Value = DateTime.Parse(t_date) });

					using (SqlDataReader dr = mycommand.ExecuteReader())
					{
						while (dr.Read())
						{
							int intConvertedQty = int.Parse(dr["ConvertedQty"].ToString());
							int intIB = int.Parse(dr["IB"].ToString());
							int intPC = int.Parse(dr["Piece"].ToString());
							ClsFrancisVarious1.ClsGetConvertedPieceBal(intConvertedQty, intIB, intPC);
							ModelInventorySummary ModelInventorySummary1 = new ModelInventorySummary()
							{
								StockNumber = dr["StockNumber"].ToString(),
								StockDesc = dr["StockDesc"].ToString(),
								ConvertedQty = int.Parse(dr["ConvertedQty"].ToString()),
								ConvertCSBalance = ClsFrancisVarious1.plvarcsbal,
								ConvertIBBalance = ClsFrancisVarious1.plvaribbal,
								ConvertPCBalance = ClsFrancisVarious1.plvarpiecebal,
								TotalCost = double.Parse(dr["TotalCost"].ToString()),
							};
							ModelInventorySummaryMSSQL.Add(ModelInventorySummary1);
						}
					}
				}
			}
			return ModelInventorySummaryMSSQL;
		}


        [HttpGet]
        [Route("API/InvReports/GetInventorySummaryPerSupplier")]
        //[Authorize]
        public IEnumerable<ModelInventorySummary> GetInventorySummaryPerSupplier([FromQuery] string wh_code, [FromQuery] string t_date, [FromQuery] string cn_code , [FromQuery] string controlNo)
        {
            List<ModelInventorySummary> ModelInventorySummaryMSSQL = new List<ModelInventorySummary>();
            using (SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                myconnection.Open();
                using (SqlCommand mycommand = new SqlCommand("SELECT StockNumber, StockDesc, IB, Piece,  SUM(ConvertedQty) AS ConvertedQty, " +
                    " SUM(TotalCost) AS TotalCost, SupplierCode FROM ViewInventory WHERE WHCode = @_whcode AND TDate <= @_tdate" +
                    " AND CNCode = @_cncode AND SupplierCode = @_controlNo GROUP BY StockNumber, StockDesc, IB, Piece, SupplierCode ORDER BY StockDesc", myconnection))
                {
                    // Add the parameter to the command
                    mycommand.Parameters.Add(new SqlParameter("@_whcode", SqlDbType.VarChar, 50) { Value = wh_code });
                    mycommand.Parameters.Add(new SqlParameter("@_cncode", SqlDbType.VarChar, 50) { Value = cn_code });
                    mycommand.Parameters.Add(new SqlParameter("@_tdate", SqlDbType.Date) { Value = DateTime.Parse(t_date) });
                    mycommand.Parameters.Add(new SqlParameter("@_controlNo", SqlDbType.VarChar, 50) { Value = controlNo });

                    using (SqlDataReader dr = mycommand.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            int intConvertedQty = int.Parse(dr["ConvertedQty"].ToString());
                            int intIB = int.Parse(dr["IB"].ToString());
                            int intPC = int.Parse(dr["Piece"].ToString());
                            ClsFrancisVarious1.ClsGetConvertedPieceBal(intConvertedQty, intIB, intPC);
                            ModelInventorySummary ModelInventorySummary1 = new ModelInventorySummary()
                            {
                                StockNumber = dr["StockNumber"].ToString(),
                                StockDesc = dr["StockDesc"].ToString(),
                                ConvertedQty = int.Parse(dr["ConvertedQty"].ToString()),
                                ConvertCSBalance = ClsFrancisVarious1.plvarcsbal,
                                ConvertIBBalance = ClsFrancisVarious1.plvaribbal,
                                ConvertPCBalance = ClsFrancisVarious1.plvarpiecebal,
                                TotalCost = double.Parse(dr["TotalCost"].ToString()),
                            };
                            ModelInventorySummaryMSSQL.Add(ModelInventorySummary1);
                        }
                    }
                }
            }
            return ModelInventorySummaryMSSQL;
        }


        [HttpGet]
        [Route("API/InvReports/GetStockCard")]
        //[Authorize]
        public IEnumerable<ModelStockCard> GetStockCard(DateTime strURIBeginDate, DateTime strURIEndDate,
            string strURIStockNumber, string strURIWHCode, string strURICNCode)
        {
            List<ModelStockCard> ModelStockCardMSSQL = new List<ModelStockCard>();
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand("usp_stockcard2", myconnection);
            mycommand.CommandType = CommandType.StoredProcedure;
            mycommand.Parameters.Add("@Parambegindate2", SqlDbType.DateTime).Value = strURIBeginDate;
            mycommand.Parameters.Add("@Paramenddate2", SqlDbType.DateTime).Value = strURIEndDate;
            mycommand.Parameters.Add("@ParamStockNumber2", SqlDbType.VarChar).Value = strURIStockNumber;
            mycommand.Parameters.Add("@ParamWHCode2", SqlDbType.VarChar).Value = strURIWHCode;
            mycommand.Parameters.Add("@ParamCNCode2", SqlDbType.VarChar).Value = strURICNCode;
            mycommand.CommandTimeout = 900;
            //Console.WriteLine($"BeginDate: {strURIBeginDate:yyyy-MM-dd HH:mm:ss}");
            //Console.WriteLine($"EndDate: {strURIEndDate:yyyy-MM-dd HH:mm:ss}");
            //Console.WriteLine($"StockNumber: {strURIStockNumber}");
            //Console.WriteLine($"WHCode: {strURIWHCode}");
            //Console.WriteLine($"CNCode: {strURICNCode}");
            myreader = mycommand.ExecuteReader();
			int cumulativeConvertedQty = 0;
			while (myreader.Read())
            {
                int intIB = int.Parse(myreader["IB"].ToString());
                int intPC = int.Parse(myreader["Piece"].ToString());

                int intConvertedQtyIn = int.Parse(myreader["ConvertedQtyIn"].ToString());
                ClsFrancisVarious1.ClsGetConvertedPieceBal(intConvertedQtyIn, intIB, intPC);
                int intPCtoCSPIn = int.Parse(ClsFrancisVarious1.plvarcsbal);
                int intPCtoIBPIn = int.Parse(ClsFrancisVarious1.plvaribbal);
                int intPCtoPiecePIn = int.Parse(ClsFrancisVarious1.plvarpiecebal);

                int intConvertedQtyOut = int.Parse(myreader["ConvertedQtyOut"].ToString());
                ClsFrancisVarious1.ClsGetConvertedPieceBal(intConvertedQtyOut, intIB, intPC);
                int intPCtoCSPOut = int.Parse(ClsFrancisVarious1.plvarcsbal);
                int intPCtoIBPOut = int.Parse(ClsFrancisVarious1.plvaribbal);
                int intPCtoPiecePOut = int.Parse(ClsFrancisVarious1.plvarpiecebal);

				int intConvertedQty = int.Parse(myreader["ConvertedQty"].ToString());

				// add current value to cumulative total
				cumulativeConvertedQty += intConvertedQty;

				// now you can use cumulativeConvertedQty for running balance
				//Console.WriteLine($"Row ConvertedQty: {intConvertedQty}, Running Total: {cumulativeConvertedQty}");

				//int intConvertedQty = int.Parse(myreader["ConvertedQty"].ToString());
                ClsFrancisVarious1.ClsGetConvertedPieceBal(cumulativeConvertedQty, intIB, intPC);
                int intPCtoCSBal = int.Parse(ClsFrancisVarious1.plvarcsbal);
                int intPCtoIBBal = int.Parse(ClsFrancisVarious1.plvaribbal);
                int intPCtoPieceBal = int.Parse(ClsFrancisVarious1.plvarpiecebal);

                ModelStockCard ModelStockCard1 = new ModelStockCard
                {
                    TDate = DateTime.Parse(myreader["TDate"].ToString()),
                    CSeries = myreader["CSeries"].ToString(),
                    Reference = myreader["Reference"].ToString(),
                    NameDesc = myreader["NameDesc"].ToString(),
                    ConvertedQtyIn = int.Parse(myreader["ConvertedQtyIn"].ToString()),
                    ConvertedQtyOut = int.Parse(myreader["ConvertedQtyOut"].ToString()),
                    ConvertedQty = int.Parse(myreader["ConvertedQty"].ToString()),
                    PCtoCSPIn = intPCtoCSPIn,
                    PCtoIBPIn = intPCtoIBPIn,
                    PCtoPiecePIn = intPCtoPiecePIn,
                    PCtoCSPOut = intPCtoCSPOut,
                    PCtoIBPOut = intPCtoIBPOut,
                    PCtoPiecePOut = intPCtoPiecePOut,
                    PCtoCSBal = intPCtoCSBal,
                    PCtoIBBal = intPCtoIBBal,
                    PCtoPieceBal = intPCtoPieceBal,
                    TotalCost = double.Parse(myreader["TotalCost"].ToString()),
                    UnitCost = Convert.ToDouble(myreader["UCUsed"])
                };
                ModelStockCardMSSQL.Add(ModelStockCard1);
            }
            myreader.Close();
            myconnection.Close();
            return ModelStockCardMSSQL;
        }

        [HttpGet]
        [Route("API/InvReports/GetCategorizedInventorySummary")]
        //[Authorize]
        public IEnumerable<ModelCategorizedInventorySummary> GetCategorizedInventorySummary([FromQuery] string wh_code, [FromQuery] string t_date, [FromQuery] string cn_code, [FromQuery] string cat_code)
        {
            List<ModelCategorizedInventorySummary> ModelInventorySummaryMSSQL = new List<ModelCategorizedInventorySummary>();
            using (SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                myconnection.Open();
                using (SqlCommand mycommand = new SqlCommand("SELECT StockNumber, StockDesc, IB, Piece, UCost,  SUM(ConvertedQty) AS ConvertedQty, " +
                    " SUM(TotalCost) AS TotalCost FROM ViewInventory WHERE WHCode = @_whcode AND TDate <= @_tdate" +
                    " AND CNCode = @_cncode AND CatCode = @_ccode GROUP BY StockNumber, StockDesc, IB, Piece, UCost ORDER BY StockDesc", myconnection))
                {
                    // Add the parameter to the command
                    mycommand.Parameters.Add(new SqlParameter("@_whcode", SqlDbType.VarChar, 50) { Value = wh_code });
                    mycommand.Parameters.Add(new SqlParameter("@_cncode", SqlDbType.VarChar, 50) { Value = cn_code });
                    mycommand.Parameters.Add(new SqlParameter("@_tdate", SqlDbType.Date) { Value = DateTime.Parse(t_date) });
                    mycommand.Parameters.Add(new SqlParameter("@_ccode", SqlDbType.VarChar, 50) { Value = cat_code });

                    using (SqlDataReader dr = mycommand.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            int intConvertedQty = int.Parse(dr["ConvertedQty"].ToString());
                            int intIB = int.Parse(dr["IB"].ToString());
                            int intPC = int.Parse(dr["Piece"].ToString());
                            ClsFrancisVarious1.ClsGetConvertedPieceBal(intConvertedQty, intIB, intPC);
                            ModelCategorizedInventorySummary ModelCategorizedInventorySummar1 = new ModelCategorizedInventorySummary()
                            {
                                StockNumber = dr["StockNumber"].ToString(),
                                StockDesc = dr["StockDesc"].ToString(),
                                ConvertedQty = int.Parse(dr["ConvertedQty"].ToString()),
                                ConvertCSBalance = ClsFrancisVarious1.plvarcsbal,
                                ConvertIBBalance = ClsFrancisVarious1.plvaribbal,
                                ConvertPCBalance = ClsFrancisVarious1.plvarpiecebal,
                                TotalCost = double.Parse(dr["TotalCost"].ToString()),
                                UCost = double.Parse(dr["UCost"].ToString()),
                            };
                            ModelInventorySummaryMSSQL.Add(ModelCategorizedInventorySummar1);
                        }
                    }
                }
            }
            return ModelInventorySummaryMSSQL;
        }

    }
}
