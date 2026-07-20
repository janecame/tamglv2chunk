using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;
using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;

namespace TAMGLWebAPI.Controllers
{
    [ApiController]
    public class GetListAllController : ControllerBase
    {
        SqlConnection myconnection, myconnection2;
        SqlCommand mycommand;
        SqlDataReader myreader;

		

		[HttpGet]
        [Route("API/GetListtblCustomerAll")]
        public IEnumerable<ModeltblCustomerList1> GetListtblCustomerAll( string strURICNCode)
        {
            List<ModeltblCustomerList1> ModeltblCustomerListAllMSSQL = new List<ModeltblCustomerList1>();
            string sqlStatement = $"SELECT ControlNo, CustName, SPCode FROM tblCustomer WHERE CNCode='" + strURICNCode + "' ORDER BY CustName";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(sqlStatement, myconnection);
            myreader = mycommand.ExecuteReader();
            while (myreader.Read())
            {
                ModeltblCustomerList1 ModeltblCustomerListAll1 = new ModeltblCustomerList1
                {
                    ControlNo = myreader["ControlNo"].ToString(),
                    CustName = myreader["CustName"].ToString(),
                    SPCode = myreader["SPCode"].ToString(),
                };
                ModeltblCustomerListAllMSSQL.Add(ModeltblCustomerListAll1);
            }
            myconnection.Close();
            return ModeltblCustomerListAllMSSQL;
        }

        [HttpGet]
        [Route("API/GetListtblMOP")]
        public IEnumerable<ModellisttblMOP> GetListtblMOP()
        {
            List<ModellisttblMOP> ModellisttblMOPlMSSQL = new List<ModellisttblMOP>();
            string sqlStatement = $"SELECT MopCode, MopDesc FROM tblMOP  ORDER BY MopDesc";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(sqlStatement, myconnection);
            myreader = mycommand.ExecuteReader();
            while (myreader.Read())
            {
                ModellisttblMOP ModeltblCustomerListAll1 = new ModellisttblMOP
                {
                    MopCode = myreader["MopCode"].ToString(),
                    MopDesc = myreader["MopDesc"].ToString()
                };
                ModellisttblMOPlMSSQL.Add(ModeltblCustomerListAll1);
            }
            myconnection.Close();
            return ModellisttblMOPlMSSQL;
        }


		[HttpGet]
		[Route("API/PendingPOList")]
		public async Task<ActionResult<IEnumerable<ModelViewListOfPendingPO>>> GetChannelList(string cncode)
		{
			var result = new List<ModelViewListOfPendingPO>();
			var query = "SELECT IC, DocNum, TDate, CustName, Term FROM ViewListOfPendingPO WHERE CNCode = @CNCode ORDER BY DocNum ASC";

			try
			{
				using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var cmd = new SqlCommand(query, conn);
				cmd.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });

