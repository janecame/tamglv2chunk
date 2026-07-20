using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Net;
using System.Reflection;
using System.Transactions;
using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;

namespace TAMGLWebAPI.Controllers
{
	[ApiController]
	public class FrancisBookingController : ControllerBase
	{
		SqlConnection myconnection, myconnection2;
		SqlCommand mycommand;
		SqlDataReader myreader;
		SqlTransaction mytransaction;


		[HttpGet]
		[Route("API/WebAPI/GetListDeliverBatching")]
		public async Task<ActionResult<IEnumerable<ModelDeliveryBatching>>> GetDeliveryBatching()
		{
			var sql = "SELECT * FROM ViewDeliveryBatching ORDER BY DocNum";
			var results = new List<ModelDeliveryBatching>();

			await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			await connection.OpenAsync();

			await using var command = new SqlCommand(sql, connection);
			await using var reader = await command.ExecuteReaderAsync();

			while (await reader.ReadAsync())
			{
				var item = new ModelDeliveryBatching
				{
					IC = reader["IC"].ToString(),
					DocNum = reader["DocNum"].ToString(),
					TDate = reader.GetDateTime(reader.GetOrdinal("TDate")),
					CustName = reader["CustName"].ToString(),
					WHDesc = reader["WHDesc"].ToString(),
					ActSalesman = reader["ActSalesman"].ToString(),
					GADesc = reader["GADesc"].ToString(),
					SOAmt = Convert.ToDouble(reader["SOAmt"]),
					Post = reader.GetBoolean(reader.GetOrdinal("Post"))
				};
				results.Add(item);
			}

			return Ok(results);
		}

		/// PickList Function 
		[HttpPost]
		[Route("API/WEBAPI/InsertUpdatePicklist")]
		public async Task<string> InsertUpdatePicklist(ModeltblPLNumber ModeltblPLNumber1)
		{
			const int maxRetryCount = 5;
			int retryCount = 0;

			while (retryCount <= maxRetryCount)
			{
				myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
				await myconnection.OpenAsync();
				mytransaction = myconnection.BeginTransaction(System.Data.IsolationLevel.Serializable);
				try
				{
					//mycommand = new SqlCommand($"SELECT Count(*) FROM tblmain1 WHERE Reference ='{ClsModelTblMain11.Reference}' AND Voucher = '{ClsModelTblMain11.Voucher}' ", myconnection, mytransaction);
					//int count = (int)mycommand.ExecuteScalar();

					//if (count >= 1)
					//{
					//	return "Duplicate Referrence";
					//}

					DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime();
					string sqlquery1 = "INSERT INTO tblPLNumber (PLNum, Voucher, DocNum, PLDate, UserCode, Remarks," +
						" DE, CNCode) Values (@_PLNum, @_Voucher, @_DocNum, @_PLDate, @_UserCode, @_Remarks," +
						" @_DE, @_CNCode)";
					var autonum = await new ClsFrancisAutoNum().GetPLAutoNum(ModeltblPLNumber1.Voucher, ModeltblPLNumber1.CNCode);
					mycommand = new SqlCommand(sqlquery1, myconnection, mytransaction);
					mycommand.Parameters.Add("_PLNum", SqlDbType.VarChar).Value = ModeltblPLNumber1.Voucher + autonum + ModeltblPLNumber1.CNCode;
					mycommand.Parameters.Add("_Voucher", SqlDbType.VarChar).Value = ModeltblPLNumber1.Voucher;
					mycommand.Parameters.Add("_DocNum", SqlDbType.VarChar).Value = autonum;
					mycommand.Parameters.Add("_PLDate", SqlDbType.DateTime).Value = ModeltblPLNumber1.PLDate;
					mycommand.Parameters.Add("_UserCode", SqlDbType.VarChar).Value = ModeltblPLNumber1.UserCode;
					mycommand.Parameters.Add("_Remarks", SqlDbType.VarChar).Value = ModeltblPLNumber1.Remarks;
					mycommand.Parameters.Add("_DE", SqlDbType.DateTime).Value = deDate.ToString("yyyy-MM-dd HH:mm");
					mycommand.Parameters.Add("_CNCode", SqlDbType.VarChar).Value = ModeltblPLNumber1.CNCode;
					await mycommand.ExecuteNonQueryAsync();

					if (ModeltblPLNumber1.ModelPLNum1 != null && ModeltblPLNumber1.ModelPLNum1.Count > 0)
					{
						foreach (var varlist in ModeltblPLNumber1.ModelPLNum1)
						{
							string sqlquery2 = "UPDATE tblMain6 SET PLNum=@_PLNum, Post=@_Post  WHERE IC = '" + varlist.IC + "'";
							mycommand = new SqlCommand(sqlquery2, myconnection, mytransaction);
							mycommand.Parameters.Add("_PLNum", SqlDbType.VarChar).Value = ModeltblPLNumber1.Voucher + autonum + ModeltblPLNumber1.CNCode;
							mycommand.Parameters.Add("_Post", SqlDbType.VarChar).Value = 1;
							await mycommand.ExecuteNonQueryAsync();
						}
					}
					await mytransaction.CommitAsync();
					return "OK";
				}
				catch (SqlException ex)
				{
					mytransaction.Rollback();
					if (ex.Number == 2627)//code primary key
					{
						if (retryCount >= maxRetryCount)
						{
							return $"Duplicate Primary Key value {ex.Message.Split('(')[1].Split(')')[0]}. Please try again!";
						}
						//await Task.Delay(500);
						retryCount++;
						//return "2627";
					}
					else if (ex.Number == 2628)//truncated
					{
						//return ex.Message;
						return $"! Truncated value {ex.Message.Split('\'')[5]}";
					}
					else
					{
						return $"! Contact Your Administrator! {ex.Message}";
					}
				}
				catch (Exception ex)
				{
					mytransaction.Rollback();
					return "! Contact Your Administrator!";
					//return new HttpResponseMessage(HttpStatusCode.OK);
				}
				finally
				{
					await myconnection.CloseAsync();
				}
			}
			return "! Contact Your Administrator!";
		}



