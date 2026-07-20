using TAMGLWebAPI.FldrClass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;
using System.Text.RegularExpressions;

namespace TAMGLWebAPI.Controllers
{
	
	[ApiController]
	public class FrancisDuplicateController : ControllerBase
	{
		//[HttpGet]
		//[Route("API/WebAPI/CheckDuplicateCategory")]
		//public bool CheckDuplicateRegion(string strURICatDesc)
		//{
		//	SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//	myconnection.Open();
		//	string SqlSentence = @"SELECT COUNT(1) FROM tblCategory
  //                         WHERE CatDesc = @strURICatDesc";
		//	SqlCommand mycommand = new SqlCommand(SqlSentence, myconnection);
		//	mycommand.Parameters.AddWithValue("@strURICatDesc", strURICatDesc);
		//	int count = (int)mycommand.ExecuteScalar();
		//	myconnection.Close();
		//	return count > 0;
		//}

		//[HttpGet]
		//[Route("API/WebAPI/CheckDuplicateChannel")]
		//public bool CheckDuplicateChannel(string strURIChannelDesc)
		//{
		//	SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//	myconnection.Open();
		//	string SqlSentence = @"SELECT COUNT(1) FROM tblChannel
  //                         WHERE ChannelDesc = @strURIChannelDesc";
		//	SqlCommand mycommand = new SqlCommand(SqlSentence, myconnection);
		//	mycommand.Parameters.AddWithValue("@strURIChannelDesc", strURIChannelDesc);
		//	int count = (int)mycommand.ExecuteScalar();
		//	myconnection.Close();
		//	return count > 0;
		//}


		//[HttpGet]
		//[Route("API/WebAPI/CheckDuplicateSalesman")]
		//public bool CheckDuplicateSalesman(string strURISMDesc)
		//{
		//	SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//	myconnection.Open();
		//	string SqlSentence = @"SELECT COUNT(1) FROM tblSalesman
  //                         WHERE SMDesc = @strURISMDesc";
		//	SqlCommand mycommand = new SqlCommand(SqlSentence, myconnection);
		//	mycommand.Parameters.AddWithValue("@strURISMDesc", strURISMDesc);
		//	int count = (int)mycommand.ExecuteScalar();
		//	myconnection.Close();
		//	return count > 0;
		//}

		//[HttpGet]
		//[Route("API/WebAPI/CheckDuplicateCollector")]
		//public bool CheckDuplicateCollector(string strURICollectName)
		//{
		//	SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//	myconnection.Open();
		//	string SqlSentence = @"SELECT COUNT(1) FROM tblCollector
  //                         WHERE CollectName = @strURICollectName";
		//	SqlCommand mycommand = new SqlCommand(SqlSentence, myconnection);
		//	mycommand.Parameters.AddWithValue("@strURICollectName", strURICollectName);
		//	int count = (int)mycommand.ExecuteScalar();
		//	myconnection.Close();
		//	return count > 0;
		//}

		//[HttpGet]
		//[Route("API/WebAPI/CheckDuplicateGeogArea")]
		//public bool CheckDuplicateGeogArea(string strURIGADesc)
		//{
		//	SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//	myconnection.Open();
		//	string SqlSentence = @"SELECT COUNT(1) FROM tblGeogArea
  //                         WHERE GADesc = @strURIGADesc";
		//	SqlCommand mycommand = new SqlCommand(SqlSentence, myconnection);
		//	mycommand.Parameters.AddWithValue("@strURIGADesc", strURIGADesc);
		//	int count = (int)mycommand.ExecuteScalar();
		//	myconnection.Close();
		//	return count > 0;
		//}

		//[HttpGet]
		//[Route("API/WEBAPI/Duplicate/CheckDuplicate")]
		//public string CheckIfDuplicate(string FldTableName, string FldFieldName, string FldValueFieldName)
		//{
		//	SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//	myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//	myconnection.Open();
		//	string CheckNoTransact = string.Format("SELECT Count(*) FROM {0} WHERE {1}='" + FldValueFieldName + "'", FldTableName, FldFieldName);
		//	SqlCommand com = new SqlCommand(CheckNoTransact, myconnection);
		//	int CountData = int.Parse(com.ExecuteScalar().ToString());
		//	myconnection.Close();
		//	if (CountData > 0)
		//	{
		//		return "Yes";
		//	}
		//	else
		//	{
		//		return "No";
		//	}
		//}

