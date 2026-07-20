using TAMGLWebAPI.FldrClass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data.Common;
using System.Data;
using System.Net;
using TAMGLWebAPI.FldrModel;

namespace TAMGLWebAPI.Controllers
{

	[ApiController]
	public class RodrigoInsertController : ControllerBase
	{
		SqlConnection myconnection;
		SqlCommand mycommand;


		[HttpPost]
		[Route("API/GFSWEBAPI/GFSWEBAPIInsertEntry/InserttblTitleAcct")]
		public HttpResponseMessage PostTitleAccount(AcctTitle AcctTitle1)
		{
			string SqlStatement = "INSERT INTO tblTitleAcct (AcctNo, TitleAcct, FSClass, FCCode, SCCode, NormalBal, UsageCode) ";
			SqlStatement += "Values (@_AcctNo, @_TitleAcct, @_FSClass, @_FCCode, @_SCCode, @_NormalBal, @_UsageCode) ";
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();

			mycommand = new SqlCommand(SqlStatement, myconnection);
			mycommand.Parameters.Add("_AcctNo", SqlDbType.VarChar).Value = AcctTitle1.AcctNo;
			mycommand.Parameters.Add("_TitleAcct", SqlDbType.VarChar).Value = AcctTitle1.TitleAcct;
			mycommand.Parameters.Add("_FSClass", SqlDbType.VarChar).Value = AcctTitle1.FSClass;
			mycommand.Parameters.Add("_FCCode", SqlDbType.VarChar).Value = AcctTitle1.FCCode;
			mycommand.Parameters.Add("_SCCode", SqlDbType.VarChar).Value = AcctTitle1.SCCode;
			mycommand.Parameters.Add("_NormalBal", SqlDbType.VarChar).Value = AcctTitle1.NormalBal;
			mycommand.Parameters.Add("_UsageCode", SqlDbType.VarChar).Value = AcctTitle1.UsageCode;
			mycommand.ExecuteNonQuery();
			myconnection.Close();
			return new HttpResponseMessage(HttpStatusCode.OK);
		}

		[HttpPost]
		[Route("API/WEBAPI/Departments/AddDepartment1")]
		public string AddDepartment([FromBody] Department1 department)
		{
			if (department == null || string.IsNullOrEmpty(department.D1Code))
			{
				return "Invalid department data.";
			}

			try
			{
				string sqlStatement = "INSERT INTO tblDept1 (D1Code, D1Desc) VALUES (@D1Code, @D1Desc)";
				using (SqlConnection connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				{
					connection.Open();
					using (SqlCommand command = new SqlCommand(sqlStatement, connection))
					{
						command.Parameters.AddWithValue("@D1Code", department.D1Code);
						command.Parameters.AddWithValue("@D1Desc", department.D1Desc);

						command.ExecuteNonQuery();
					}
				}
				return "Success";
			}
			catch (SqlException ex)
			{
				// Log exception here if necessary
				return "Internal server error: " + ex.Message;
			}
			catch (Exception ex)
			{
				// Log exception here if necessary
				return "Error: " + ex.Message;
			}
		}

		[HttpPost]
        [Route("API/WEBAPI/Departments/AddDepartment2")]
        public string AddDepartment2([FromBody] Department2 department2)
        {
            if (department2 == null || string.IsNullOrEmpty(department2.D2Code))
            {
                return "Invalid department data.";
            }

            try
            {
                string sqlStatement = "INSERT INTO tblDept2 (D2Code, D2Desc) VALUES (@D2Code, @D2Desc)";
                using (SqlConnection connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(sqlStatement, connection))
                    {
                        command.Parameters.AddWithValue("@D2Code", department2.D2Code);
                        command.Parameters.AddWithValue("@D2Desc", department2.D2Desc);

                        command.ExecuteNonQuery();
                    }
                }
                return "Success";
            }
            catch (SqlException ex)
            {
                // Log exception here if necessary
                return "Internal server error: " + ex.Message;
            }
            catch (Exception ex)
            {
                // Log exception here if necessary
                return "Error: " + ex.Message;
            }
        }