		[HttpGet]
		[Route("API/WebAPI/GetPickListSO")]
		//[Authorize]
		public IEnumerable<ModelPickList> GetPickListSO(string strURIPLNum)
		{

			string sqlStatement = "SELECT StockNumber,  StockDesc, IB, Piece, SUM(ConvertedQty) AS ConvertedQty ";
			sqlStatement += "FROM ViewPickListSO WHERE PLNum='" + strURIPLNum + "' GROUP BY StockNumber, StockDesc, IB, Piece ORDER BY StockDesc";

			List<ModelPickList> ModelPickListMSSQL = new List<ModelPickList>();
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(sqlStatement, myconnection);
			myreader = mycommand.ExecuteReader();
			while (myreader.Read())
			{
				int intIB = int.Parse(myreader["IB"].ToString());
				int intPiece = int.Parse(myreader["Piece"].ToString());
				int intConvertedQty = int.Parse(myreader["ConvertedQty"].ToString());
				ClsFrancisVarious ClsFrancisVarious1 = new ClsFrancisVarious();
				ClsFrancisVarious1.ClsGetConvertedPieceBal(intConvertedQty, intIB, intPiece);

				ModelPickList ModelPickList1 = new ModelPickList
				{
					StockNumber = myreader["StockNumber"].ToString(),
					StockDesc = myreader["StockDesc"].ToString(),
					ConvertCSBalance = int.Parse(ClsFrancisVarious1.plvarcsbal),
					ConvertIBBalance = int.Parse(ClsFrancisVarious1.plvaribbal),
					ConvertPCBAlance = int.Parse(ClsFrancisVarious1.plvarpiecebal),
				};
				ModelPickListMSSQL.Add(ModelPickList1);
			}
			myreader.Close();
			myconnection.Close();
			return ModelPickListMSSQL;
		}

