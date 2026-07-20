using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;
using System.Net;
using System.Reflection;
using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using static TAMGLWebAPI.FldrModel.ModeltblCS2;

namespace TAMGLWebAPI.Controllers
{
	[ApiController]
	public class MLinkController : ControllerBase
	{
		SqlConnection myconnection, myconnection2;
		SqlDataReader myreader;
		SqlCommand mycommand;

		[HttpGet]
		[Route("API/MLink/GetUnpostedCashSales")]
		public async Task<ActionResult<IEnumerable<ModeltblCSUnposted>>> GettblCSUnpostedList(string cncode)
		{
			var result = new List<ModeltblCSUnposted>();
			var query = @"SELECT FldGuid, OrderDate, CustName, Reference, SMDesc, TotalAmt, Remarks, UploadDate,
			UploadTime FROM tblCS1 WHERE CNCode = @CNCode AND Pending = 1 AND CancelTrans = 0 ORDER BY OrderDate";

			try
			{
				using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var cmd = new SqlCommand(query, conn);
				cmd.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });

				await conn.OpenAsync();
				using var reader = await cmd.ExecuteReaderAsync();
				while (await reader.ReadAsync())
				{
					result.Add(new ModeltblCSUnposted
					{
						FldGuid = reader["FldGuid"].ToString(),
						OrderDate = Convert.ToDateTime(reader["OrderDate"].ToString()),
						CustName = reader["CustName"].ToString(),
						Reference = reader["Reference"].ToString(),
						SMDesc = reader["SMDesc"].ToString(),
						TotalAmt = Convert.ToDouble(reader["TotalAmt"].ToString()),
						Remarks = reader["Remarks"].ToString(),
						UploadDate = Convert.ToDateTime(reader["UploadDate"].ToString()),
						UploadTime = reader["UploadTime"].ToString(),
					});
				}
				return Ok(result);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Error retrieving category list: {ex.Message}");
			}
		}

        /// Unposted SO List
        [HttpGet]
        [Route("API/MLink/GetUnpostedSalesOrder")]
        public async Task<ActionResult<IEnumerable<ModeltblSOUnposted>>> GettblSOUnpostedList(string cncode)
        {
            var result = new List<ModeltblSOUnposted>();
            var query = @"SELECT FldGuid, DocNum, OrderDate, CustName,  SMDesc, TotalAmt, Remarks, UploadDate,
			UploadTime FROM tblSO1 WHERE CNCode = @CNCode AND Pending = 1 AND CancelTrans = 0 ORDER BY OrderDate";

            try
            {
                using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    result.Add(new ModeltblSOUnposted
                    {
                        FldGuid = reader["FldGuid"].ToString(),
						DocNum = reader["DocNum"].ToString(),
                        OrderDate = Convert.ToDateTime(reader["OrderDate"].ToString()),
                        CustName = reader["CustName"].ToString(),
                        //Reference = reader["Reference"].ToString(),
                        SMDesc = reader["SMDesc"].ToString(),
                        TotalAmt = Convert.ToDouble(reader["TotalAmt"].ToString()),
                        Remarks = reader["Remarks"].ToString(),
                        UploadDate = Convert.ToDateTime(reader["UploadDate"].ToString()),
                        UploadTime = reader["UploadTime"].ToString(),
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
		[Route("API/Mlink/GettblCSData")]
		public ModeltblCS1 GetSalesOrderData(string strURIFldGuid)
		{
			ModeltblCS1 model = null;

			string sqlStatement = @"
        SELECT FldGuid, OrderDate, ControlNo, CustName, Reference, 
               SMCode, SMDesc, TotalAmt, WHCode, CNCode, Remarks
        FROM ViewLinkCS1
        WHERE FldGuid = @FldGuid";

			using (SqlConnection conn = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (SqlCommand cmd = new SqlCommand(sqlStatement, conn))
			{
				cmd.Parameters.Add("@FldGuid", SqlDbType.VarChar).Value = strURIFldGuid;

				conn.Open();
				using (SqlDataReader reader = cmd.ExecuteReader())
				{
					if (reader.Read())
					{
						model = new ModeltblCS1
						{
							FldGuid = reader["FldGuid"].ToString(),
							OrderDate = Convert.ToDateTime(reader["OrderDate"]),
							Reference = reader["Reference"].ToString(),
							ControlNo = reader["ControlNo"].ToString(),
							CustName = reader["CustName"].ToString(),
							SMCode = reader["SMCode"].ToString(),
							SMDesc = reader["SMDesc"].ToString(),
							TotalAmt = Convert.ToDouble(reader["TotalAmt"]),
							WHCode = reader["WHCode"].ToString(),
							CNCode = reader["CNCode"].ToString(),
							Remarks = reader["Remarks"].ToString()
						};
					}
				}
			}

			// Reuse a second connection only if GettblCS2 requires it
			if (model != null)
			{
				using (SqlConnection conn2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
				{
					conn2.Open();
					model.ModelSubtblMain2 = new ClsFrancisVarious().GettblCS2(strURIFldGuid, conn2);
				}
			}

			return model ?? new ModeltblCS1();
		}




        [HttpGet]
        [Route("API/Mlink/GettblSOData")]
        public ModeltblSO1 GetSalesOrder1Data(string strURIFldGuid)
        {
            ModeltblSO1 model = null;

            string sqlStatement = @"
        SELECT FldGuid, OrderDate, ControlNo, CustName,  
               SMCode, SMDesc, TotalAmt, CNCode, Remarks, PONum
        FROM ViewLinkSO1
        WHERE FldGuid = @FldGuid";

            using (SqlConnection conn = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (SqlCommand cmd = new SqlCommand(sqlStatement, conn))
            {
                cmd.Parameters.Add("@FldGuid", SqlDbType.VarChar).Value = strURIFldGuid;

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        model = new ModeltblSO1
                        {
                            FldGuid = reader["FldGuid"].ToString(),
                            OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                            //Reference = reader["Reference"].ToString(),
                            ControlNo = reader["ControlNo"].ToString(),
                            CustName = reader["CustName"].ToString(),
                            SMCode = reader["SMCode"].ToString(),
                            SMDesc = reader["SMDesc"].ToString(),
                            TotalAmt = Convert.ToDouble(reader["TotalAmt"]),
                            //WHCode = reader["WHCode"].ToString(),
                            //CNCode = reader["CNCode"].ToString(),
                            Remarks = reader["Remarks"].ToString(),
							PONum = reader["PONum"].ToString()

                        };
                    }
                }
            }

            // Reuse a second connection only if GettblCS2 requires it
            if (model != null)
            {
                using (SqlConnection conn2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    conn2.Open();
                    model.ModeltblSO2 = new ClsFrancisVarious().GettblSO2(strURIFldGuid, conn2);
                }
            }

            return model ?? new ModeltblSO1();
        }

        [HttpPut]
		[Route("API/SWMGLWebAPI/EditData/ActivityDate")]
		public async Task<HttpResponseMessage> EditActivityDate(ViewAppKey ViewAppKey1)
		{
			// Get Azure-local time asynchronously
			DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime();

			// Use parameterized SQL to avoid injection
			string sqlStatement = "UPDATE tblFieldNo SET ActivityDate = @_ActivityDate WHERE Field1 = @_Field1";

			// Use 'using' blocks for proper disposal
			using (SqlConnection myConnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (SqlCommand myCommand = new SqlCommand(sqlStatement, myConnection))
			{
				await myConnection.OpenAsync();

				// Add parameters explicitly typed
				myCommand.Parameters.Add("@_ActivityDate", SqlDbType.SmallDateTime).Value = deDate;
				myCommand.Parameters.Add("@_Field1", SqlDbType.VarChar).Value = ViewAppKey1.Field1;

				await myCommand.ExecuteNonQueryAsync();
			}

			return new HttpResponseMessage(HttpStatusCode.OK);
		}
	}
}
