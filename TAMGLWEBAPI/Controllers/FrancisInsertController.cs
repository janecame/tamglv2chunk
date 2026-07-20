using TAMGLWebAPI.FldrClass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data.Common;
using System.Data;
using System.Net;
using TAMGLWebAPI.FldrModel;
using HUDGLWebAPI.FldrClass;

namespace TAMGLWebAPI.Controllers
{
	
	[ApiController]
	public class FrancisInsertController : ControllerBase
	{
		SqlConnection myconnection;
		SqlCommand mycommand;

		[HttpPost]
		[Route("API/WebAPI/Entry/InsertCategory")]
		public async Task<IActionResult> InsertCategory([FromBody] ModeltblCategory model)
		{
			string sql = @"INSERT INTO tblCategory (CatCode, CatDesc, CNCode)
                   VALUES (@_CatCode, @_CatDesc, @_CNCode)";

			try
			{
				using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var command = new SqlCommand(sql, connection);

				command.Parameters.Add("@_CatCode", SqlDbType.VarChar, 20).Value = await new ClsAutoNum().AutoNumber("tblCategory", "CatCode", 5);
				command.Parameters.Add("@_CatDesc", SqlDbType.VarChar, 100).Value = model.CatDesc;
				command.Parameters.Add("@_CNCode", SqlDbType.VarChar, 20).Value = model.CNCode;

				await connection.OpenAsync();
				await command.ExecuteNonQueryAsync();

				return Ok(new { message = "Category inserted successfully." });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new
				{
					error = "Database insert failed.",
					details = ex.Message
				});
			}
		}

