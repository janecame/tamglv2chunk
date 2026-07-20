using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Net;

namespace TAMGLWebAPI.Controllers
{
	[ApiController]
	public class COAController : ControllerBase
	{
		

		[HttpGet]
		[Route("API/WEBAPI/GetModeltblFSFirstCaption")]
		public async Task<IEnumerable<ModeltblFSFirstCaption>> GetModeltblFSFirstCaption()
		{
			const string sqlStatement = @"
        SELECT FCCode, FCDesc, FCSort 
        FROM tblFSFirstCaption 
        ORDER BY FCSort";

			var result = new List<ModeltblFSFirstCaption>();

			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			using var command = new SqlCommand(sqlStatement, connection);

			await connection.OpenAsync();
			using var reader = await command.ExecuteReaderAsync();

			while (await reader.ReadAsync())
			{
				result.Add(new ModeltblFSFirstCaption
				{
					FCCode = reader["FCCode"]?.ToString(),
					FCDesc = reader["FCDesc"]?.ToString(),
					FCSort = reader["FCSort"]?.ToString()
				});
			}

			return result;
		}

		
		[HttpGet]
		[Route("API/WEBAPI/GetModeltblFSSecondCaption")]
		public async Task<IEnumerable<ModeltblFSSecondCaption>> GetModeltblFSSecondCaption()
		{
			const string sqlStatement = @"
        SELECT SCCode, Description, Number 
        FROM tblFSSecondCaption 
        ORDER BY Number";

			var result = new List<ModeltblFSSecondCaption>();

			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			using var command = new SqlCommand(sqlStatement, connection);

			await connection.OpenAsync();
			using var reader = await command.ExecuteReaderAsync();

			while (await reader.ReadAsync())
			{
				result.Add(new ModeltblFSSecondCaption
				{
					SCCode = reader["SCCode"]?.ToString(),
					Description = reader["Description"]?.ToString(),
					Number = reader["Number"]?.ToString()
				});
			}

			return result;
		}

		
		[HttpGet]
		[Route("API/WEBAPI/GetModeltblClassificationUsage")]
		public async Task<IEnumerable<ModeltblClassificationUsage>> GetModeltblClassificationUsage()
		{
			const string sqlStatement = @"
        SELECT UsageCode, UsageDesc 
        FROM tblClassificationUsage 
        ORDER BY UsageCode";

			var result = new List<ModeltblClassificationUsage>();

			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			using var command = new SqlCommand(sqlStatement, connection);

			await connection.OpenAsync();
			using var reader = await command.ExecuteReaderAsync();

			while (await reader.ReadAsync())
			{
				result.Add(new ModeltblClassificationUsage
				{
					UsageCode = reader["UsageCode"]?.ToString(),
					UsageDesc = reader["UsageDesc"]?.ToString()
				});
			}

			return result;
		}

		[HttpGet]
		[Route("API/WEBAPI/GetModeltblTitleAcct")]
		//[Authorize]
		public async Task<IEnumerable<ModeltblTitleAcct>> GetModeltblTitleAcct()
		{
			List<ModeltblTitleAcct> Mdl1 = [];
			string sqlStatement = $"SELECT tblTitleAcct.*, tblFSFirstCaption.FCDesc, tblFSSecondCaption.Description, tblClassificationUsage.UsageDesc FROM tblTitleAcct INNER JOIN tblFSFirstCaption ON tblTitleAcct.FCCode=tblFSFirstCaption.FCCode INNER JOIN tblFSSecondCaption ON tblTitleAcct.SCCode = tblFSSecondCaption.SCCode INNER JOIN tblClassificationUsage ON tblTitleAcct.UsageCode = tblClassificationUsage.UsageCode ORDER By tblTitleAcct.TitleAcct";
			using (SqlConnection myconnection = new(new ClsGetConnection().PlsConnect()))
			{
				await myconnection.OpenAsync();
				using (SqlCommand mycommand = new(sqlStatement, myconnection))
				{
					using (SqlDataReader dr = await mycommand.ExecuteReaderAsync())
					{
						while (await dr.ReadAsync())
						{
							var varlist = new ModeltblTitleAcct
							{
								AcctNo = dr["AcctNo"].ToString(),
								TitleAcct = dr["TitleAcct"].ToString(),
								FSClass = dr["FSClass"].ToString(),
								FCCode = dr["FCCode"].ToString(),
								SCCode = dr["SCCode"].ToString(),
								NormalBal = dr["NormalBal"].ToString(),
								UsageCode = dr["UsageCode"].ToString(),
								FCDesc = dr["FCDesc"].ToString(),
								Description = dr["Description"].ToString(),
								UsageDesc = dr["UsageDesc"].ToString(),
							};
							Mdl1.Add(varlist);
						}
					}
				}
			}
			return Mdl1;
		}

