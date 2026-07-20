using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace TAMGLWebAPI.Controllers
{
    [ApiController]
    public class MobileImportController : ControllerBase
    {
        SqlConnection myconnection;
        SqlCommand mycommand;
        SqlDataReader dr;
        //List<ClsModelsCustomer> ClsModelsCustomerMSSQL = new List<ClsModelsCustomer>();
        List<ClsModelsCurrentSalesman> ClsModelsCurrentSalesmanMSSQL = new List<ClsModelsCurrentSalesman>();
        List<ClsModelsReceiveList2> ClsModelsReceiveList2MSSQL = new List<ClsModelsReceiveList2>();
        List<ClsModelsStocks> ClsModelsStocksMSSQL = new List<ClsModelsStocks>();
        List<ClsModelsStocksCS> ClsModelsStocksCSMSSQL = new List<ClsModelsStocksCS>();
        List<ClsModelsDiscType> ClsModelsDiscTypeMSSQL = new List<ClsModelsDiscType>();
        List<ClstblPricingSetup> ClstblPricingSetupMSSQL = new List<ClstblPricingSetup>();


		[HttpGet]
		[Route("API/SWMGLWebAPI/Import/SalesmanCustomer")]
		public IEnumerable<ClsModelsCustomer> GetSalesmanCustomer(string strURICNCode, string strURISMCode)
		{
			var customers = new List<ClsModelsCustomer>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(
				"SELECT ControlNo, CustName, Term, SPCode " +
				"FROM ViewListCustomer " +
				"WHERE CNCode = @CNCode AND SMCode = @SMCode", connection))
			{
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = strURICNCode });
				command.Parameters.Add(new SqlParameter("@SMCode", SqlDbType.VarChar) { Value = strURISMCode });

				connection.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						customers.Add(new ClsModelsCustomer
						{
							ControlNo = reader["ControlNo"]?.ToString(),
							CustName = reader["CustName"]?.ToString(),
							Term = reader["Term"] != DBNull.Value ? Convert.ToInt32(reader["Term"]) : 0,
							SPCode = reader["SPCode"]?.ToString()
						});
					}
				}
			}

			return customers;
		}



        [HttpGet]
        [Route("API/SWMGLWebAPI/Import/CurrentSalesman")]
        public IEnumerable<ClsModelsCurrentSalesman> GetCurrentSalesman(string strSMDesc)
        {
            priGetCurrentSalesman(strSMDesc);
            return ClsModelsCurrentSalesmanMSSQL;
        }

        private void priGetCurrentSalesman(string strSMDesc)
        {

            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand("SELECT SMCode, SMDesc, WHCode, CNCode FROM tblSalesman WHERE SMDesc='" + strSMDesc + "' ", myconnection);
            dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
                ClsModelsCurrentSalesman ClsModelsCurrentSalesman1MSSQL = new ClsModelsCurrentSalesman
                {
                    SMCode = dr["SMCode"].ToString(),
                    SMDesc = dr["SMDesc"].ToString(),
                    WHCode = dr["WHCode"].ToString(),
                    CNCode = dr["CNCode"].ToString(),
				};
                ClsModelsCurrentSalesmanMSSQL.Add(ClsModelsCurrentSalesman1MSSQL);
            }
            myconnection.Close();
        }


        [HttpGet]
        [Route("API/SWMGLWebAPI/Import/SalesmanReceivableList")]
        public IEnumerable<ClsModelsReceiveList2> GetReceivableList(string strSMCode, string strSMCNCode)
        {
            priGetReceivableList(strSMCode, strSMCNCode);
            return ClsModelsReceiveList2MSSQL;
        }

        private void priGetReceivableList(string strSMCode, string strSMCNCode)
        {

            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand("SELECT MinDate, Refer, ControlNo, ReceiveBalance FROM ViewAppReceivableList WHERE SMCode='" + strSMCode + "' AND CNCode = '" + strSMCNCode + "'", myconnection);
            dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
                ClsModelsReceiveList2 ClsModelsReceiveList21MSSQL = new ClsModelsReceiveList2
                {
                    MinDate = DateTime.Parse(dr["MinDate"].ToString()),
                    Refer = dr["Refer"].ToString(),
                    ControlNo = dr["ControlNo"].ToString(),
                    ReceiveBalance = double.Parse(dr["ReceiveBalance"].ToString()),
                };
                ClsModelsReceiveList2MSSQL.Add(ClsModelsReceiveList21MSSQL);
            }
            myconnection.Close();
        }


        [HttpGet]
        [Route("API/SWMGLWebAPI/Import/Stocks")]
        public IEnumerable<ClsModelsStocks> GetStocks()
        {
            privateGetStocks();
            return ClsModelsStocksMSSQL;
        }

        private void privateGetStocks()
        {
            string sqlStatement = "SELECT StockNumber, StockDesc, IB, Piece, UMCS, UMIB, UMPC, UCost, SPPC1, SPPI1, SPPP1, ";
            sqlStatement += "SPPC2, SPPI2, SPPP2, SPPC3, SPPI3, SPPP3, SPPC4, SPPI4, SPPP4, SPPC5, SPPI5, SPPP5, ";
            sqlStatement += "SPPC6, SPPI6, SPPP6, SPPC7, SPPI7, SPPP7, SPPC8, SPPI8, SPPP8, SPPC9, SPPI9, SPPP9, ";
            sqlStatement += "SPPC10, SPPI10, SPPP10,  Vatable FROM tblStocks WHERE Active=1";
            
            //string sqlStatement = "SELECT StockNumber, StockDesc, IB, Piece, UMCS, UMIB, UMPC, SPPC1, SPPI1, SPPP1, ";
            //sqlStatement += "SPPC2, SPPI2, SPPP2, SPPC3, SPPI3, SPPP3, SPPC4, SPPI4, SPPP4, SPPC5, SPPI5, SPPP5, ";
            //sqlStatement += "SPPC6, SPPI6, SPPP6, SPPC7, SPPI7, SPPP7, SPPC8, SPPI8, SPPP8, SPPC9, SPPI9, SPPP9, ";
            //sqlStatement += "SPPC10, SPPI10, SPPP10, SPPC11, SPPI11, SPPP11, ";
            //sqlStatement += "SPPC12, SPPI12, SPPP12, SPPC13, SPPI13, SPPP13, SPPC14, SPPI14, SPPP14, SPPC15, SPPI15, SPPP15, ";
            //sqlStatement += "SPPC16, SPPI16, SPPP16, SPPC17, SPPI17, SPPP17, SPPC18, SPPI18, SPPP18, SPPC19, SPPI19, SPPP19, ";
            //sqlStatement += "SPPC20, SPPI20, SPPP20, Vatable FROM tblStocks WHERE Active=1 AND ";
            //sqlStatement += "(SELECT CASE WHEN '" + strSPO + "'='01' THEN SPPC1+SPPI1+SPPP1 WHEN '" + strSPO + "'='02' THEN SPPC2+SPPI2+SPPP2 ";
            //sqlStatement += "WHEN '" + strSPO + "'='03' THEN SPPC3+SPPI3+SPPP3 WHEN '" + strSPO + "'='04' THEN SPPC4+SPPI4+SPPP4 ";
            //sqlStatement += "WHEN '" + strSPO + "'='05' THEN SPPC5+SPPI5+SPPP5 WHEN '" + strSPO + "'='06' THEN SPPC6+SPPI6+SPPP6 ";
            //sqlStatement += "WHEN '" + strSPO + "'='07' THEN SPPC7+SPPI7+SPPP7 WHEN '" + strSPO + "'='08' THEN SPPC8+SPPI8+SPPP8 ";
            //sqlStatement += "WHEN '" + strSPO + "'='09' THEN SPPC9+SPPI9+SPPP9 WHEN '" + strSPO + "'='10' THEN SPPC10+SPPI10+SPPP10 ";
            //sqlStatement += "WHEN '" + strSPO + "'='11' THEN SPPC11+SPPI11+SPPP11 WHEN '" + strSPO + "'='12' THEN SPPC12+SPPI12+SPPP12 ";
            //sqlStatement += "WHEN '" + strSPO + "'='13' THEN SPPC13+SPPI13+SPPP13 WHEN '" + strSPO + "'='14' THEN SPPC14+SPPI14+SPPP14 ";
            //sqlStatement += "WHEN '" + strSPO + "'='15' THEN SPPC15+SPPI15+SPPP15 WHEN '" + strSPO + "'='16' THEN SPPC16+SPPI16+SPPP16 ";
            //sqlStatement += "WHEN '" + strSPO + "'='17' THEN SPPC17+SPPI17+SPPP17 WHEN '" + strSPO + "'='18' THEN SPPC18+SPPI18+SPPP18 ";
            //sqlStatement += "WHEN '" + strSPO + "'='19' THEN SPPC19+SPPI19+SPPP19 WHEN '" + strSPO + "'='20' THEN SPPC20+SPPI20+SPPP20 ) <>0";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(sqlStatement, myconnection);
            dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
                ClsModelsStocks ClsModelsStocks1MSSQL = new ClsModelsStocks
                {
                    StockNumber = dr["StockNumber"].ToString(),
                    StockDesc = dr["StockDesc"].ToString(),
                    IB = int.Parse(dr["IB"].ToString()),
                    Piece = int.Parse(dr["Piece"].ToString()),
                    UMCS = dr["UMCS"].ToString(),
                    UMIB = dr["UMIB"].ToString(),
                    UMPC = dr["UMPC"].ToString(),
                    UCost = Convert.ToDouble(dr["UCost"].ToString()),
                    SPPC1 = double.Parse(dr["SPPC1"].ToString()),
                    SPPI1 = double.Parse(dr["SPPI1"].ToString()),
                    SPPP1 = double.Parse(dr["SPPP1"].ToString()),
                    SPPC2 = double.Parse(dr["SPPC2"].ToString()),
                    SPPI2 = double.Parse(dr["SPPI2"].ToString()),
                    SPPP2 = double.Parse(dr["SPPP2"].ToString()),
                    SPPC3 = double.Parse(dr["SPPC3"].ToString()),
                    SPPI3 = double.Parse(dr["SPPI3"].ToString()),
                    SPPP3 = double.Parse(dr["SPPP3"].ToString()),
                    SPPC4 = double.Parse(dr["SPPC4"].ToString()),
                    SPPI4 = double.Parse(dr["SPPI4"].ToString()),
                    SPPP4 = double.Parse(dr["SPPP4"].ToString()),
                    SPPC5 = double.Parse(dr["SPPC5"].ToString()),
                    SPPI5 = double.Parse(dr["SPPI5"].ToString()),
                    SPPP5 = double.Parse(dr["SPPP5"].ToString()),
                    SPPC6 = double.Parse(dr["SPPC6"].ToString()),
                    SPPI6 = double.Parse(dr["SPPI6"].ToString()),
                    SPPP6 = double.Parse(dr["SPPP6"].ToString()),
                    SPPC7 = double.Parse(dr["SPPC7"].ToString()),
                    SPPI7 = double.Parse(dr["SPPI7"].ToString()),
                    SPPP7 = double.Parse(dr["SPPP7"].ToString()),
                    SPPC8 = double.Parse(dr["SPPC8"].ToString()),
                    SPPI8 = double.Parse(dr["SPPI8"].ToString()),
                    SPPP8 = double.Parse(dr["SPPP8"].ToString()),
                    SPPC9 = double.Parse(dr["SPPC9"].ToString()),
                    SPPI9 = double.Parse(dr["SPPI9"].ToString()),
                    SPPP9 = double.Parse(dr["SPPP9"].ToString()),
                    SPPC10 = double.Parse(dr["SPPC10"].ToString()),
                    SPPI10 = double.Parse(dr["SPPI10"].ToString()),
                    SPPP10 = double.Parse(dr["SPPP10"].ToString()),
                    Vatable = (bool)dr["Vatable"],
                };
                ClsModelsStocksMSSQL.Add(ClsModelsStocks1MSSQL);
            }
            myconnection.Close();
        }

        [HttpGet]
        [Route("API/SWMGLWebAPI/Import/StocksCS")]
        public IEnumerable<ClsModelsStocksCS> GetStocksCS()
        {
            privateGetStocksCS();
            return ClsModelsStocksCSMSSQL;
        }

        private void privateGetStocksCS()
        {
            string sqlStatement = "SELECT StockNumber, StockDesc, IB, Piece, UMCS, UMIB, UMPC, UCost, SPPC1, SPPI1, SPPP1, ";
            sqlStatement += "SPPC2, SPPI2, SPPP2, SPPC3, SPPI3, SPPP3, SPPC4, SPPI4, SPPP4, SPPC5, SPPI5, SPPP5, ";
            sqlStatement += "SPPC6, SPPI6, SPPP6, SPPC7, SPPI7, SPPP7, SPPC8, SPPI8, SPPP8, SPPC9, SPPI9, SPPP9, ";
            sqlStatement += "SPPC10, SPPI10, SPPP10, Vatable FROM tblStocks WHERE Active=1";

            //string strSellingPriceOption = new ClsGetSomethingVarious().CashSalesSPO();

            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(sqlStatement, myconnection);
            dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
                ClsModelsStocksCS ClsModelsStocksCS1 = new ClsModelsStocksCS
                {
                    StockNumber = dr["StockNumber"].ToString(),
                    StockDesc = dr["StockDesc"].ToString(),
                    IB = int.Parse(dr["IB"].ToString()),
                    Piece = int.Parse(dr["Piece"].ToString()),
                    UMCS = dr["UMCS"].ToString(),
                    UMIB = dr["UMIB"].ToString(),
                    UMPC = dr["UMPC"].ToString(),
                    UCost = double.Parse(dr["UCost"].ToString()),
					SPPC1 = double.Parse(dr["SPPC1"].ToString()),
                    SPPI1 = double.Parse(dr["SPPI1"].ToString()),
                    SPPP1 = double.Parse(dr["SPPP1"].ToString()),
                    SPPC2 = double.Parse(dr["SPPC2"].ToString()),
                    SPPI2 = double.Parse(dr["SPPI2"].ToString()),
                    SPPP2 = double.Parse(dr["SPPP2"].ToString()),
                    SPPC3 = double.Parse(dr["SPPC3"].ToString()),
                    SPPI3 = double.Parse(dr["SPPI3"].ToString()),
                    SPPP3 = double.Parse(dr["SPPP3"].ToString()),
                    SPPC4 = double.Parse(dr["SPPC4"].ToString()),
                    SPPI4 = double.Parse(dr["SPPI4"].ToString()),
                    SPPP4 = double.Parse(dr["SPPP4"].ToString()),
                    SPPC5 = double.Parse(dr["SPPC5"].ToString()),
                    SPPI5 = double.Parse(dr["SPPI5"].ToString()),
                    SPPP5 = double.Parse(dr["SPPP5"].ToString()),
                    SPPC6 = double.Parse(dr["SPPC6"].ToString()),
                    SPPI6 = double.Parse(dr["SPPI6"].ToString()),
                    SPPP6 = double.Parse(dr["SPPP6"].ToString()),
                    SPPC7 = double.Parse(dr["SPPC7"].ToString()),
                    SPPI7 = double.Parse(dr["SPPI7"].ToString()),
                    SPPP7 = double.Parse(dr["SPPP7"].ToString()),
                    SPPC8 = double.Parse(dr["SPPC8"].ToString()),
                    SPPI8 = double.Parse(dr["SPPI8"].ToString()),
                    SPPP8 = double.Parse(dr["SPPP8"].ToString()),
                    SPPC9 = double.Parse(dr["SPPC9"].ToString()),
                    SPPI9 = double.Parse(dr["SPPI9"].ToString()),
                    SPPP9 = double.Parse(dr["SPPP9"].ToString()),
                    SPPC10 = double.Parse(dr["SPPC10"].ToString()),
                    SPPI10 = double.Parse(dr["SPPI10"].ToString()),
                    SPPP10 = double.Parse(dr["SPPP10"].ToString()),
                    Vatable = (bool)dr["Vatable"],
                };
                ClsModelsStocksCSMSSQL.Add(ClsModelsStocksCS1);
            }
            myconnection.Close();
        }

		[HttpGet]
		[Route("API/Import/GetCSBalance")]
		public async Task<ActionResult<IEnumerable<ClsModelStocksCSBalance>>> GetCategoryList(string cncode, string whcode)
		{
			var result = new List<ClsModelStocksCSBalance>();
            var query = "SELECT StockNumber, IB, Piece, SUM(ConvertedQty) AS ConvertedQty FROM ViewInventory ";
                query += "WHERE CNCode = @CNCode AND WHCode = @WHCode GROUP BY StockNumber, IB, Piece";

            try
            {
                using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });
                cmd.Parameters.Add(new SqlParameter("@WHCode", SqlDbType.VarChar) { Value = whcode });

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    result.Add(new ClsModelStocksCSBalance
                    {
                        StockNumber = reader["StockNumber"].ToString(),
                        IB = Convert.ToInt32(reader["IB"].ToString()),
                        Piece = Convert.ToInt32(reader["Piece"].ToString()),
                        ConvertedQty = Convert.ToInt32(reader["ConvertedQty"].ToString()),
                    });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving category list: {ex.Message}");
            }
		}

		[HttpGet]
        [Route("API/SWMGLWebAPI/Import/DiscountType")]
        public IEnumerable<ClsModelsDiscType> GetDiscountType()
        {
            GetDiscountType1();
            return ClsModelsDiscTypeMSSQL;
        }

        private void GetDiscountType1()
        {
            string sqlStatement = "SELECT PA, AT FROM ViewPA WHERE ORDiscountAccount = 1";

            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(sqlStatement, myconnection);
            dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
                ClsModelsDiscType ClsModelsDiscType1 = new ClsModelsDiscType
                {
                    PA = dr["PA"].ToString(),
                    AT = dr["AT"].ToString(),
                };
                ClsModelsDiscTypeMSSQL.Add(ClsModelsDiscType1);
            }
            myconnection.Close();
        }


        [HttpGet]
        [Route("API/SWMGLWebAPI/Import/tblPricingSetup")]
        public IEnumerable<ClstblPricingSetup> GettblPricingSetup()
        {
            GettblPricingSetup1();
            return ClstblPricingSetupMSSQL;
        }

        private void GettblPricingSetup1()
        {
            string sqlStatement = "SELECT PKCode, ControlNo, StockNumber, StockDesc, CSPrice, IBPrice, PCPrice, D1, D2, D3, IB, Piece, VAT FROM ViewAppPricingSetup";

            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(sqlStatement, myconnection);
            dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
                ClstblPricingSetup ClstblPricingSetup1 = new ClstblPricingSetup
                {
                    PKCode = dr["PKCode"].ToString(),
                    ControlNo = dr["ControlNo"].ToString(),
                    StockNumber = dr["StockNumber"].ToString(),
                    StockDesc = dr["StockDesc"].ToString(),
                    CSPrice = double.Parse(dr["CSPrice"].ToString()),
                    IBPrice = double.Parse(dr["IBPrice"].ToString()),
                    PCPrice = double.Parse(dr["PCPrice"].ToString()),
                    D1 = double.Parse(dr["D1"].ToString()),
                    D2 = double.Parse(dr["D2"].ToString()),
                    D3 = double.Parse(dr["D3"].ToString()),
                    IB = int.Parse(dr["IB"].ToString()),
                    Piece = int.Parse(dr["Piece"].ToString()),
                    VAT = (bool)dr["VAT"],
                };
                ClstblPricingSetupMSSQL.Add(ClstblPricingSetup1);
            }
            myconnection.Close();
        }
    }
}
