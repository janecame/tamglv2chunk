using HUDGLV2WebAPI.Authentication;
using TAMGLWebAPI.FldrClass;
using HUDGLWebAPI.Authentication;
using HUDGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Net;

namespace TAMGLWebAPI.Controllers
{
	[ApiController]
	public class SecurityController : Controller
	{
		SqlCommand mycommand;
		SqlConnection myconnection;
		SqlDataReader dr;



		[HttpGet]
		[Route("API/WebAPI/ConnectionStatus/Online")]
		public IActionResult ConnectionStatus()
		{
			return Ok("Connected!");
		}


		[HttpGet]
		[Route("API/HUDGLWebAPI/CheckUserName")]
		public string CheckUserName(string strUserName, string strPassword)
		{
			string result;
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();

			mycommand = new SqlCommand($"SELECT COUNT(*) FROM tblUser WHERE UserName=@_UserName", myconnection);
			mycommand.Parameters.AddWithValue("@_UserName", strUserName);
			mycommand.ExecuteNonQuery();

			int count = (int)mycommand.ExecuteScalar();
			if (count == 1)
			{
				return new ClsGetSomething().CheckingUserNamePass(strUserName, strPassword);
			}
			else
			{
				result = "Username does not exist";
			}
			myconnection.Close();
			return result;

		}

		[HttpGet]
		[Route("API/WebAPI/LoginUser/UserExist")]
		public IActionResult UserExist(string username)
		{
			if (string.IsNullOrWhiteSpace(username))
				return BadRequest("Username is required.");

			const string query = "SELECT COUNT(1) FROM tblUser WHERE UserName = @Username";

			try
			{
				using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				using (var command = new SqlCommand(query, connection))
				{
					command.Parameters.Add(new SqlParameter("@Username", SqlDbType.VarChar, 150) { Value = username });
					connection.Open();

					int count = (int)command.ExecuteScalar();
					bool userExists = count > 0;

					//return Ok(new { exists = userExists });
					//return Ok(new { userExists });
					return Ok(userExists);
				}
			}
			catch (Exception ex)
			{
				// Log the exception as needed
				return StatusCode(500, "An error occurred while checking user existence.");
			}
		}



		[HttpGet]
		[Route("API/WebAPI/tblUserAll/GetLoginlALlUserInfo")]
		public ActionResult<UserSession> GetLoginlALlUserInfo(string strUserName, string strPassword)
		{
			var jwtAuthenticationManager = new JwtAuthenticatonManagerAllUser(new AllUserAccountService());
			var userSession = jwtAuthenticationManager.GenerateJwtToken(strUserName, strPassword);// new ClsHash().getMd5Hash(strPassword));
			if (userSession is null)
			{
				return Unauthorized();
			}
			else
			{

				return userSession;
			}
		}


		//[HttpPost]
		//[Route("API/HJPC/WebAPI/InsertUser")]
		//public HttpResponseMessage PostUser(MdltblUsers MdltblUsers1)
		//{
		//	ClsHash hasher = new ClsHash();  // Create an instance of ClsHash
		//	string hashedPassword = hasher.getMd5Hash(MdltblUsers1.PWord);  // Hash the password

		//	string SqlStatement = "INSERT INTO tblUser (UserCode, PWord, GroupCode, UserName, CNCode, Active) " +
		//		" VALUES (@_UserCode, @_PWord, @_GroupCode, @_UserName, @_CNCode, @_Active) ";

		//	myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//	myconnection.Open();
		//	mycommand = new SqlCommand(SqlStatement, myconnection);
		//	mycommand.Parameters.Add("_UserCode", SqlDbType.VarChar).Value = "A" + new ClsAutoNum().GetUserAutoNum();
		//	mycommand.Parameters.Add("_PWord", SqlDbType.VarChar).Value = hashedPassword;  // Store hashed password
		//	mycommand.Parameters.Add("_GroupCode", SqlDbType.VarChar).Value = MdltblUsers1.GroupCode;
		//	mycommand.Parameters.Add("_UserName", SqlDbType.VarChar).Value = MdltblUsers1.UserName;
		//	mycommand.Parameters.Add("_CNCode", SqlDbType.VarChar).Value = MdltblUsers1.CNCode;
		//	mycommand.Parameters.Add("_Active", SqlDbType.Bit).Value = 1;
		//	mycommand.ExecuteNonQuery();
		//	myconnection.Close();