		[HttpGet]
		[Route("API/WEBAPI/GetModeltblDept1")]
		//[Authorize]
		public async Task<IEnumerable<ModeltblDept1>> GetModeltblDept1()
		{
			List<ModeltblDept1> Mdl1 = [];
			string sqlStatement = $"SELECT * FROM tblDept1 ORDER By D1Code";
			using (SqlConnection myconnection = new(new ClsGetConnection().PlsConnect()))
			{
				await myconnection.OpenAsync();
				using (SqlCommand mycommand = new(sqlStatement, myconnection))
				{
					using (SqlDataReader dr = await mycommand.ExecuteReaderAsync())
					{
						while (await dr.ReadAsync())
						{
							var varlist = new ModeltblDept1
							{
								D1Code = dr["D1Code"].ToString(),
								D1Desc = dr["D1Desc"].ToString(),
							};
							Mdl1.Add(varlist);
						}
					}
				}
			}
			return Mdl1;
		}

		[HttpGet]
		[Route("API/WEBAPI/GetModeltblDept2")]
		//[Authorize]
		public async Task<IEnumerable<ModeltblDept2>> GetModeltblDept2()
		{
			List<ModeltblDept2> Mdl1 = [];
			string sqlStatement = $"SELECT * FROM tblDept2 ORDER By D2Code";
			using (SqlConnection myconnection = new(new ClsGetConnection().PlsConnect()))
			{
				await myconnection.OpenAsync();
				using (SqlCommand mycommand = new(sqlStatement, myconnection))
				{
					using (SqlDataReader dr = await mycommand.ExecuteReaderAsync())
					{
						while (await dr.ReadAsync())
						{
							var varlist = new ModeltblDept2
							{
								D2Code = dr["D2Code"].ToString(),
								D2Desc = dr["D2Desc"].ToString(),
							};
							Mdl1.Add(varlist);
						}
					}
				}
			}
			return Mdl1;
		}

		[HttpGet]
		[Route("API/WEBAPI/GetModeltblPA")]
		//[Authorize]
		public async Task<IEnumerable<ModeltblPA>> GetModeltblPA()
		{
			List<ModeltblPA> Mdl1 = [];
			string	sqlStatement = $"SELECT tblPA.*, tblTitleAcct.TitleAcct, tblDept1.D1Desc, tblDept2.D2Desc FROM tblPA INNER JOIN tblTitleAcct ON tblPA.AcctNo = tblTitleAcct.AcctNo INNER JOIN tblDept1 ON tblPA.D1Code = tblDept1.D1Code INNER JOIN tblDept2 ON tblPA.D2Code = tblDept2.D2Code ORDER By tblTitleAcct.TitleAcct";

			using (SqlConnection myconnection = new(new ClsGetConnection().PlsConnect()))
			{
				await myconnection.OpenAsync();
				using (SqlCommand mycommand = new(sqlStatement, myconnection))
				{
					using (SqlDataReader dr = await mycommand.ExecuteReaderAsync())
					{
						while (await dr.ReadAsync())
						{
							string strAT = $"{dr["TitleAcct"].ToString()} - {dr["D1Desc"].ToString()} - {dr["D2Desc"].ToString()}";
							var varlist = new ModeltblPA
							{
								PA = dr["PA"].ToString(),
								AcctNo = dr["AcctNo"].ToString(),
								D1Code = dr["D1Code"].ToString(),
								D2Code = dr["D2Code"].ToString(),
								D2Desc = dr["D2Desc"].ToString(),
								D1Desc = dr["D1Desc"].ToString(),
								TitleAcct = dr["TitleAcct"].ToString(),
								AT = strAT
							};
							Mdl1.Add(varlist);
						}
					}
				}
			}
			return Mdl1;
		}