		[HttpPost]
		[Route("API/WebAPI/Entry/InsertChannel")]
		public async Task<IActionResult> InsertChannel([FromBody] ModeltblChannel model)
		{
			const string sql = @"INSERT INTO tblChannel (ChannelCode, ChannelDesc, CNCode)
                         VALUES (@_ChannelCode, @_ChannelDesc, @_CNCode)";

			try
			{
				using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var command = new SqlCommand(sql, connection);

				command.Parameters.Add("@_ChannelCode", SqlDbType.VarChar, 20).Value = await new ClsAutoNum().AutoNumber("tblChannel", "ChannelCode", 5);
				command.Parameters.Add("@_ChannelDesc", SqlDbType.VarChar, 100).Value = model.ChannelDesc;
				command.Parameters.Add("@_CNCode", SqlDbType.VarChar, 20).Value = model.CNCode;

				await connection.OpenAsync();
				await command.ExecuteNonQueryAsync();

				return Ok(new { message = "Channel inserted successfully." });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new
				{
					error = "InsertChannel failed.",
					details = ex.Message
				});
			}
		}

		[HttpPost]
		[Route("API/WebAPI/Entry/InsertSalesman")]
		public async Task<IActionResult> InsertSalesman([FromBody] ModeltblSalesman model)
		{
			const string sql = @"INSERT INTO tblSalesman (SMCode, SMDesc, CNCode, WHCode)
                         VALUES (@_SMCode, @_SMDesc, @_CNCode, @_WHCode)";

			try
			{
				using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var command = new SqlCommand(sql, connection);

				command.Parameters.Add("@_SMCode", SqlDbType.VarChar, 20).Value = await new ClsAutoNum().AutoNumber("tblSalesman", "SMCode", 5);
				command.Parameters.Add("@_SMDesc", SqlDbType.VarChar, 100).Value = model.SMDesc;
				command.Parameters.Add("@_CNCode", SqlDbType.VarChar, 20).Value = model.CNCode;
				command.Parameters.Add("@_WHCode", SqlDbType.VarChar, 20).Value = model.WHCode;

				await connection.OpenAsync();
				await command.ExecuteNonQueryAsync();

				return Ok(new { message = "Salesman inserted successfully." });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new
				{
					error = "InsertSalesman failed.",
					details = ex.Message
				});
			}
		}

		[HttpPost]
		[Route("API/WebAPI/Entry/InsertCollector")]
		public async Task<IActionResult> InsertCollector([FromBody] ModeltblCollector model)
		{
			const string sql = @"INSERT INTO tblCollector (CollectCode, CollectName, CNCode)
                         VALUES (@_CollectCode, @_CollectName, @_CNCode)";

			try
			{
				using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var command = new SqlCommand(sql, connection);

				command.Parameters.Add("@_CollectCode", SqlDbType.VarChar, 20).Value = await new ClsAutoNum().AutoNumber("tblCollector", "CollectCode", 5);
				command.Parameters.Add("@_CollectName", SqlDbType.VarChar, 100).Value = model.CollectName;
				command.Parameters.Add("@_CNCode", SqlDbType.VarChar, 20).Value = model.CNCode;

				await connection.OpenAsync();
				await command.ExecuteNonQueryAsync();

				return Ok(new { message = "Collector inserted successfully." });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new
				{
					error = "InsertCollector failed.",
					details = ex.Message
				});
			}
		}

		[HttpPost]
		[Route("API/WebAPI/Entry/InsertGeogArea")]
		public async Task<IActionResult> InsertGeogArea([FromBody] ModeltblGeogArea model)
		{
			const string sql = @"INSERT INTO tblGeogArea (GACode, GADesc, CNCode)
                         VALUES (@_GACode, @_GADesc, @_CNCode)";

			try
			{
				using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var command = new SqlCommand(sql, connection);

				command.Parameters.Add("@_GACode", SqlDbType.VarChar, 20).Value = await new ClsAutoNum().AutoNumber("tblGeogArea", "GACode", 5);
				command.Parameters.Add("@_GADesc", SqlDbType.VarChar, 100).Value = model.GADesc;
				command.Parameters.Add("@_CNCode", SqlDbType.VarChar, 20).Value = model.CNCode;

				await connection.OpenAsync();
				await command.ExecuteNonQueryAsync();

				return Ok(new { message = "Geographic area inserted successfully." });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new
				{
					error = "InsertGeogArea failed.",
					details = ex.Message
				});
			}
		}

		//[HttpPost]
		//[Route("API/WEBAPI/InsertModeltblGroup")]
		//public async Task<IActionResult> InsertGroup([FromBody] ModeltblGroup model)
		//{
		//	const string sql = @"INSERT INTO tblGroup (GroupCode, GroupName, CNCode)
  //                       VALUES (@_GroupCode, @_GroupName, @_CNCode)";

		//	try
		//	{
		//		using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//		using var command = new SqlCommand(sql, connection);

		//		command.Parameters.Add("@_GroupCode", SqlDbType.VarChar, 20).Value = await new ClsAutoNum().AutoNumber("tblGroup", "GroupCode", 5);
		//		command.Parameters.Add("@_GroupName", SqlDbType.VarChar, 100).Value = model.GroupName;
		//		command.Parameters.Add("@_CNCode", SqlDbType.VarChar, 20).Value = model.CNCode;

		//		await connection.OpenAsync();
		//		await command.ExecuteNonQueryAsync();

		//		return Ok(new { message = "Group inserted successfully." });
		//	}
		//	catch (Exception ex)
		//	{
		//		return StatusCode(500, new
		//		{
		//			error = "InsertGroup failed.",
		//			details = ex.Message
		//		});
		//	}
		//}

		[HttpPost]
		[Route("API/WebAPI/Entry/InsertWarehouse")]
		public async Task<IActionResult> InsertWarehouse([FromBody] ClsModelWarehouse model)
		{
			const string sql = @"INSERT INTO tblWarehouse (WHCode, WHDesc, CNCode)
                         VALUES (@_WHCode, @_WHDesc, @_CNCode)";

			try
			{
				using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var command = new SqlCommand(sql, connection);

				command.Parameters.Add("@_WHCode", SqlDbType.VarChar, 20).Value = await new ClsAutoNum().AutoNumber("tblWarehouse", "WHCode", 5);
				command.Parameters.Add("@_WHDesc", SqlDbType.VarChar, 100).Value = model.WHDesc;
				command.Parameters.Add("@_CNCode", SqlDbType.VarChar, 20).Value = model.CNCode;

				await connection.OpenAsync();
				await command.ExecuteNonQueryAsync();

				return Ok(new { message = "Warehouse inserted successfully." });
			}
			catch (Exception ex)
			{
				return StatusCode(500, new
				{
					error = "InsertWarehouse failed.",
					details = ex.Message
				});
			}
		}

		//[HttpPost]
  //      [Route("API/WEBAPI/Admin/InsertUsers")]
  //      public async Task<HttpResponseMessage> InsertUsers(ModelAdmintblUsers MdlUsers)
  //      {
  //          try
  //          {
  //              string varUser = await new ClsAutoNum().GettblUserAutoNum();
  //              string SqltblUser = "INSERT INTO tblUser (UserCode, PWord, GroupCode, UserName, CNCode, CompleteName) " +
  //                                  "VALUES (@_UserCode, @_PWord, @_GroupCode, @_UserName, @_CNCode, @_CompleteName)";

  //              using (SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
  //              {
  //                  await myconnection.OpenAsync();
  //                  using (SqlCommand mycommand = new SqlCommand(SqltblUser, myconnection))
  //                  {
  //                      // Truncate values to avoid exceeding database limits
  //                      string userCode = varUser.Length > 20 ? varUser.Substring(0, 20) : varUser;
  //                      string pWord = new ClsHash().getMd5Hash(MdlUsers.PWord);
  //                      string groupCode = MdlUsers.GroupCode.Length > 10 ? MdlUsers.GroupCode.Substring(0, 10) : MdlUsers.GroupCode;
  //                      string userName = MdlUsers.UserName.Length > 50 ? MdlUsers.UserName.Substring(0, 50) : MdlUsers.UserName;
  //                      string cnCode = MdlUsers.CNCode.Length > 10 ? MdlUsers.CNCode.Substring(0, 10) : MdlUsers.CNCode;
  //                      string completeName = MdlUsers.CompleteName.Length > 100 ? MdlUsers.CompleteName.Substring(0, 100) : MdlUsers.CompleteName;

  //                      mycommand.Parameters.Add("_UserCode", SqlDbType.VarChar, 20).Value = userCode;
  //                      mycommand.Parameters.Add("_PWord", SqlDbType.VarChar, 255).Value = pWord;
  //                      mycommand.Parameters.Add("_GroupCode", SqlDbType.VarChar, 10).Value = groupCode;
  //                      mycommand.Parameters.Add("_UserName", SqlDbType.VarChar, 50).Value = userName;
  //                      mycommand.Parameters.Add("_CNCode", SqlDbType.VarChar, 10).Value = cnCode;
  //                      mycommand.Parameters.Add("_CompleteName", SqlDbType.VarChar, 100).Value = completeName;

  //                      await mycommand.ExecuteNonQueryAsync();
  //                  }
  //              }

  //              return new HttpResponseMessage(HttpStatusCode.OK);
  //          }
  //          catch (Exception ex)
  //          {
  //              return new HttpResponseMessage(HttpStatusCode.BadRequest)
  //              {
  //                  Content = new StringContent("Error: " + ex.Message)
  //              };
  //          }
  //      }

        //[HttpPost]
        //[Route("API/WEBAPI/InsertModeltblPermission")]
        //public HttpResponseMessage InsertModeltblPermission(ModeltblPermission Mdl1)
        //{
        //    string SqlStatement = "INSERT INTO tblPermission (GroupCode, Path) Values (@_GroupCode, @_Path)";
        //    myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
        //    myconnection.Open();
        //    mycommand = new SqlCommand(SqlStatement, myconnection);
        //    mycommand.Parameters.Add("_GroupCode", SqlDbType.VarChar).Value = Mdl1.GroupCode;
        //    mycommand.Parameters.Add("_Path", SqlDbType.VarChar).Value = Mdl1.Path;
        //    mycommand.ExecuteNonQuery();

        //    myconnection.Close();
        //    return new HttpResponseMessage(HttpStatusCode.OK);
        //}

        [HttpPost]
        [Route("API/WEBAPI/InsertModeltblMOP")]
        public HttpResponseMessage InsertMOP(ModeltblMOP ModeltblMOP1)
        {
            string SqlStatement = "INSERT INTO tblMOP (MopCode, MopDesc)" +
                " VALUES (@_MopCode, @_MopDesc)";

            using (SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                myconnection.Open();
                using (SqlCommand mycommand = new SqlCommand(SqlStatement, myconnection))
                {
                    mycommand.Parameters.Add("_MopCode", SqlDbType.VarChar).Value = new ClsFrancisAutoNum().GetMOPAutoNum();
                    mycommand.Parameters.Add("_MopDesc", SqlDbType.VarChar).Value = ModeltblMOP1.MopDesc;
                    mycommand.ExecuteNonQuery();
                }
            }

            return new HttpResponseMessage(HttpStatusCode.OK);
        }

    }
}