		//	return new HttpResponseMessage(HttpStatusCode.OK);
		//}


		[HttpPost]
		[Route("API/WEBAPI/Signup")]
		public async Task<IActionResult> Signup(ModelAdmintblUsers MdlUsers)
		{
			string varAutoNum = await new ClsAutoNum().AutoNumber("tblUser", "UserCode", 5);
			string varAutoNumGroup = await new ClsAutoNum().AutoNumber("tblGroup", "GroupCode", 5);

			DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime();

			string hashedPassword = BCrypt.Net.BCrypt.HashPassword(MdlUsers.PWord);

			const string SqltblGroup = @"
        INSERT INTO tblGroup (GroupCode, GroupName, CNCode)
        VALUES (@GroupCode, @GroupName, @CNCode)";

			const string SqltblUser = @"
        INSERT INTO tblUser (UserCode, GroupCode, UserName, CNCode, CompleteName, PWord, DateSignup)
        VALUES (@UserCode, @GroupCode, @UserName, @CNCode, @CompleteName, @PWord, @DateSignup)";

			const string SqltblCompanyName = @"
        INSERT INTO tblCompanyName (CNCode, CName, CAddress, CTelNo)
        VALUES (@CNCode, @CName, @CAddress, @CTelNo)";

			const string SqltblObjects = @"SELECT Path FROM tblObjects";

			const string SqltblPermission = @"
        INSERT INTO tblPermission (GroupCode, Path)
        VALUES (@GroupCode, @Path)";

			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			await connection.OpenAsync();

			// Insert tblGroup
			using var commandGroup = new SqlCommand(SqltblGroup, connection);
			commandGroup.Parameters.Add(new SqlParameter("@GroupCode", SqlDbType.VarChar, 5) { Value = varAutoNumGroup });
			commandGroup.Parameters.Add(new SqlParameter("@GroupName", SqlDbType.VarChar, 200) { Value = "Admin" });
			commandGroup.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 5) { Value = varAutoNum });
			await commandGroup.ExecuteNonQueryAsync();

