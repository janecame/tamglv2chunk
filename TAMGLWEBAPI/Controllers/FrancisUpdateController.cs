using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data.Common;
using System.Data;
using System.Net;

namespace TAMGLWebAPI.Controllers
{
	[ApiController]
	public class FrancisUpdateController : ControllerBase
	{
		SqlConnection myconnection;
		SqlCommand mycommand;

		[HttpPut("API/WebAPI/Entry/UpdateCategory")]
		public async Task<IActionResult> UpdateCategoryAsync([FromBody] ModeltblCategory model)
		{
			if (model == null || string.IsNullOrWhiteSpace(model.CatCode))
			{
				return BadRequest("Invalid category data.");
			}

			const string sql = "UPDATE tblCategory SET CatDesc = @CatDesc WHERE CatCode = @CatCode";

			try
			{
				await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				await using var command = new SqlCommand(sql, connection);

				command.Parameters.Add("@CatDesc", SqlDbType.VarChar, 250).Value = model.CatDesc ?? (object)DBNull.Value;
				command.Parameters.Add("@CatCode", SqlDbType.VarChar, 20).Value = model.CatCode;

				await connection.OpenAsync();
				int rowsAffected = await command.ExecuteNonQueryAsync();

				if (rowsAffected == 0)
				{
					return NotFound("Category not found.");
				}

				return Ok("Category updated successfully.");
			}
			catch (SqlException ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, $"SQL Error: {ex.Message}");
			}
			catch (Exception ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, $"Unexpected Error: {ex.Message}");
			}
		}

		[HttpPut("API/WebAPI/Entry/UpdateChannel")]
		public async Task<IActionResult> UpdateChannelAsync([FromBody] ModeltblChannel model)
		{
			if (model == null || string.IsNullOrWhiteSpace(model.ChannelCode))
			{
				return BadRequest("Invalid channel data.");
			}

			const string sql = "UPDATE tblChannel SET ChannelDesc = @ChannelDesc WHERE ChannelCode = @ChannelCode";

			try
			{
				await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				await using var command = new SqlCommand(sql, connection);

				command.Parameters.Add("@ChannelDesc", SqlDbType.VarChar, 250).Value = model.ChannelDesc ?? (object)DBNull.Value;
				command.Parameters.Add("@ChannelCode", SqlDbType.VarChar, 20).Value = model.ChannelCode;

				await connection.OpenAsync();
				int rowsAffected = await command.ExecuteNonQueryAsync();

				if (rowsAffected == 0)
				{
					return NotFound(new { message = "Channel not found." });
				}

				return Ok(new { message = "Channel updated successfully." });
			}
			catch (SqlException ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, new { error = $"SQL Error: {ex.Message}" });
			}
			catch (Exception ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, new { error = $"Unexpected Error: {ex.Message}" });
			}
		}


		[HttpPut("API/WebAPI/Entry/UpdateSalesman")]
		public async Task<IActionResult> UpdateSalesmanAsync([FromBody] ModeltblSalesman model)
		{
			if (model == null || string.IsNullOrWhiteSpace(model.SMCode))
			{
				return BadRequest("Invalid salesman data.");
			}

			const string sql = "UPDATE tblSalesman SET SMDesc = @SMDesc, WHCode = @WHCode WHERE SMCode = @SMCode";

			try
			{
				await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				await using var command = new SqlCommand(sql, connection);

				command.Parameters.Add("@SMDesc", SqlDbType.VarChar, 100).Value = model.SMDesc ?? (object)DBNull.Value;
				command.Parameters.Add("@SMCode", SqlDbType.VarChar, 20).Value = model.SMCode;
				command.Parameters.Add("@WHCode", SqlDbType.VarChar, 20).Value = model.WHCode;

				await connection.OpenAsync();
				int rowsAffected = await command.ExecuteNonQueryAsync();

				if (rowsAffected == 0)
				{
					return NotFound(new { message = "Salesman not found." });
				}

				return Ok(new { message = "Salesman updated successfully." });
			}
			catch (SqlException ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, new { error = $"SQL Error: {ex.Message}" });
			}
			catch (Exception ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, new { error = $"Unexpected Error: {ex.Message}" });
			}
		}

		[HttpPut("API/WebAPI/Entry/UpdateCollector")]
		public async Task<IActionResult> UpdateCollectorAsync([FromBody] ModeltblCollector model)
		{
			if (model == null || string.IsNullOrWhiteSpace(model.CollectCode))
			{
				return BadRequest("Invalid collector data.");
			}

			const string sql = "UPDATE tblCollector SET CollectName = @CollectName WHERE CollectCode = @CollectCode";

			try
			{
				await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				await using var command = new SqlCommand(sql, connection);

				command.Parameters.Add("@CollectName", SqlDbType.VarChar, 100).Value = model.CollectName ?? (object)DBNull.Value;
				command.Parameters.Add("@CollectCode", SqlDbType.VarChar, 20).Value = model.CollectCode;

				await connection.OpenAsync();
				int rowsAffected = await command.ExecuteNonQueryAsync();

				if (rowsAffected == 0)
				{
					return NotFound(new { message = "Collector not found." });
				}

				return Ok(new { message = "Collector updated successfully." });
			}
			catch (SqlException ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, new { error = $"SQL Error: {ex.Message}" });
			}
			catch (Exception ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, new { error = $"Unexpected Error: {ex.Message}" });
			}
		}

		[HttpPut("API/WebAPI/Entry/UpdateGeogArea")]
		public async Task<IActionResult> UpdateGeogAreaAsync([FromBody] ModeltblGeogArea model)
		{
			if (model == null || string.IsNullOrWhiteSpace(model.GACode))
			{
				return BadRequest("Invalid geographic area data.");
			}

			const string sql = "UPDATE tblGeogArea SET GADesc = @GADesc WHERE GACode = @GACode";

			try
			{
				await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				await using var command = new SqlCommand(sql, connection);

				command.Parameters.Add("@GADesc", SqlDbType.VarChar, 100).Value = model.GADesc ?? (object)DBNull.Value;
				command.Parameters.Add("@GACode", SqlDbType.VarChar, 20).Value = model.GACode;

				await connection.OpenAsync();
				int rowsAffected = await command.ExecuteNonQueryAsync();

				if (rowsAffected == 0)
				{
					return NotFound(new { message = "Geographic area not found." });
				}

				return Ok(new { message = "Geographic area updated successfully." });
			}
			catch (SqlException ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, new { error = $"SQL Error: {ex.Message}" });
			}
			catch (Exception ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, new { error = $"Unexpected Error: {ex.Message}" });
			}
		}


		[HttpPut("API/WebAPI/Entry/UpdateWarehouse")]
		public async Task<IActionResult> UpdateWarehouseAsync([FromBody] ClsModelWarehouse model)
		{
			
			const string sql = "UPDATE tblWarehouse SET WHDesc = @WHDesc WHERE WHCode = @WHCode";

			try
			{
				await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				await using var command = new SqlCommand(sql, connection);

				command.Parameters.Add("@WHDesc", SqlDbType.VarChar, 200).Value = model.WHDesc;
				command.Parameters.Add("@WHCode", SqlDbType.VarChar, 20).Value = model.WHCode;

				await connection.OpenAsync();
				int rowsAffected = await command.ExecuteNonQueryAsync();

				if (rowsAffected == 0)
				{
					return NotFound(new { message = "Warehouse not found." });
				}

				return Ok(new { message = "Warehouse updated successfully." });
			}
			catch (SqlException ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, new { error = $"SQL Error: {ex.Message}" });
			}
			catch (Exception ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, new { error = $"Unexpected Error: {ex.Message}" });
			}
		}

		[HttpPut]
        [Route("API/WebAPI/Entry/UpdateUsers")]
        public HttpResponseMessage UpdateUsers(MdltblUsers MdltblUsers1)
        {
            string SqlStatement = "UPDATE tblUser SET UserName=@_UserName, PWord=@_PWord WHERE UserCode='" + MdltblUsers1.UserCode + "'";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_UserName", SqlDbType.VarChar).Value = MdltblUsers1.UserName;
            mycommand.Parameters.Add("_PWord", SqlDbType.VarChar).Value = MdltblUsers1.PWord;
            mycommand.ExecuteNonQuery();
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }

    }
}