				await conn.OpenAsync();
				using var reader = await cmd.ExecuteReaderAsync();
				while (await reader.ReadAsync())
				{
					result.Add(new ModelViewListOfPendingPO 
					{ 
					
						IC = reader["IC"].ToString(),
						DocNum = reader["DocNum"].ToString(),
						TDate = Convert.ToDateTime(reader["TDate"].ToString()),
                        CustName = reader["CustName"].ToString(),
                        Term = Convert.ToInt32(reader["Term"].ToString())
					});
				}
				return Ok(result);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Error retrieving channel list: {ex.Message}");
			}
		}

		[HttpGet]
		[Route("API/WebAPI/GetPOData")]
		public ModelGetViewPO1 GetPurchaseOrderData(string strURIIC)
		{
            ModelGetViewPO1 Model6 = new ModelGetViewPO1();
			string sqlStatement = $"SELECT IC, DocNum, TDate, ControlNo, CustName, Term, Remarks, Reference  " +
				$" FROM ViewPO1 WHERE IC = '{strURIIC}'";

			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();

			myconnection2 = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection2.Open();

			mycommand = new SqlCommand(sqlStatement, myconnection);
			myreader = mycommand.ExecuteReader();
			if (myreader.HasRows)
			{
				myreader.Read();
				Model6.IC = myreader["IC"].ToString();
				Model6.DocNum = myreader["DocNum"].ToString();
				//Model6.WHCode = myreader["WHCode"].ToString();
				Model6.TDate = myreader["TDate"].ToString();
				//Model6.ASMCode = myreader["ASMCode"].ToString();
				Model6.CustName = myreader["CustName"].ToString();
				Model6.ControlNo = myreader["ControlNo"].ToString();
				Model6.Remarks = myreader["Remarks"].ToString();
				Model6.Term = int.Parse(myreader["Term"].ToString());
				//Model6.SOAmt = double.Parse(myreader["SOAmt"].ToString());
				Model6.Reference = myreader["Reference"].ToString();
				
				myreader.Close();

				// Fetch Signatories
				string sqlSig = $"SELECT PSID, ASID, RVID, RCID FROM tblPOSignatories WHERE IC = '{strURIIC}'";
				using (var cmdSig = new SqlCommand(sqlSig, myconnection))
				using (var readerSig = cmdSig.ExecuteReader())
				{
					if (readerSig.Read())
					{
						Model6.PSID = readerSig["PSID"] != DBNull.Value ? readerSig["PSID"].ToString() : "";
						Model6.ASID = readerSig["ASID"] != DBNull.Value ? readerSig["ASID"].ToString() : "";
						Model6.RVID = readerSig["RVID"] != DBNull.Value ? readerSig["RVID"].ToString() : "";
						Model6.RCID = readerSig["RCID"] != DBNull.Value ? readerSig["RCID"].ToString() : "";
					}
				}
				
				Model6.ModelSubModelGetViewPO2 = new ClsFrancisVarious().GettblPO2(strURIIC, myconnection2);
			}
			myconnection.Close();
			myconnection2.Close();
			return Model6;
		}

		[HttpGet]
		[Route("API/SuggestedOrder")]
		public async Task<ActionResult<IEnumerable<ModelSuggestedOrder>>> GetSuggestedOrders(
	[FromQuery] string SupplierCode,
	[FromQuery] DateTime DTBeginDate,
	[FromQuery] DateTime DTEndDate,
	[FromQuery] DateTime AsOfDate,
	[FromQuery] string WHCode)
		{
			var result = new List<ModelSuggestedOrder>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand("usp_SuggestedOrder3", connection))
			{
				command.CommandType = CommandType.StoredProcedure;
				command.Parameters.Add("@ParamBeginDate3", SqlDbType.DateTime).Value = DTBeginDate;
				command.Parameters.Add("@ParamEndDate3", SqlDbType.DateTime).Value = DTEndDate;
				command.Parameters.Add("@ParamSupplierCode3", SqlDbType.VarChar).Value = SupplierCode;
				command.Parameters.Add("@ParamWHCode3", SqlDbType.VarChar).Value = WHCode;
				command.Parameters.Add("@ParamAsOfDate3", SqlDbType.DateTime).Value = AsOfDate;

				await connection.OpenAsync();
				using (var reader = await command.ExecuteReaderAsync())
				{
					while (await reader.ReadAsync())
					{
						var aveSalesQty = Convert.ToInt32(reader["AveSalesQty"].ToString());
						var leadTime = Convert.ToInt32(reader["FldLeadTime"].ToString());
						var invBal = Convert.ToInt32(reader["InvBal"].ToString());
						var leadTimeDemand = aveSalesQty * leadTime;
						var suggestedOrderQty = Math.Max(leadTimeDemand - invBal, 0);
						var ucost = Convert.ToDouble(reader["UCost"].ToString());
						result.Add(new ModelSuggestedOrder
						{
							StockNumber = reader["StockNumber"].ToString(),
							StockDesc = reader["StockDesc"].ToString(),
							FldLeadTime = leadTime,
							AveSalesQty = aveSalesQty,
							InvBal = invBal,
							LeadTimeDemand = leadTimeDemand,
							SuggestedOrderQty = suggestedOrderQty,
							UCost = ucost
						});
					}
				}
			}

			return result;
		}
	}
}