			// Insert tblUser
			using var commandUser = new SqlCommand(SqltblUser, connection);
			commandUser.Parameters.Add(new SqlParameter("@UserCode", SqlDbType.VarChar, 5) { Value = varAutoNum });
			commandUser.Parameters.Add(new SqlParameter("@GroupCode", SqlDbType.VarChar, 5) { Value = varAutoNumGroup });
			commandUser.Parameters.Add(new SqlParameter("@UserName", SqlDbType.VarChar, 200) { Value = MdlUsers.UserName });
			commandUser.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 5) { Value = varAutoNum });
			commandUser.Parameters.Add(new SqlParameter("@CompleteName", SqlDbType.VarChar, 255) { Value = MdlUsers.CompleteName });
			commandUser.Parameters.Add(new SqlParameter("@PWord", SqlDbType.VarChar, 255) { Value = hashedPassword });
			commandUser.Parameters.Add(new SqlParameter("@DateSignup", SqlDbType.DateTime) { Value = deDate });
			await commandUser.ExecuteNonQueryAsync();

			// Insert tblCompanyName
			using var commandCompany = new SqlCommand(SqltblCompanyName, connection);
			commandCompany.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 5) { Value = varAutoNum });
			commandCompany.Parameters.Add(new SqlParameter("@CName", SqlDbType.VarChar, 255) { Value = MdlUsers.CName });
			commandCompany.Parameters.Add(new SqlParameter("@CAddress", SqlDbType.VarChar, 255) { Value = MdlUsers.CAddress });
			commandCompany.Parameters.Add(new SqlParameter("@CTelNo", SqlDbType.VarChar, 200) { Value = MdlUsers.CTelNo });
			await commandCompany.ExecuteNonQueryAsync();

			// Insert tblPermission from tblObjects
			using var commandObjects = new SqlCommand(SqltblObjects, connection);
			using var reader = await commandObjects.ExecuteReaderAsync();

			var paths = new List<string>();
			while (await reader.ReadAsync())
			{
				paths.Add(reader.GetString(reader.GetOrdinal("Path")));
			}
			reader.Close();

			foreach (var path in paths)
			{
				using var commandPermission = new SqlCommand(SqltblPermission, connection);
				commandPermission.Parameters.Add(new SqlParameter("@GroupCode", SqlDbType.VarChar, 20) { Value = varAutoNumGroup });
				commandPermission.Parameters.Add(new SqlParameter("@Path", SqlDbType.VarChar, 255) { Value = path });
				await commandPermission.ExecuteNonQueryAsync();
			}

			return Ok(new { response = "Ok", message = "Signup successful", userCode = varAutoNum });
		}

		[HttpGet]
		[Route("API/WebAPI/Admin/GetModelAdmintblGroup")]
		//[Authorize]
		public async Task<IActionResult> GetModelAdmintblGroup(string cncode)
		{
			var results = new List<ModelAdmintblGroup>();
			string connectionString = new ClsGetConnection().PlsConnect();

			string sql = @"
        SELECT GroupCode, GroupName
        FROM tblGroup WHERE CNCode=@CNCode
        ORDER BY GroupName";

			try
			{
				await using var connection = new SqlConnection(connectionString);
				await using var command = new SqlCommand(sql, connection);
				command.Parameters.Add("@CNCode", SqlDbType.VarChar, 5).Value = cncode;

				await connection.OpenAsync();
				await using var reader = await command.ExecuteReaderAsync();

				while (await reader.ReadAsync())
				{
					results.Add(new ModelAdmintblGroup
					{
						GroupCode = reader["GroupCode"].ToString(),
						GroupName = reader["GroupName"].ToString()
					});
				}

				return Ok(results);
			}
			catch (Exception ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving group list: {ex.Message}");
			}
		}

		[HttpPost]
		[Route("API/WEBAPI/InsertModeltblPermission")]
		public async Task<IActionResult> InsertModeltblPermission([FromBody] ModeltblPermission mdl)
		{
			if (mdl == null || string.IsNullOrWhiteSpace(mdl.GroupCode) || string.IsNullOrWhiteSpace(mdl.Path))
				return BadRequest("Invalid permission data.");

			const string sql = @"
        INSERT INTO tblPermission (GroupCode, Path)
        VALUES (@GroupCode, @Path)";

			try
			{
				using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				using (var command = new SqlCommand(sql, connection))
				{
					command.Parameters.Add("@GroupCode", SqlDbType.VarChar, 5).Value = mdl.GroupCode;
					command.Parameters.Add("@Path", SqlDbType.VarChar, 255).Value = mdl.Path;

					await connection.OpenAsync();
					await command.ExecuteNonQueryAsync();
				}

				return Ok(new { success = true, message = "Permission inserted successfully." });
			}
			catch (Exception ex)
			{
				// Optional: log ex.Message or ex.StackTrace
				return StatusCode(500, "An error occurred while inserting the permission.");
			}
		}

		[HttpDelete]
		[Route("API/WEBAPI/WEBAPIDelete/DeleteModeltblPermission")]
		public async Task<IActionResult> DeleteModeltblPermission([FromBody] ModeltblPermission mdl)
		{
			if (mdl == null || string.IsNullOrWhiteSpace(mdl.Path) || string.IsNullOrWhiteSpace(mdl.GroupCode))
				return BadRequest("Invalid permission data.");

			const string sql = @"
        DELETE FROM tblPermission
        WHERE Path = @Path AND GroupCode = @GroupCode";

			try
			{
				using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				using (var command = new SqlCommand(sql, connection))
				{
					command.Parameters.Add("@Path", SqlDbType.VarChar).Value = mdl.Path;
					command.Parameters.Add("@GroupCode", SqlDbType.VarChar).Value = mdl.GroupCode;

					await connection.OpenAsync();
					int rowsAffected = await command.ExecuteNonQueryAsync();

					if (rowsAffected == 0)
						return NotFound("No matching permission found to delete.");

					return Ok(new { success = true, deleted = rowsAffected });
				}
			}
			catch (Exception ex)
			{
				// Optional: log ex.Message or ex.StackTrace
				return StatusCode(500, "An error occurred while deleting the permission.");
			}
		}

		[HttpPost]
		[Route("API/WEBAPI/InsertModeltblGroup")]
		public async Task<IActionResult> InsertModeltblGroup([FromBody] ModeltblGroup mdl)
		{
			if (mdl == null || string.IsNullOrWhiteSpace(mdl.GroupName) || string.IsNullOrWhiteSpace(mdl.CNCode))
				return BadRequest("Invalid input data.");

			const string sql = @"
        INSERT INTO tblGroup (GroupCode, GroupName, CNCode)
        VALUES (@GroupCode, @GroupName, @CNCode)";

			try
			{
				var groupCode = await new ClsAutoNum().AutoNumber("tblGroup", "GroupCode", 5);

				using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				using (var command = new SqlCommand(sql, connection))
				{
					command.Parameters.Add("@GroupCode", SqlDbType.VarChar).Value = groupCode;
					command.Parameters.Add("@GroupName", SqlDbType.VarChar).Value = mdl.GroupName;
					command.Parameters.Add("@CNCode", SqlDbType.VarChar).Value = mdl.CNCode;

					await connection.OpenAsync();
					await command.ExecuteNonQueryAsync();
				}

				return Ok(new { success = true, groupCode });
			}
			catch (Exception ex)
			{
				// Optional: log ex.Message or ex.StackTrace
				return StatusCode(500, "An error occurred while inserting the group.");
			}
		}

		[HttpPut]
		[Route("API/UpdateWEBAPI/UpdateModeltblGroup")]
		public async Task<IActionResult> UpdateModeltblGroup([FromBody] ModeltblGroup mdl)
		{
			if (mdl == null || string.IsNullOrWhiteSpace(mdl.GroupCode) || string.IsNullOrWhiteSpace(mdl.GroupName))
				return BadRequest("Invalid group data.");

			const string sql = @"
        UPDATE tblGroup
        SET GroupName = @GroupName
        WHERE GroupCode = @GroupCode";

			try
			{
				using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				using (var command = new SqlCommand(sql, connection))
				{
					command.Parameters.Add("@GroupName", SqlDbType.VarChar, 100).Value = mdl.GroupName;
					command.Parameters.Add("@GroupCode", SqlDbType.VarChar, 50).Value = mdl.GroupCode;

					await connection.OpenAsync();
					int rowsAffected = await command.ExecuteNonQueryAsync();

					if (rowsAffected == 0)
						return NotFound("No matching group found to update.");

					return Ok(new { success = true, updated = rowsAffected });
				}
			}
			catch (Exception ex)
			{
				// Optional: log ex.Message or ex.StackTrace
				return StatusCode(500, "An error occurred while updating the group.");
			}
		}

		[HttpDelete]
		[Route("API/WEBAPI/WEBAPIDelete/DeleteModeltblGroup")]
		public async Task<IActionResult> DeleteModeltblGroup([FromBody] ModeltblGroup mdl)
		{
			if (mdl == null || string.IsNullOrWhiteSpace(mdl.GroupCode))
				return BadRequest("GroupCode is required.");

			const string sql = @"
        DELETE FROM tblGroup
        WHERE GroupCode = @GroupCode";

			try
			{
				using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				using (var command = new SqlCommand(sql, connection))
				{
					command.Parameters.Add("@GroupCode", SqlDbType.VarChar, 50).Value = mdl.GroupCode;

					await connection.OpenAsync();
					int rowsAffected = await command.ExecuteNonQueryAsync();

					if (rowsAffected == 0)
						return NotFound("No matching group found to delete.");

					return Ok(new { success = true, deleted = rowsAffected });
				}
			}
			catch (Exception ex)
			{
				// Optional: log ex.Message or ex.StackTrace
				return StatusCode(500, "An error occurred while deleting the group.");
			}
		}

		//[HttpGet]
		//[Route("API/WebAPI/Admin/GetModelAdmintblGroup")]
		////[Authorize]
		//public async Task<IActionResult> GetModelAdmintblGroup(string cncode)
		//{
		//	var results = new List<ModelAdmintblGroup>();
		//	string connectionString = new ClsGetConnection().PlsConnect();

		//	string sql = @"
		//      SELECT GroupCode, GroupName
		//      FROM tblGroup WHERE CNCode=@CNCode
		//      ORDER BY GroupName";

		//	try
		//	{
		//		await using var connection = new SqlConnection(connectionString);
		//		await using var command = new SqlCommand(sql, connection);
		//		command.Parameters.Add("@CNCode", SqlDbType.VarChar, 5).Value = cncode;

		//		await connection.OpenAsync();
		//		await using var reader = await command.ExecuteReaderAsync();

		//		while (await reader.ReadAsync())
		//		{
		//			results.Add(new ModelAdmintblGroup
		//			{
		//				GroupCode = reader["GroupCode"].ToString(),
		//				GroupName = reader["GroupName"].ToString()
		//			});
		//		}

		//		return Ok(results);
		//	}
		//	catch (Exception ex)
		//	{
		//		return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving group list: {ex.Message}");
		//	}
		//}

		//[HttpDelete]
		//[Route("API/WEBAPI/WEBAPIDelete/DeleteModeltblPermission")]
		//public async Task<IActionResult> DeleteModeltblPermission([FromBody] ModeltblPermission mdl)
		//{
		//	if (mdl == null || string.IsNullOrWhiteSpace(mdl.Path) || string.IsNullOrWhiteSpace(mdl.GroupCode))
		//		return BadRequest("Invalid permission data.");

		//	const string sql = @"
		//      DELETE FROM tblPermission
		//      WHERE Path = @Path AND GroupCode = @GroupCode";

		//	try
		//	{
		//		using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
		//		using (var command = new SqlCommand(sql, connection))
		//		{
		//			command.Parameters.Add("@Path", SqlDbType.VarChar).Value = mdl.Path;
		//			command.Parameters.Add("@GroupCode", SqlDbType.VarChar).Value = mdl.GroupCode;

		//			await connection.OpenAsync();
		//			int rowsAffected = await command.ExecuteNonQueryAsync();

		//			if (rowsAffected == 0)
		//				return NotFound("No matching permission found to delete.");

		//			return Ok(new { success = true, deleted = rowsAffected });
		//		}
		//	}
		//	catch (Exception ex)
		//	{
		//		// Optional: log ex.Message or ex.StackTrace
		//		return StatusCode(500, "An error occurred while deleting the permission.");
		//	}
		//}


		//[HttpPost]
		//[Route("API/WEBAPI/InsertModeltblPermission")]
		//public async Task<IActionResult> InsertModeltblPermission([FromBody] ModeltblPermission mdl)
		//{
		//	if (mdl == null || string.IsNullOrWhiteSpace(mdl.GroupCode) || string.IsNullOrWhiteSpace(mdl.Path))
		//		return BadRequest("Invalid permission data.");

		//	const string sql = @"
		//      INSERT INTO tblPermission (GroupCode, Path)
		//      VALUES (@GroupCode, @Path)";

		//	try
		//	{
		//		using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
		//		using (var command = new SqlCommand(sql, connection))
		//		{
		//			command.Parameters.Add("@GroupCode", SqlDbType.VarChar, 5).Value = mdl.GroupCode;
		//			command.Parameters.Add("@Path", SqlDbType.VarChar, 255).Value = mdl.Path;

		//			await connection.OpenAsync();
		//			await command.ExecuteNonQueryAsync();
		//		}

		//		return Ok(new { success = true, message = "Permission inserted successfully." });
		//	}
		//	catch (Exception ex)
		//	{
		//		// Optional: log ex.Message or ex.StackTrace
		//		return StatusCode(500, "An error occurred while inserting the permission.");
		//	}
		//}

		[HttpGet]
		[Route("API/WebAPI/Admin/GetModelAdmintblUser")]
		//[Authorize]
		public async Task<IActionResult> GetModelAdmintblUser(string cncode)
		{
			var results = new List<ModelAdmintblUsers>();
			string connectionString = new ClsGetConnection().PlsConnect();

			string sql = @"
        SELECT UserCode, GroupCode, UserName, CompleteName, CNCode, SMCode
        FROM tblUser WHERE CNCode=@CNCode
        ORDER BY UserName";

			try
			{
				await using var connection = new SqlConnection(connectionString);
				await using var command = new SqlCommand(sql, connection);

				command.Parameters.Add("@CNCode", SqlDbType.VarChar, 5).Value = cncode;
				await connection.OpenAsync();
				await using var reader = await command.ExecuteReaderAsync();


				while (await reader.ReadAsync())
				{
					results.Add(new ModelAdmintblUsers
					{
						UserCode = reader["UserCode"].ToString(),
						GroupCode = reader["GroupCode"].ToString(),
						UserName = reader["UserName"].ToString(),
						CompleteName = reader["CompleteName"].ToString(),
						CNCode = reader["CNCode"].ToString(),
						SMCode = reader["SMCode"].ToString()
						// PWord intentionally excluded for security
					});
				}

				return Ok(results);
			}
			catch (Exception ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving user list: {ex.Message}");
			}
		}



		[HttpPut]
		[Route("API/UpdateModeltblUser")]
		public async Task<IActionResult> UpdateModeltblUser([FromBody] ModelAdmintblUsers mdl)
		{
			const string sql = @"
        UPDATE tblUser SET CompleteName = @CompleteName, UserName=@UserName, GroupCode=@GroupCode
        WHERE UserCode = @UserCode";

			try
			{
				using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				using (var command = new SqlCommand(sql, connection))
				{
					command.Parameters.Add("@CompleteName", SqlDbType.VarChar, 250).Value = mdl.CompleteName;
					command.Parameters.Add("@UserName", SqlDbType.VarChar, 150).Value = mdl.UserName;
					command.Parameters.Add("@GroupCode", SqlDbType.VarChar, 150).Value = mdl.GroupCode;
					command.Parameters.Add("@UserCode", SqlDbType.VarChar, 5).Value = mdl.UserCode;


					await connection.OpenAsync();
					int rowsAffected = await command.ExecuteNonQueryAsync();

					if (rowsAffected == 0)
						return NotFound("No matching user found to update.");

					return Ok(new { success = true, updated = rowsAffected });
				}
			}
			catch (Exception ex)
			{
				// Optional: log ex.Message or ex.StackTrace
				return StatusCode(500, "An error occurred while updating the group.");
			}
		}

		[HttpGet]
		[Route("API/WebAPI/GetModeltblObjects")]
		public async Task<IActionResult> GetModeltblObjects()
		{
			var results = new List<ModeltblObjects>();
			string sql = "SELECT ObjectName, Path FROM tblObjects ORDER BY ObjectName";

			try
			{
				await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				await using var command = new SqlCommand(sql, connection);
				await connection.OpenAsync();
				await using var reader = await command.ExecuteReaderAsync();

				while (await reader.ReadAsync())
				{
					results.Add(new ModeltblObjects
					{
						ObjectName = reader["ObjectName"].ToString(),
						Path = reader["Path"].ToString()
					});
				}

				return Ok(results);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Error retrieving objects: {ex.Message}");
			}
		}

		[HttpGet]
		[Route("API/WebAPI/GetModeltblPermission")]
		public async Task<IActionResult> GetModeltblPermission(string strGroupCode)
		{
			if (string.IsNullOrWhiteSpace(strGroupCode))
				return BadRequest("GroupCode is required.");

			var results = new List<ModeltblPermission>();
			string sql = @"
        SELECT p.GroupCode, p.Path, o.ObjectName, p.RowNum
        FROM tblPermission p
        INNER JOIN tblObjects o ON o.Path = p.Path
        WHERE p.GroupCode = @GroupCode
        ORDER BY o.ObjectName";

			try
			{
				await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				await using var command = new SqlCommand(sql, connection);
				command.Parameters.Add("@GroupCode", SqlDbType.VarChar, 20).Value = strGroupCode;

				await connection.OpenAsync();
				await using var reader = await command.ExecuteReaderAsync();

				while (await reader.ReadAsync())
				{
					results.Add(new ModeltblPermission
					{
						GroupCode = reader["GroupCode"].ToString(),
						Path = reader["Path"].ToString(),
						ObjectName = reader["ObjectName"].ToString(),
						RowNum = reader["RowNum"].ToString()
					});
				}

				return Ok(results);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Error retrieving permissions: {ex.Message}");
			}
		}

		[HttpPost]
		[Route("API/WEBAPI/Admin/InsertUsers")]
		public async Task<IActionResult> InsertUsers([FromBody] ModelAdmintblUsers MdlUsers)
		{
			try
			{
				string varAutoNum = await new ClsAutoNum().AutoNumber("tblUser", "UserCode", 5);
				DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime().ConfigureAwait(false);

				const string sql = @"
			INSERT INTO tblUser (UserCode, GroupCode, UserName, CNCode, CompleteName, DateSignup)
			VALUES (@UserCode, @GroupCode, @UserName, @CNCode, @CompleteName, @DateSignup)";

				await using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
				await using var command = new SqlCommand(sql, connection);

				command.Parameters.Add("@UserCode", SqlDbType.VarChar).Value = varAutoNum;
				command.Parameters.Add("@GroupCode", SqlDbType.VarChar).Value = MdlUsers.GroupCode;
				command.Parameters.Add("@UserName", SqlDbType.VarChar).Value = MdlUsers.UserName;
				command.Parameters.Add("@CNCode", SqlDbType.VarChar).Value = MdlUsers.CNCode;
				command.Parameters.Add("@CompleteName", SqlDbType.VarChar).Value = MdlUsers.CompleteName;
				command.Parameters.Add("@DateSignup", SqlDbType.DateTime).Value = deDate;

				await connection.OpenAsync().ConfigureAwait(false);
				await command.ExecuteNonQueryAsync().ConfigureAwait(false);

				return Ok(new { success = true, userCode = varAutoNum });
			}
			catch (Exception ex)
			{
				// Optional: log ex.Message or ex.StackTrace
				return StatusCode(StatusCodes.Status500InternalServerError, $"Error inserting user: {ex.Message}");
			}
		}

		[HttpGet]
		[Route("API/WebAPI/PasswordNullOrNot")]
		public IActionResult IsPasswordNull(string username)
		{
			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand("SELECT PWord FROM tblUser WHERE UserName = @UserName", connection))
			{
				command.Parameters.Add(new SqlParameter("@UserName", SqlDbType.VarChar) { Value = username });

				connection.Open();
				var result = command.ExecuteScalar();

				bool isPasswordNull = result == DBNull.Value;

				return Ok(new { UserName = username, IsPasswordNull = isPasswordNull });
			}
		}


		[HttpPut]
		[Route("API/UpdatePassword")]
		public async Task<IActionResult> UpdatePassword([FromBody] ModelUpdatePassword mdl)
		{
			const string updateSql = "UPDATE tblUser SET PWord = @PWord WHERE UserName = @UserName";
			string hashedPassword = BCrypt.Net.BCrypt.HashPassword(mdl.NewPWord);

			try
			{
				using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				{
					await connection.OpenAsync();
					// Proceed with update
					using (var updateCommand = new SqlCommand(updateSql, connection))
					{
						updateCommand.Parameters.Add("@UserName", SqlDbType.VarChar, 150).Value = mdl.Username;
						updateCommand.Parameters.Add("@PWord", SqlDbType.VarChar, 250).Value = hashedPassword;

						int rowsAffected = await updateCommand.ExecuteNonQueryAsync();

						if (rowsAffected == 0)
							return NotFound("No matching user found to update.");
						return Ok(new { success = true, updated = rowsAffected });
					}
				}
			}
			catch (Exception ex)
			{
				// Optional: log ex.Message or ex.StackTrace
				return StatusCode(500, "An error occurred while updating the password.");
			}
		}


		[HttpGet]
		[Route("API/WebAPI/OldPasswordMatch")]
		public IActionResult OldPasswordMatch(string username, string pword)
		{
			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand("SELECT PWord FROM tblUser WHERE UserName = @UserName", connection))
			{
				command.Parameters.Add(new SqlParameter("@UserName", SqlDbType.VarChar) { Value = username });

				connection.Open();
				var result = command.ExecuteScalar();

				if (result == null || result == DBNull.Value)
				{
					// User not found or password is null
					return Ok(new { mymatch = false });
				}


				string hashedPassword = (string)result;
				bool isMatch = BCrypt.Net.BCrypt.Verify(pword, hashedPassword);

				return Ok(new { mymatch = isMatch });
			}
		}



        [HttpGet]
        [Route("API/Security/SecurityDate")]
        public async Task<ActionResult<IEnumerable<MdlSecurityDate>>> GetSecuritydate()
        {
            var result = new List<MdlSecurityDate>();
            var query = "SELECT * FROM tblsecuritydate ";

            try
            {
                using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
                using var cmd = new SqlCommand(query, conn);
               

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    result.Add(new MdlSecurityDate
                    {
                        BeginDate = Convert.ToDateTime(reader["BeginDate"]),
                        EndDate = Convert.ToDateTime(reader["EndDate"])
                    });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving category list: {ex.Message}");
            }
        }

        [HttpPut]
        [Route("API/Security/UpdateSecurityDate")]
        public HttpResponseMessage UpdateSecuritDate(MdlSecurityDate MdlSecurityDate1)
        {
            string SqlStatement = "UPDATE tblsecurityDate SET BeginDate=@_BeginDate, EndDate=@_EndDate";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_BeginDate", SqlDbType.DateTime).Value = MdlSecurityDate1.BeginDate;
            mycommand.Parameters.Add("_EndDate", SqlDbType.DateTime).Value = MdlSecurityDate1.EndDate;
            mycommand.ExecuteNonQuery();
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }
}