		[HttpPost]
		[Route("API/WEBAPI/Departments/UpdateDepartment2")]
		public string UpdateDepartment2([FromBody] Department2 department)
		{
			if (department == null || string.IsNullOrEmpty(department.D2Code))
			{
				return "Invalid department data.";
			}

			try
			{
				string sqlStatement = "UPDATE tblDept2 SET D2Desc = @D2Desc WHERE D2Code = @D2Code";
				using (SqlConnection connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				{
					connection.Open();
					using (SqlCommand command = new SqlCommand(sqlStatement, connection))
					{
						command.Parameters.AddWithValue("@D2Code", department.D2Code);
						command.Parameters.AddWithValue("@D2Desc", department.D2Desc);

						int rowsAffected = command.ExecuteNonQuery();
						if (rowsAffected > 0)
						{
							return "Success";
						}
						else
						{
							return "Department not found.";
						}
					}
				}
			}
			catch (SqlException ex)
			{
				// Log exception here if necessary
				return "Internal server error: " + ex.Message;
			}
			catch (Exception ex)
			{
				// Log exception here if necessary
				return "Error: " + ex.Message;
			}
		}


		[HttpPost]
        [Route("API/WEBAPI/Departments/AddPA")]
        public string AddPA([FromBody] PostingAccount PA1)
        {

            try
            {
                string sqlStatement = "INSERT INTO tblPA (PA,AcctNo,D1Code, D2Code) VALUES (@PA,@AcctNo,@D1Code,@D2Code)";
                using (SqlConnection connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(sqlStatement, connection))
                    {
                        command.Parameters.AddWithValue("@PA", PA1.AcctNo + PA1.D1Code + PA1.D2Code);
                        command.Parameters.AddWithValue("@AcctNo", PA1.AcctNo);
                        command.Parameters.AddWithValue("@D1Code", PA1.D1Code);
                        command.Parameters.AddWithValue("@D2Code", PA1.D2Code);

                        command.ExecuteNonQuery();
                    }
                }
                return "Success";
            }
            catch (SqlException ex)
            {
                // Log exception here if necessary
                return "Internal server error: " + ex.Message;
            }
            catch (Exception ex)
            {
                // Log exception here if necessary
                return "Error: " + ex.Message;
            }
        }


		/*----------------------entries-------------------------------*/

	

