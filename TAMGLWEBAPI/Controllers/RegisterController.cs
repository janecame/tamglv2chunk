using HUDGLWebAPI.FldrClass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Net;
using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;

namespace TAMGLWebAPI.Controllers
{
	//[Route("api/[controller]")]
	[ApiController]
	public class RegisterController : ControllerBase
	{
		
		[HttpPost]
		[Route("API/WEBAPI/RegisterAppkey")]
		public async Task<IActionResult> Register(ModeltblFieldNo modelappkey)
		{
			try
			{
				DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime();
				string hashedAppKey = BCrypt.Net.BCrypt.HashPassword(modelappkey.AppKey);

				const string SqltblFieldNo = @"
        INSERT INTO tblFieldNo (Field1, AppKey, ActivityDate, Approve, Remarks)
        VALUES (@Field1, @AppKey, @ActivityDate, @Approve, @Remarks)";

				await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				await connection.OpenAsync();

				await using var command = new SqlCommand(SqltblFieldNo, connection);
				command.Parameters.Add(new SqlParameter("@Field1", SqlDbType.VarChar, 100) { Value = hashedAppKey });
				command.Parameters.Add(new SqlParameter("@AppKey", SqlDbType.VarChar, 10) { Value = modelappkey.AppKey });
				//command.Parameters.Add(new SqlParameter("@ActivityDate", SqlDbType.DateTime) { Value = deDate.ToString("yyyy-MM-dd HH:mm") });
				command.Parameters.Add(new SqlParameter("@ActivityDate", SqlDbType.DateTime) { Value = deDate });
				command.Parameters.Add(new SqlParameter("@Approve", SqlDbType.Bit) { Value = false });
				command.Parameters.Add(new SqlParameter("@Remarks", SqlDbType.VarChar, 255) { Value = modelappkey.Remarks ?? string.Empty });
				await command.ExecuteNonQueryAsync();

				return Ok(new { response = "Ok", message = "successful" });
			}
			catch (Exception ex)
			{
				// Log exception here (audit trail)
				return StatusCode(500, new { response = "Error", message = ex.Message });
			}
		}






		[HttpGet]
		[Route("API/WebAPI/MatchAppKey")]
		public async Task<IActionResult> AppKeyMatch(string appkey)
		{
			const string SqltblFieldNo = @"
        SELECT Field1 
        FROM tblFieldNo 
        WHERE AppKey = @AppKey AND Approve = 1 AND Active=1";

			const string SqlActivityLog = @"
        UPDATE tblFieldNo 
        SET ActivityDate = @ActivityDate 
        WHERE AppKey = @AppKey";

			DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime();

			await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			await connection.OpenAsync();

			await using var transaction = await connection.BeginTransactionAsync();

			bool isMatch = false;

			try
			{
				// Step 1: Check if record exists
				await using var command = new SqlCommand(SqltblFieldNo, connection, (SqlTransaction)transaction);
				command.Parameters.Add(new SqlParameter("@AppKey", SqlDbType.VarChar, 10) { Value = appkey });

				var result = await command.ExecuteScalarAsync();

				if (result != null && result is string hashedAppKey)
				{
					isMatch = BCrypt.Net.BCrypt.Verify(appkey, hashedAppKey);
				}

				// Step 2: Update ActivityDate only if match
				if (isMatch)
				{
					await using var logCommand = new SqlCommand(SqlActivityLog, connection, (SqlTransaction)transaction);
					logCommand.Parameters.Add(new SqlParameter("@ActivityDate", SqlDbType.DateTime) { Value = deDate });
					logCommand.Parameters.Add(new SqlParameter("@AppKey", SqlDbType.VarChar, 10) { Value = appkey });

					await logCommand.ExecuteNonQueryAsync();
				}

				// Commit transaction
				await transaction.CommitAsync();
			}
			catch
			{
				// Rollback on error
				await transaction.RollbackAsync();
				throw; // Let ASP.NET handle exception (or log it)
			}

			return Ok(new { mymatch = isMatch });
		}

		[HttpGet]
		[Route("API/Register/RegisterList")]
		public async Task<ActionResult<IEnumerable<ModeltblFieldNo>>> GetRegisterList()
		{
			
			var result = new List<ModeltblFieldNo>();
			var query = "SELECT AppKey, ActivityDate, Remarks, Approve, Active FROM tblFieldNo ORDER BY ActivityDate";
			try
			{
				using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var cmd = new SqlCommand(query, conn);
			
				await conn.OpenAsync();
				using var reader = await cmd.ExecuteReaderAsync();
				while (await reader.ReadAsync())
				{
					result.Add(new ModeltblFieldNo
					{
						AppKey = reader["AppKey"].ToString(),
						ActivityDate = Convert.ToDateTime(reader["ActivityDate"].ToString()),
						Remarks = reader["Remarks"].ToString(),
						Approved = Convert.ToBoolean(reader["Approve"].ToString()),
                        Active = Convert.ToBoolean(reader["Active"].ToString()),
		
					});
				}
				return Ok(result);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Error retrieving category list: {ex.Message}");
			}
		}
	}
}