		[HttpGet]
		[Route("API/WebAPI/GetSOEditList")]
		//[Authorize]
		public IEnumerable<ModelSOEditList> GetSOEditList(string strURICNCode)
		{

			string sqlStatement = "SELECT IC, DocNum, TDate, CustName, SOAmt ";
			sqlStatement += "FROM ViewSOEditList WHERE CNCode = '" + strURICNCode + "' ORDER BY DocNum";

			List<ModelSOEditList> ModelSOEditListMSSQL = new List<ModelSOEditList>();
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(sqlStatement, myconnection);
			myreader = mycommand.ExecuteReader();
			while (myreader.Read())
			{
				ModelSOEditList ModelSOEditList1 = new ModelSOEditList
				{
					IC = myreader["IC"].ToString(),
					DocNum = myreader["DocNum"].ToString(),
					TDate = DateTime.Parse(myreader["TDate"].ToString()),
					CustName = myreader["CustName"].ToString(),
					SOAmt = double.Parse(myreader["SOAmt"].ToString()),
				};
				ModelSOEditListMSSQL.Add(ModelSOEditList1);
			}
			myreader.Close();
			myconnection.Close();
			return ModelSOEditListMSSQL;
		}


		[HttpGet]
		[Route("API/WebAPI/GetSOData")]
		public ModelGettblMain6 GetSalesOrderData(string strURIIC)
		{
			ModelGettblMain6 Model6 = new ModelGettblMain6();
			string sqlStatement = $"SELECT IC, DocNum, TDate, ControlNo, ASMCode, CustName, Term, WHCode, Remarks, Reference, PONum, SOAmt, SPCode" +
				$" FROM ViewSOEditList WHERE IC = '{strURIIC}'";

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
				Model6.WHCode = myreader["WHCode"].ToString();
				Model6.TDate = myreader["TDate"].ToString();
				Model6.ASMCode = myreader["ASMCode"].ToString();
				Model6.CustName = myreader["CustName"].ToString();
				Model6.ControlNo = myreader["ControlNo"].ToString();
				Model6.Remarks = myreader["Remarks"].ToString();
				Model6.Term = int.Parse(myreader["Term"].ToString());
				Model6.SOAmt = double.Parse(myreader["SOAmt"].ToString());
				Model6.Reference = myreader["Reference"].ToString();
				Model6.PONum = myreader["PONum"].ToString();
				Model6.SPCode = myreader["SPCode"].ToString();
				myreader.Close();
				Model6.ModelSubModelGettblMain7 = new ClsFrancisVarious().GettblMain7(strURIIC, myconnection2);
			}
			myconnection.Close();
			myconnection2.Close();
			return Model6;
		}

        //[HttpGet]
        //[Route("API/WebAPI/GetSODataForCIPosting")]
        //public ModelGettblMain6 GetSalesOrderDataCIPosting(string strURIIC)
        //{
        //	ModelGettblMain6 Model6 = new ModelGettblMain6();
        //	string sqlStatement = $"SELECT IC, DocNum, TDate, ControlNo,CustName, ASMCode,  Term, WHCode, Remarks, Reference, PONum, SOAmt" +
        //		$" FROM ViewSOForCIPosting WHERE IC = '{strURIIC}'";

        //	myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
        //	myconnection.Open();

        //	myconnection2 = new SqlConnection(new ClsGetConnection().PlsConnect());
        //	myconnection2.Open();

        //	mycommand = new SqlCommand(sqlStatement, myconnection);
        //	myreader = mycommand.ExecuteReader();
        //	if (myreader.HasRows)
        //	{
        //		myreader.Read();
        //		Model6.IC = myreader["IC"].ToString();
        //		Model6.DocNum = myreader["DocNum"].ToString();
        //		Model6.WHCode = myreader["WHCode"].ToString();
        //		Model6.TDate = myreader["TDate"].ToString();
        //		Model6.ASMCode = myreader["ASMCode"].ToString();
        //		Model6.ControlNo = myreader["ControlNo"].ToString();
        //		Model6.CustName = myreader["CustName"].ToString();
        //		Model6.Remarks = myreader["Remarks"].ToString();
        //		Model6.Term = int.Parse(myreader["Term"].ToString());
        //		Model6.SOAmt = double.Parse(myreader["SOAmt"].ToString());
        //		Model6.Reference = myreader["Reference"].ToString();
        //		Model6.PONum = myreader["PONum"].ToString();
        //		myreader.Close();
        //		Model6.ModelSubModelGettblMain7 = new ClsFrancisVarious().GettblMain7(strURIIC, myconnection2);
        //	}
        //	myconnection.Close();
        //	myconnection2.Close();
        //	return Model6;
        //}