		[HttpGet]
		[Route("API/WEBAPI/Duplicate/CheckDuplicate")]
		public async Task<ActionResult<bool>> CheckIfDuplicate(string FldTableName, string FldFieldName, string FldValueFieldName)
		{
			if (string.IsNullOrWhiteSpace(FldTableName) || string.IsNullOrWhiteSpace(FldFieldName) || string.IsNullOrWhiteSpace(FldValueFieldName))
				return BadRequest("Invalid input parameters.");

			// Validate table and field names to prevent injection via identifiers
			if (!Regex.IsMatch(FldTableName, @"^[a-zA-Z0-9_]+$") || !Regex.IsMatch(FldFieldName, @"^[a-zA-Z0-9_]+$"))
				return BadRequest("Invalid table or field name.");

			string query = $"SELECT COUNT(*) FROM [{FldTableName}] WHERE [{FldFieldName}] = @FldValue";

			try
			{
				using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var cmd = new SqlCommand(query, conn);
				cmd.Parameters.Add(new SqlParameter("@FldValue", SqlDbType.VarChar) { Value = FldValueFieldName });

				await conn.OpenAsync();
				int count = Convert.ToInt32(await cmd.ExecuteScalarAsync());

				return Ok(count > 0 );
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Error checking duplicate: {ex.Message}");
			}
		}

		[HttpGet]
		[Route("API/WEBAPI/Duplicate/CheckDuplicateCNCode")]
		public async Task<ActionResult<bool>> CheckIfDuplicateCNCode(string FldTableName, string FldFieldName, string FldValueFieldName, string cncode)
		{
			if (string.IsNullOrWhiteSpace(FldTableName) || string.IsNullOrWhiteSpace(FldFieldName) ||
				string.IsNullOrWhiteSpace(FldValueFieldName) || string.IsNullOrWhiteSpace(cncode))
				return BadRequest("Invalid input parameters.");

			// Validate identifiers to prevent injection
			var identifierPattern = @"^[a-zA-Z_][a-zA-Z0-9_]*$";
			if (!Regex.IsMatch(FldTableName, identifierPattern) || !Regex.IsMatch(FldFieldName, identifierPattern))
				return BadRequest("Invalid table or field name.");

            var query = $@"
    SELECT COUNT(*)
    FROM [{FldTableName}]
    WHERE [{FldFieldName}] = @FldValue
      AND CNCode = @CNCode";

            try
			{
				using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var cmd = new SqlCommand(query, conn);
				cmd.Parameters.Add(new SqlParameter("@FldValue", SqlDbType.VarChar) { Value = FldValueFieldName });
				cmd.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });

				await conn.OpenAsync();
				var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());

				return Ok(count > 0);
			}
			catch (SqlException sqlEx)
			{
				return StatusCode(500, $"SQL error: {sqlEx.Message}");
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Unexpected error: {ex.Message}");
			}
		}


		[HttpGet]
		[Route("API/WEBAPI/Duplicate/GetFieldDuplicate")]
		public async Task<IActionResult> GetFieldDuplicate(string varTableName, string varFieldName, string varValue)
		{
			string sqlStatement = $@"
        SELECT CASE 
            WHEN EXISTS (
                SELECT 1 FROM [{varTableName}] WHERE [{varFieldName}] = @varValue
            ) THEN CAST(1 AS BIT)
            ELSE CAST(0 AS BIT)
        END";

			try
			{
				using SqlConnection connection = new(new ClsGetConnection().PlsConnect());
				await connection.OpenAsync();

				using SqlCommand command = new(sqlStatement, connection);
				command.Parameters.AddWithValue("@varValue", varValue ?? (object)DBNull.Value);

				var result = await command.ExecuteScalarAsync();
				return Ok(Convert.ToBoolean(result));
			}
			catch (SqlException ex)
			{
				// Optional: log error
				return StatusCode(500, $"SQL error: {ex.Message}");
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Unexpected error: {ex.Message}");
			}
		}
	}
}