		[HttpGet]
		[Route("API/WEBAPI/GetPostingAccountIncome")]
		//[Authorize]
		public async Task<IEnumerable<ModelPostingAccountSubsidiary>> GetPostingAcctIncome()
		{
			List<ModelPostingAccountSubsidiary> Mdl1 = [];
			string sqlStatement = $"SELECT PA, AT FROM ViewPA WHERE FCCode='R' AND NormalBal='C' ORDER BY AT";
			using (SqlConnection myconnection = new(new ClsGetConnection().PlsConnect()))
			{
				await myconnection.OpenAsync();
				using (SqlCommand mycommand = new(sqlStatement, myconnection))
				{
					using (SqlDataReader dr = await mycommand.ExecuteReaderAsync())
					{
						while (await dr.ReadAsync())
						{
							var varlist = new ModelPostingAccountSubsidiary
							{
								PA = dr["PA"].ToString(),
								AT = dr["AT"].ToString(),
							};
							Mdl1.Add(varlist);
						}
					}
				}
			}
			return Mdl1;
		}

		[HttpGet]
		[Route("API/WEBAPI/GetPostingAccount")]
		//[Authorize]
		public async Task<IEnumerable<ModelMainAccount>> GetPostingAcct()
		{
			List<ModelMainAccount> Mdl1 = [];
			string sqlStatement = $"SELECT PA, AT FROM ViewPA ORDER BY AT";
			using (SqlConnection myconnection = new(new ClsGetConnection().PlsConnect()))
			{
				await myconnection.OpenAsync();
				using (SqlCommand mycommand = new(sqlStatement, myconnection))
				{
					using (SqlDataReader dr = await mycommand.ExecuteReaderAsync())
					{
						while (await dr.ReadAsync())
						{
							var varlist = new ModelMainAccount
							{
								AcctNo = dr["PA"].ToString(),
								TitleAcct = dr["AT"].ToString(),
							};
							Mdl1.Add(varlist);
						}
					}
				}
			}
			return Mdl1;
		}

		[HttpGet]
		[Route("API/WEBAPI/GetMainAccount")]
		//[Authorize]
		public async Task<IEnumerable<ModelMainAccount>> GetMainAcct()
		{
			List<ModelMainAccount> Mdl1 = [];
			string sqlStatement = $"SELECT AcctNo, TitleAcct FROM tblTitleAcct ORDER BY TitleAcct";
			using (SqlConnection myconnection = new(new ClsGetConnection().PlsConnect()))
			{
				await myconnection.OpenAsync();
				using (SqlCommand mycommand = new(sqlStatement, myconnection))
				{
					using (SqlDataReader dr = await mycommand.ExecuteReaderAsync())
					{
						while (await dr.ReadAsync())
						{
							var varlist = new ModelMainAccount
							{
								AcctNo = dr["AcctNo"].ToString(),
								TitleAcct = dr["TitleAcct"].ToString(),
							};
							Mdl1.Add(varlist);
						}
					}
				}
			}
			return Mdl1;
		}