        [HttpGet]
        [Route("API/WebAPI/GetSODataForCIPosting")]
        public ModelGettblMain6 GetSalesOrderDataCIPosting(string strURIIC)
        {
            var model = new ModelGettblMain6();

            const string sql = @"
        SELECT
            IC,
            DocNum,
            TDate,
            ControlNo,
            CustName,
            ASMCode,
            Term,
            WHCode,
            Remarks,
            Reference,
            PONum,
            SOAmt
        FROM ViewSOForCIPosting
        WHERE IC = @IC";

            string connectionString = new ClsGetConnection().PlsConnect();

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlConnection conn2 = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@IC", strURIIC);

                conn.Open();
                conn2.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        model.IC = reader["IC"]?.ToString();
                        model.DocNum = reader["DocNum"]?.ToString();
                        model.WHCode = reader["WHCode"]?.ToString();
                        model.TDate = reader["TDate"]?.ToString();
                        model.ASMCode = reader["ASMCode"]?.ToString();
                        model.ControlNo = reader["ControlNo"]?.ToString();
                        model.CustName = reader["CustName"]?.ToString();
                        model.Remarks = reader["Remarks"]?.ToString();
                        model.Reference = reader["Reference"]?.ToString();
                        model.PONum = reader["PONum"]?.ToString();

                        model.Term = reader["Term"] != DBNull.Value
                            ? Convert.ToInt32(reader["Term"])
                            : 0;

                        model.SOAmt = reader["SOAmt"] != DBNull.Value
                            ? Convert.ToDouble(reader["SOAmt"])
                            : 0;

                        model.ModelSubModelGettblMain7 =
                            new ClsFrancisVarious().GettblMain7(strURIIC, conn2);
                    }
                }
            }

            return model;
        }




        [HttpDelete("API/DeleteTblMain7")]
		public IActionResult DeleteTblMain7([FromQuery] string strUriIC, [FromQuery] int intUriRowNum)
		{
			try
			{
				using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				{
					connection.Open();
					using (var transaction = connection.BeginTransaction())
					{
						var sqlDelete = "DELETE FROM tblMain7 WHERE IC = @IC AND RowNum = @RowNum";
						var sqlUpdate = "UPDATE tblMain6 SET SOAmt=@SOAmt WHERE IC=@IC";
						var sqlTotal = "SELECT SUM(LineTotal) FROM ViewSOEdittblMain7 WHERE IC = @IC";

						// Delete first
						using (var command = new SqlCommand(sqlDelete, connection, transaction))
						{
							command.Parameters.Add("@IC", SqlDbType.VarChar, 50).Value = strUriIC;
							command.Parameters.Add("@RowNum", SqlDbType.Int).Value = intUriRowNum;

							int rowsAffected = command.ExecuteNonQuery();

							if (rowsAffected > 0)
							{
								// Recalculate total after delete
								decimal decSOAmt = 0;
								using (var commandTotal = new SqlCommand(sqlTotal, connection, transaction))
								{
									commandTotal.Parameters.Add("@IC", SqlDbType.VarChar, 50).Value = strUriIC;
									var result = commandTotal.ExecuteScalar();
									decSOAmt = (result == DBNull.Value) ? 0 : Convert.ToDecimal(result);
								}

								// Update tblMain6
								using (var cmdUpdate = new SqlCommand(sqlUpdate, connection, transaction))
								{
									cmdUpdate.Parameters.Add("@IC", SqlDbType.VarChar, 50).Value = strUriIC;
									cmdUpdate.Parameters.Add("@SOAmt", SqlDbType.Money).Value = decSOAmt;

									cmdUpdate.ExecuteNonQuery();
								}

								transaction.Commit();
								return Ok(new { message = "Row deleted and SOAmt updated", total = decSOAmt });
							}
							else
							{
								transaction.Rollback();
								return NotFound(new { message = "Row not found" });
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				// Log ex here
				return StatusCode(StatusCodes.Status500InternalServerError,
					new { message = "An error occurred while deleting the record.", error = ex.Message });
			}
		}
		//[HttpPut]
		//[Route("API/WEBAPI/UpdateSOAmt")]
		//public async Task<IActionResult> UpdateSOAmt([FromQuery] string strUriIC, [FromQuery] decimal douSOAmt)
		//{
		//	try
		//	{
		//		using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
		//		{
		//			await connection.OpenAsync();

		//			string sqlUpdate = "UPDATE tblMain6 SET SOAmt=@SOAmt WHERE IC=@IC";

		//			using (var cmdUpdate = new SqlCommand(sqlUpdate, connection))
		//			{
		//				cmdUpdate.Parameters.Add("@SOAmt", SqlDbType.Money).Value = douSOAmt;
		//				cmdUpdate.Parameters.Add("@IC", SqlDbType.VarChar, 50).Value = strUriIC;

		//				int rowsAffected = await cmdUpdate.ExecuteNonQueryAsync();

		//				if (rowsAffected > 0)
		//					return Ok("Updated successfully");
		//				else
		//					return NotFound("Record not found");
		//			}
		//		}
		//	}
		//	catch (Exception ex)
		//	{
		//		return StatusCode(StatusCodes.Status500InternalServerError,
		//			new { message = "Transaction failed", error = ex.Message });
		//	}
		//}

		

		[HttpPost]
		[Route("API/WEBAPI/InsertUpdateTbl76")]
		public async Task<IActionResult> InsertNewtotblMain7([FromBody] List<ClsModeltblMain7> models)
		{
			if (models == null || models.Count == 0)
			{
				return BadRequest(new { message = "Invalid payload" });
			}

			try
			{
				using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				{
					await connection.OpenAsync();

					using (var transaction = connection.BeginTransaction())
					{
						try
						{
							int intRowNum = 0;
							foreach (var varLoop in models)
							{
								intRowNum = Convert.ToInt32(new ClsFrancisAutoNum().GettblMain7LastRowNum(varLoop.IC));
							}
							foreach (var model in models)
							{
						
								// Insert into tblMain7
								string sqlInsert = @"INSERT INTO tblMain7 
                            (IC, StockNumber, POut, UP, Cost, VAT, ActDisct, PDisct, UM, RowNum, OrderQty, D1, D2, D3) 
                            VALUES (@IC, @StockNumber, @POut, @UP, @Cost, @VAT, @ActDisct, @PDisct, @UM, @RowNum, @OrderQty, @D1, @D2, @D3)";
								
								using (var cmdInsert = new SqlCommand(sqlInsert, connection, transaction))
								{
									cmdInsert.Parameters.Add("@IC", SqlDbType.VarChar).Value = model.IC;
									cmdInsert.Parameters.Add("@StockNumber", SqlDbType.VarChar).Value = model.StockNumber;
									cmdInsert.Parameters.Add("@POut", SqlDbType.Int).Value = model.POut;
									cmdInsert.Parameters.Add("@UP", SqlDbType.Money).Value = model.UP;
									cmdInsert.Parameters.Add("@Cost", SqlDbType.Money).Value = model.Cost;
									cmdInsert.Parameters.Add("@VAT", SqlDbType.Money).Value = model.VAT;
									cmdInsert.Parameters.Add("@ActDisct", SqlDbType.Money).Value = model.ActDisct;
									cmdInsert.Parameters.Add("@PDisct", SqlDbType.Money).Value = model.PDisct;
									cmdInsert.Parameters.Add("@UM", SqlDbType.VarChar).Value = model.UM;
									cmdInsert.Parameters.Add("@RowNum", SqlDbType.Int).Value = intRowNum++;
									cmdInsert.Parameters.Add("@OrderQty", SqlDbType.Int).Value = model.OrderQty;
									cmdInsert.Parameters.Add("@D1", SqlDbType.Money).Value = model.D1;
									cmdInsert.Parameters.Add("@D2", SqlDbType.Money).Value = model.D2;
									cmdInsert.Parameters.Add("@D3", SqlDbType.Money).Value = model.D3;

									await cmdInsert.ExecuteNonQueryAsync();
								}

								// Update tblMain6 for each IC
								string sqlUpdate = "UPDATE tblMain6 SET SOAmt=@SOAmt WHERE IC=@IC";

								using (var cmdUpdate = new SqlCommand(sqlUpdate, connection, transaction))
								{
									cmdUpdate.Parameters.Add("@SOAmt", SqlDbType.Money).Value = model.SOAmt;
									cmdUpdate.Parameters.Add("@IC", SqlDbType.VarChar).Value = model.IC;

									await cmdUpdate.ExecuteNonQueryAsync();
								}
							}

							// Commit if all succeed
							transaction.Commit();
							return Ok("OK");
						}
						catch (Exception ex)
						{
							// Rollback if any fails
							transaction.Rollback();
							return StatusCode(StatusCodes.Status500InternalServerError,
								new { message = "Transaction failed", error = ex.Message });
						}
					}
				}
			}
			catch (Exception ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError,
					new { message = "Unexpected error", error = ex.Message });
			}
		}


		[HttpGet]
		[Route("API/WebAPI/GetSOCIPostingList")]
		//[Authorize]
		public async Task<IEnumerable<ModelSOEditList>> GetSOCIPostingList(string strURICNCode)
		{
			var results = new List<ModelSOEditList>();

			const string sql = @"
        SELECT IC, DocNum, TDate, CustName, SOAmt
        FROM ViewSOForCIPosting
        WHERE CNCode = @CNCode
        ORDER BY DocNum";

			await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			await using var command = new SqlCommand(sql, connection);

			// Explicit type declaration — no AddWithValue
			command.Parameters.Add("@CNCode", SqlDbType.VarChar, 50).Value = strURICNCode;

			await connection.OpenAsync();
			await using var reader = await command.ExecuteReaderAsync();

			while (await reader.ReadAsync())
			{
				var item = new ModelSOEditList
				{
					IC = reader["IC"].ToString(),
					DocNum = reader["DocNum"].ToString(),
					TDate = Convert.ToDateTime(reader["TDate"].ToString()),
					CustName = reader["CustName"].ToString(),
					SOAmt = Convert.ToDouble(reader["SOAmt"].ToString())
				};
				results.Add(item);
			}
			return results;
		}

		/// Voiding of  SO////
		[HttpPut]
        [Route("API/WebAPI/VoidtblMain6")]
        public HttpResponseMessage VoidtblMain6(VoidTblMain6 VoidTblMain1)
        {
            string SqlStatement = "UPDATE tblMain6 SET Void=@_Void WHERE IC='" + VoidTblMain1.IC + "'";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_Void", SqlDbType.Bit).Value = 1;
            mycommand.ExecuteNonQuery();
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }

        /// Serving SO///
        [HttpPut]
        [Route("API/WebAPI/MGTC/ServetblMain6")]
        public HttpResponseMessage ServetblMain6(ServeTblMain6 ServeTblMain6)
        {
            string SqlStatement = "UPDATE tblMain6 SET Serve=@_Serve WHERE IC='" + ServeTblMain6.IC + "'";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_Serve ", SqlDbType.Bit).Value = 1;
            mycommand.ExecuteNonQuery();
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }

		[HttpGet]
		[Route("API/WebAPI/GetSuspenseActList")]
		//[Authorize]
		public IEnumerable<ModelSOEditList> GetSuspenseActList(string strURICNCode)
		{
			var sqlStatement = @"
        SELECT IC, DocNum, TDate, CustName, Term, SOAmt
        FROM ViewSOSuspenseAccount
        WHERE CNCode = @CNCode
        ORDER BY DocNum";

			var resultList = new List<ModelSOEditList>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sqlStatement, connection))
			{
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 20) { Value = strURICNCode ?? string.Empty });

				connection.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						resultList.Add(new ModelSOEditList
						{
							IC = reader["IC"].ToString(),
							DocNum = reader["DocNum"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"].ToString()),
							CustName = reader["CustName"].ToString(),
							Term = Convert.ToInt32(reader["Term"].ToString()),
							SOAmt = Convert.ToDouble(reader["SOAmt"].ToString())
						});
					}
				}
			}

			return resultList;
		}

		//[HttpGet]
		//[Route("API/WebAPI/GetSuspenseActList")]
		////[Authorize]
		//public IEnumerable<ModelSOEditList> GetSuspenseActList(string strURICNCode)
		//{
		//	string sqlStatement = "SELECT IC, DocNum, TDate, CustName, Term, SOAmt ";
		//	sqlStatement += "FROM ViewSOSuspenseAccount WHERE CNCode = '" + strURICNCode + "' ORDER BY DocNum";

		//	List<ModelSOEditList> ModelSOEditListMSSQL = new List<ModelSOEditList>();
		//	myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//	myconnection.Open();
		//	mycommand = new SqlCommand(sqlStatement, myconnection);
		//	myreader = mycommand.ExecuteReader();
		//	while (myreader.Read())
		//	{
		//		ModelSOEditList ModelSOEditList1 = new ModelSOEditList
		//		{
		//			IC = myreader["IC"].ToString(),
		//			DocNum = myreader["DocNum"].ToString(),
		//			TDate = DateTime.Parse(myreader["TDate"].ToString()),
		//			CustName = myreader["CustName"].ToString(),
		//			Term = int.Parse(myreader["Term"].ToString()),
		//			SOAmt = double.Parse(myreader["SOAmt"].ToString()),
		//		};
		//		ModelSOEditListMSSQL.Add(ModelSOEditList1);
		//	}
		//	myreader.Close();
		//	myconnection.Close();
		//	return ModelSOEditListMSSQL;
		//}

        [HttpPut]
        [Route("API/WebAPI/UpdateMain6Status")]
        public HttpResponseMessage UpdateMain6Status([FromBody] UpdateMain6Stat UpdateMain6Stat1)
        {
            if (UpdateMain6Stat1 == null || string.IsNullOrEmpty(UpdateMain6Stat1.IC))
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }

            try
            {
                using (SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    myconnection.Open();
                    string SqlStatement = "UPDATE tblMain6 SET Status = @_Status WHERE IC = @_IC";

                    using (SqlCommand mycommand = new SqlCommand(SqlStatement, myconnection))
                    {
                        mycommand.Parameters.Add("@_Status", SqlDbType.VarChar).Value = "A";
                        mycommand.Parameters.Add("@_IC", SqlDbType.VarChar).Value = UpdateMain6Stat1.IC;

                        int rowsAffected = mycommand.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            return new HttpResponseMessage(HttpStatusCode.OK);
                        }
                        else
                        {
                            return new HttpResponseMessage(HttpStatusCode.NotFound); // No rows updated
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return new HttpResponseMessage(HttpStatusCode.InternalServerError)
                {
                    Content = new StringContent("Error: " + ex.Message)
                };
            }
        }

		[HttpGet("API/GetCreditStatus")]
		public async Task<IActionResult> GetCreditStatus(
	[FromQuery] string controlNo,
	[FromQuery] string cnCode,
	[FromQuery] DateTime tDate,
	[FromQuery] decimal soAmt)
		{
			string strStatus = "A"; // default

			try
			{
				var transactionService = new ClsGetSOTransaction();

				// Receivable balances
				double dblRecievableActual = Convert.ToDouble(
					await transactionService.ClsGetReceiveBalAsync(controlNo, cnCode, tDate));

				double dblRecievableSO = Convert.ToDouble(
					await transactionService.ClsGetReceiveSOAsync(controlNo, cnCode));

				double pridouReceiveBal = dblRecievableActual + dblRecievableSO;

				// Credit limit
				double douvarCreditLimit = Convert.ToDouble(
					await transactionService.ClsGetCreditLimitAsync(controlNo));

				if (douvarCreditLimit < (pridouReceiveBal + (double)soAmt))
				{
					strStatus = "S";
				}

				// Overdue check
				int intCreditStatus = await transactionService.ClsGetOverdueAsync(controlNo, tDate, cnCode);
				if (intCreditStatus != 0)
				{
					strStatus = "S";
				}

				return Ok(new { ControlNo = controlNo, Status = strStatus });
			}
			catch (Exception ex)
			{
				// Log ex here
				return StatusCode(StatusCodes.Status500InternalServerError,
					new { message = "Error calculating credit status", error = ex.Message });
			}
		}
	}
}
	