			[HttpPost]
			[Route("API/WEBAPI/InsertCustomer")]
			public IActionResult InsertCustomer(ClsModelCustomerInfo req)
			{
				try
				{
					var varAutoNumCustCode = new ClsRodrigoAutoNum().GetCustomerAutoNum(req.cnCode, req.nType);
					var varAutoNumControlNo = $"{varAutoNumCustCode}{req.cnCode}{req.nType}";

					string sqlStatement = @"
		INSERT INTO tblCustomer 
		(ControlNo, CustCode, CustName, ContactNo, Address, ChannelCode, GACode, Term, CreditLimit, NType, ContactPerson, TIN, SPCode, CNCode) 
		VALUES 
		(@ControlNo, @CustCode, @CustName, @ContactNo, @Address, @ChannelCode, @GACode,  @Term, @CreditLimit, @NType, @ContactPerson, @TIN, @SPCode, @cnCode)";


					string sqlStatement1 = @"INSERT INTO tblCustomerSalesman (ControlNo, RowNum, SMCode) VALUES (@ControlNo, @RowNum, @SMCode)";

					string sqlStatement2 = @"INSERT INTO tblCustomerCollector (ControlNo, RowNum, CollectCode) VALUES (@ControlNo, @RowNum, @CollectCode)";
					using (SqlConnection connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
					{
						connection.Open();

						// Insert main customer info
						using (SqlCommand command = new SqlCommand(sqlStatement, connection))
						{
							command.Parameters.Add("@ControlNo", SqlDbType.VarChar).Value = varAutoNumControlNo;
							command.Parameters.Add("@CustCode", SqlDbType.VarChar).Value = varAutoNumCustCode;
							command.Parameters.Add("@CustName", SqlDbType.VarChar).Value = req.name;
							command.Parameters.Add("@ContactNo", SqlDbType.VarChar).Value = req.contactNo;
							command.Parameters.Add("@Address", SqlDbType.VarChar).Value = req.address;
							command.Parameters.Add("@ChannelCode", SqlDbType.VarChar).Value = req.channelCode;
							command.Parameters.Add("@GACode", SqlDbType.VarChar).Value = req.gaCode;
							//command.Parameters.Add("@CollectCode", SqlDbType.VarChar).Value = req.collectCode;
							command.Parameters.Add("@Term", SqlDbType.Int).Value = int.Parse(req.term ?? "0");
							command.Parameters.Add("@CreditLimit", SqlDbType.Money).Value = decimal.Parse(req.creditLimit ?? "0");
							command.Parameters.Add("@NType", SqlDbType.VarChar).Value = req.nType;
							command.Parameters.Add("@ContactPerson", SqlDbType.VarChar).Value = req.contactPerson;
							command.Parameters.Add("@TIN", SqlDbType.VarChar).Value = req.tin;
							command.Parameters.Add("@SPCode", SqlDbType.VarChar).Value = req.spCode;
							command.Parameters.Add("@cnCode", SqlDbType.VarChar).Value = req.cnCode;

							command.ExecuteNonQuery();
						}

						// Insert each salesman
						if (req.SubModelCustomerSalesMan != null)
						{
							int rowNum = 0;
							foreach (var sm in req.SubModelCustomerSalesMan)
							{
								using (SqlCommand commandSm = new SqlCommand(sqlStatement1, connection))
								{
									commandSm.Parameters.Add("@ControlNo", SqlDbType.VarChar).Value = varAutoNumControlNo;
									commandSm.Parameters.Add("@RowNum", SqlDbType.Int).Value = rowNum++;
									commandSm.Parameters.Add("@SMCode", SqlDbType.VarChar).Value = sm.SMCode;

									commandSm.ExecuteNonQuery();
								}
							}
						}
					if (req.SubModelCustomerCollector != null) 
					{
                        int rowNum = 0;
                        foreach (var collect in req.SubModelCustomerCollector)
                        {
                            using (SqlCommand commandSm = new SqlCommand(sqlStatement2, connection))
                            {
                                commandSm.Parameters.Add("@ControlNo", SqlDbType.VarChar).Value = varAutoNumControlNo;
                                commandSm.Parameters.Add("@RowNum", SqlDbType.Int).Value = rowNum++;
                                commandSm.Parameters.Add("@CollectCode", SqlDbType.VarChar).Value = collect.CollectCode;

                                commandSm.ExecuteNonQuery();
                            }
                        }

                    }
					}

					return Ok("Customer information has been inserted successfully"); // Success response
				}
				catch (Exception ex)
				{
					// Return clean message to client
					return StatusCode(500, new { message = $"Insert failed: {ex.Message}" });
				}
			}




		[HttpPost]
		[Route("API/WEBAPI/InsertProduct")]
		public async Task<IActionResult> InsertProductAsync([FromBody] ModelProductInfo model)
		{
			try
			{
				var stockNumber = await new ClsAutoNum().AutoNumber("tblStocks", "StockNumber", 5);

				string sql = @"
			INSERT INTO tblStocks (
				StockNumber, StockCode, StockDesc, CatCode, SupplierCode, UCost, ReorderPoint, MaintainingBal,
				VATAmt, IB, Piece, UMCS, UMIB, UMPC, SPPC1, SPPI1, SPPP1, CNCode
			) VALUES (
				@StockNumber, @StockCode, @StockDesc, @CatCode, @SupplierCode, @UCost, @ReorderPoint, @MaintainingBal,
				@VATAmt, @IB, @Piece, @UMCS, @UMIB, @UMPC, @SPPC1, @SPPI1, @SPPP1, @CNCode
			)";

				using (SqlConnection conn = new SqlConnection(new ClsGetConnection().PlsConnect()))
				using (SqlCommand cmd = new SqlCommand(sql, conn))
				{
					cmd.Parameters.Add("@StockNumber", SqlDbType.VarChar).Value = stockNumber;
					cmd.Parameters.Add("@StockCode", SqlDbType.VarChar).Value = model.StockCode;
					cmd.Parameters.Add("@StockDesc", SqlDbType.VarChar).Value = model.StockDesc;
					cmd.Parameters.Add("@CatCode", SqlDbType.VarChar).Value = model.CatCode;
					cmd.Parameters.Add("@SupplierCode", SqlDbType.VarChar).Value = model.SupplierCode;
					cmd.Parameters.Add("@UCost", SqlDbType.Money).Value = model.UCost;
					cmd.Parameters.Add("@ReorderPoint", SqlDbType.Int).Value = model.ReorderPoint;
					cmd.Parameters.Add("@MaintainingBal", SqlDbType.Int).Value = model.MaintainingBal;
					cmd.Parameters.Add("@VATAmt", SqlDbType.Money).Value = model.VATAmt;
					cmd.Parameters.Add("@IB", SqlDbType.Int).Value = model.IB;
					cmd.Parameters.Add("@Piece", SqlDbType.Int).Value = model.Piece;
					cmd.Parameters.Add("@UMCS", SqlDbType.VarChar).Value = model.UMCS;
					cmd.Parameters.Add("@UMIB", SqlDbType.VarChar).Value = model.UMIB;
					cmd.Parameters.Add("@UMPC", SqlDbType.VarChar).Value = model.UMPC;
					cmd.Parameters.Add("@SPPC1", SqlDbType.Money).Value = model.SPPC1;
					cmd.Parameters.Add("@SPPI1", SqlDbType.Money).Value = model.SPPI1;
					cmd.Parameters.Add("@SPPP1", SqlDbType.Money).Value = model.SPPP1;
					cmd.Parameters.Add("@CNCode", SqlDbType.VarChar).Value = model.CNCode;

					await conn.OpenAsync();
					await cmd.ExecuteNonQueryAsync();
				}

				return Ok(new { message = "Product inserted successfully", stockNumber });
			}
			catch (Exception ex)
			{
				// Optional: log exception here
				return StatusCode(500, new { message = $"Insert failed: {ex.Message}" });
			}
		}



		/*-----------------------------------------------------*/

	}

	
}



		