		[HttpPut]
		[Route("API/WEBAPI/Entries/UpdateModeltblTitleAcct")]
		public async Task<IActionResult> UpdateModeltblTitleAcct([FromBody] ModeltblTitleAcct mdl)
		{
			if (mdl == null || string.IsNullOrWhiteSpace(mdl.AcctNo))
				return BadRequest("Invalid account data.");

			const string sql = @"
        UPDATE tblTitleAcct
        SET TitleAcct = @TitleAcct,
            FSClass = @FSClass,
            FCCode = @FCCode,
            SCCode = @SCCode,
            NormalBal = @NormalBal,
            UsageCode = @UsageCode
        WHERE AcctNo = @AcctNo";

			try
			{
				using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				using (var command = new SqlCommand(sql, connection))
				{
					command.Parameters.Add("@AcctNo", SqlDbType.VarChar, 50).Value = mdl.AcctNo;
					command.Parameters.Add("@TitleAcct", SqlDbType.VarChar, 100).Value = mdl.TitleAcct;
					command.Parameters.Add("@FSClass", SqlDbType.VarChar, 50).Value = mdl.FSClass;
					command.Parameters.Add("@FCCode", SqlDbType.VarChar, 50).Value = mdl.FCCode;
					command.Parameters.Add("@SCCode", SqlDbType.VarChar, 50).Value = mdl.SCCode;
					command.Parameters.Add("@NormalBal", SqlDbType.VarChar, 10).Value = mdl.NormalBal;
					command.Parameters.Add("@UsageCode", SqlDbType.VarChar, 50).Value = mdl.UsageCode;

					await connection.OpenAsync();
					int rowsAffected = await command.ExecuteNonQueryAsync();

					if (rowsAffected == 0)
						return NotFound("No matching account found to update.");

					return Ok(new { success = true, updated = rowsAffected });
				}
			}
			catch (Exception ex)
			{
				// Optional: log ex.Message or ex.StackTrace
				return StatusCode(500, "An error occurred while updating the account.");
			}
		}

		
		[HttpPut]
		[Route("API/WEBAPI/Entries/UpdateModeltblDept1")]
		public async Task<IActionResult> UpdateModeltblDept1([FromBody] ModeltblDept1 mdl)
		{
			if (mdl == null || string.IsNullOrWhiteSpace(mdl.D1Code) || string.IsNullOrWhiteSpace(mdl.D1Desc))
				return BadRequest("Invalid department data.");

			const string sql = @"
        UPDATE tblDept1
        SET D1Desc = @D1Desc
        WHERE D1Code = @D1Code";

			try
			{
				using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				using (var command = new SqlCommand(sql, connection))
				{
					command.Parameters.Add("@D1Code", SqlDbType.VarChar, 50).Value = mdl.D1Code;
					command.Parameters.Add("@D1Desc", SqlDbType.VarChar, 100).Value = mdl.D1Desc;

					await connection.OpenAsync();
					int rowsAffected = await command.ExecuteNonQueryAsync();

					if (rowsAffected == 0)
						return NotFound("No matching department found to update.");

					return Ok(new { success = true, updated = rowsAffected });
				}
			}
			catch (Exception ex)
			{
				// Optional: log ex.Message or ex.StackTrace
				return StatusCode(500, "An error occurred while updating the department.");
			}
		}
		
		
		[HttpPut]
		[Route("API/WEBAPI/Entries/UpdateModeltblDept2")]
		public async Task<IActionResult> UpdateModeltblDept2([FromBody] ModeltblDept2 mdl)
		{
			if (mdl == null || string.IsNullOrWhiteSpace(mdl.D2Code) || string.IsNullOrWhiteSpace(mdl.D2Desc))
				return BadRequest("Invalid department data.");

			const string sql = @"
        UPDATE tblDept2
        SET D2Desc = @D2Desc
        WHERE D2Code = @D2Code";

			try
			{
				using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				using (var command = new SqlCommand(sql, connection))
				{
					command.Parameters.Add("@D2Code", SqlDbType.VarChar, 50).Value = mdl.D2Code;
					command.Parameters.Add("@D2Desc", SqlDbType.VarChar, 100).Value = mdl.D2Desc;

					await connection.OpenAsync();
					int rowsAffected = await command.ExecuteNonQueryAsync();

					if (rowsAffected == 0)
						return NotFound("No matching department found to update.");

					return Ok(new { success = true, updated = rowsAffected });
				}
			}
			catch (Exception ex)
			{
				// Optional: log ex.Message or ex.StackTrace
				return StatusCode(500, "An error occurred while updating the department.");
			}
		}

		
		[HttpPut]
		[Route("API/WEBAPI/COA/UpdateModeltblPA")]
		public async Task<IActionResult> UpdateModeltblPA([FromBody] ModeltblPA mdl)
		{
			if (mdl == null || string.IsNullOrWhiteSpace(mdl.PA) ||
				string.IsNullOrWhiteSpace(mdl.AcctNo) ||
				string.IsNullOrWhiteSpace(mdl.D1Code) ||
				string.IsNullOrWhiteSpace(mdl.D2Code))
			{
				return BadRequest("Invalid PA data.");
			}

			string newPA = mdl.AcctNo + mdl.D1Code + mdl.D2Code;

			const string sql = @"
        UPDATE tblPA
        SET PA = @NewPA,
            AcctNo = @AcctNo,
            D1Code = @D1Code,
            D2Code = @D2Code
        WHERE PA = @PARef";

			try
			{
				using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				using (var command = new SqlCommand(sql, connection))
				{
					command.Parameters.Add("@PARef", SqlDbType.VarChar, 50).Value = mdl.PA;
					command.Parameters.Add("@NewPA", SqlDbType.VarChar, 50).Value = newPA;
					command.Parameters.Add("@AcctNo", SqlDbType.VarChar, 50).Value = mdl.AcctNo;
					command.Parameters.Add("@D1Code", SqlDbType.VarChar, 50).Value = mdl.D1Code;
					command.Parameters.Add("@D2Code", SqlDbType.VarChar, 50).Value = mdl.D2Code;

					await connection.OpenAsync();
					int rowsAffected = await command.ExecuteNonQueryAsync();

					if (rowsAffected == 0)
						return NotFound("No matching PA record found to update.");

					return Ok(new { success = true, updated = rowsAffected, newPA });
				}
			}
			catch (Exception ex)
			{
				// Optional: log ex.Message or ex.StackTrace
				return StatusCode(500, "An error occurred while updating the PA record.");
			}
		}

		
		[HttpPost]
		[Route("API/WEBAPI/Entries/PostModeltblDept1")]
		public async Task<IActionResult> PostModeltblDept1([FromBody] ModeltblDept1 mdl)
		{
			const int MaxRetryCount = 5;
			int retryCount = 0;

			while (retryCount <= MaxRetryCount)
			{
				await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				await connection.OpenAsync();
				await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.Serializable);

				try
				{
					string autoNum = await new ClsAutoNum().AutoNumber("tblDept1", "D1Code", 4);
					const string sql = "INSERT INTO tblDept1 (D1Code, D1Desc) VALUES (@D1Code, @D1Desc)";

					using var command = new SqlCommand(sql, connection, (SqlTransaction)transaction);
					command.Parameters.Add("@D1Code", SqlDbType.VarChar, 10).Value = autoNum;
					command.Parameters.Add("@D1Desc", SqlDbType.VarChar, 100).Value = mdl.D1Desc;

					await command.ExecuteNonQueryAsync();
					await transaction.CommitAsync();

					return Ok(new SaveResponse
					{
						Response = "Ok",
						DocNum = autoNum
					});
				}
				catch (SqlException ex) when (ex.Number == 2627) // Duplicate key
				{
					await transaction.RollbackAsync();

					if (++retryCount > MaxRetryCount)
					{
						string duplicateKey = ex.Message.Contains("(") ? ex.Message.Split('(')[1].Split(')')[0] : "unknown";
						return Ok(new SaveResponse
						{
							Response = $"! Duplicate Primary Key value {duplicateKey}. Please try again!",
							DocNum = "NA"
						});
					}
				}
				catch (SqlException ex) when (ex.Number == 2628) // Truncated value
				{
					await transaction.RollbackAsync();
					string truncatedValue = ex.Message.Contains("'") ? ex.Message.Split('\'')[5] : "unknown";

					return Ok(new SaveResponse
					{
						Response = $"! Truncated value {truncatedValue}",
						DocNum = "NA"
					});
				}
				catch (Exception ex)
				{
					await transaction.RollbackAsync();
					return Ok(new SaveResponse
					{
						Response = $"error {ex.Message}",
						DocNum = "NA"
					});
				}
			}

			return Ok(new SaveResponse
			{
				Response = "! Contact Your Administrator!",
				DocNum = "NA"
			});
		}

		
		[HttpPost]
		[Route("API/WEBAPI/Entries/PostModeltblDept2")]
		public async Task<IActionResult> PostModeltblDept2([FromBody] ModeltblDept2 mdl)
		{
			const int MaxRetryCount = 5;
			int retryCount = 0;

			while (retryCount <= MaxRetryCount)
			{
				await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				await connection.OpenAsync();
				await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.Serializable);

				try
				{
					string autoNum = await new ClsAutoNum().AutoNumber("tblDept2", "D2Code", 4);
					const string sql = "INSERT INTO tblDept2 (D2Code, D2Desc) VALUES (@D2Code, @D2Desc)";

					using var command = new SqlCommand(sql, connection, (SqlTransaction)transaction);
					command.Parameters.Add("@D2Code", SqlDbType.VarChar, 10).Value = autoNum;
					command.Parameters.Add("@D2Desc", SqlDbType.VarChar, 100).Value = mdl.D2Desc;

					await command.ExecuteNonQueryAsync();
					await transaction.CommitAsync();

					return Ok(new SaveResponse
					{
						Response = "Ok",
						DocNum = autoNum
					});
				}
				catch (SqlException ex) when (ex.Number == 2627) // Duplicate key
				{
					await transaction.RollbackAsync();

					if (++retryCount > MaxRetryCount)
					{
						string duplicateKey = ex.Message.Contains("(") ? ex.Message.Split('(')[1].Split(')')[0] : "unknown";
						return Ok(new SaveResponse
						{
							Response = $"! Duplicate Primary Key value {duplicateKey}. Please try again!",
							DocNum = "NA"
						});
					}
				}
				catch (SqlException ex) when (ex.Number == 2628) // Truncated value
				{
					await transaction.RollbackAsync();
					string truncatedValue = ex.Message.Contains("'") ? ex.Message.Split('\'')[5] : "unknown";

					return Ok(new SaveResponse
					{
						Response = $"! Truncated value {truncatedValue}",
						DocNum = "NA"
					});
				}
				catch (Exception ex)
				{
					await transaction.RollbackAsync();
					return Ok(new SaveResponse
					{
						Response = $"error {ex.Message}",
						DocNum = "NA"
					});
				}
			}

			return Ok(new SaveResponse
			{
				Response = "! Contact Your Administrator!",
				DocNum = "NA"
			});
		}

		

		[HttpPost]
		[Route("API/WEBAPI/Entries/PostModeltblPA")]
		public async Task<IActionResult> PostModeltblPA([FromBody] ModeltblPA mdl)
		{
			const int MaxRetryCount = 5;
			int retryCount = 0;

			while (retryCount <= MaxRetryCount)
			{
				await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				await connection.OpenAsync();
				await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.Serializable);

				try
				{
					string compositePA = mdl.AcctNo + mdl.D1Code + mdl.D2Code;
					const string sql = @"
                INSERT INTO tblPA (PA, AcctNo, D1Code, D2Code)
                VALUES (@PA, @AcctNo, @D1Code, @D2Code)";

					using var command = new SqlCommand(sql, connection, (SqlTransaction)transaction);
					command.Parameters.Add("@PA", SqlDbType.VarChar, 50).Value = compositePA;
					command.Parameters.Add("@AcctNo", SqlDbType.VarChar, 50).Value = mdl.AcctNo;
					command.Parameters.Add("@D1Code", SqlDbType.VarChar, 50).Value = mdl.D1Code;
					command.Parameters.Add("@D2Code", SqlDbType.VarChar, 50).Value = mdl.D2Code;

					await command.ExecuteNonQueryAsync();
					await transaction.CommitAsync();

					return Ok(new SaveResponse
					{
						Response = "Ok",
						DocNum = compositePA
					});
				}
				catch (SqlException ex) when (ex.Number == 2627) // Duplicate key
				{
					await transaction.RollbackAsync();

					if (++retryCount > MaxRetryCount)
					{
						string duplicateKey = ex.Message.Contains("(") ? ex.Message.Split('(')[1].Split(')')[0] : "unknown";
						return Ok(new SaveResponse
						{
							Response = $"! Duplicate Primary Key value {duplicateKey}. Please try again!",
							DocNum = "NA"
						});
					}
				}
				catch (SqlException ex) when (ex.Number == 2628) // Truncated value
				{
					await transaction.RollbackAsync();
					string truncatedValue = ex.Message.Contains("'") ? ex.Message.Split('\'')[5] : "unknown";

					return Ok(new SaveResponse
					{
						Response = $"! Truncated value {truncatedValue}",
						DocNum = "NA"
					});
				}
				catch (Exception ex)
				{
					await transaction.RollbackAsync();
					return Ok(new SaveResponse
					{
						Response = $"error {ex.Message}",
						DocNum = "NA"
					});
				}
			}

			return Ok(new SaveResponse
			{
				Response = "! Contact Your Administrator!",
				DocNum = "NA"
			});
		}

		
		[HttpPost]
		[Route("API/WEBAPI/Entries/PostModeltblTitleAcct")]
		public async Task<IActionResult> PostModeltblTitleAcct([FromBody] ModeltblTitleAcct mdl)
		{
			const int MaxRetryCount = 5;
			int retryCount = 0;

			while (retryCount <= MaxRetryCount)
			{
				await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				await connection.OpenAsync();
				await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.Serializable);

				try
				{
					const string sql = @"
                INSERT INTO tblTitleAcct (
                    AcctNo, TitleAcct, FSClass, FCCode, SCCode, NormalBal, UsageCode
                ) VALUES (
                    @AcctNo, @TitleAcct, @FSClass, @FCCode, @SCCode, @NormalBal, @UsageCode
                )";

					using var command = new SqlCommand(sql, connection, (SqlTransaction)transaction);
					command.Parameters.Add("@AcctNo", SqlDbType.VarChar, 50).Value = mdl.AcctNo;
					command.Parameters.Add("@TitleAcct", SqlDbType.VarChar, 100).Value = mdl.TitleAcct;
					command.Parameters.Add("@FSClass", SqlDbType.VarChar, 50).Value = mdl.FSClass;
					command.Parameters.Add("@FCCode", SqlDbType.VarChar, 50).Value = mdl.FCCode;
					command.Parameters.Add("@SCCode", SqlDbType.VarChar, 50).Value = mdl.SCCode;
					command.Parameters.Add("@NormalBal", SqlDbType.VarChar, 10).Value = mdl.NormalBal;
					command.Parameters.Add("@UsageCode", SqlDbType.VarChar, 50).Value = mdl.UsageCode;

					await command.ExecuteNonQueryAsync();
					await transaction.CommitAsync();

					return Ok(new SaveResponse
					{
						Response = "Ok",
						DocNum = mdl.AcctNo
					});
				}
				catch (SqlException ex) when (ex.Number == 2627) // Duplicate key
				{
					await transaction.RollbackAsync();

					if (++retryCount > MaxRetryCount)
					{
						string duplicateKey = ex.Message.Contains("(")
							? ex.Message.Split('(')[1].Split(')')[0]
							: "unknown";

						return Ok(new SaveResponse
						{
							Response = $"! Duplicate Primary Key value {duplicateKey}. Please try again!",
							DocNum = "NA"
						});
					}
				}
				catch (SqlException ex) when (ex.Number == 2628) // Truncated value
				{
					await transaction.RollbackAsync();

					string truncatedValue = ex.Message.Contains("'")
						? ex.Message.Split('\'')[5]
						: "unknown";

					return Ok(new SaveResponse
					{
						Response = $"! Truncated value {truncatedValue}",
						DocNum = "NA"
					});
				}
				catch (Exception ex)
				{
					await transaction.RollbackAsync();

					return Ok(new SaveResponse
					{
						Response = $"error {ex.Message}",
						DocNum = "NA"
					});
				}
			}

			return Ok(new SaveResponse
			{
				Response = "! Contact Your Administrator!",
				DocNum = "NA"
			});
		}


		
	}
}
