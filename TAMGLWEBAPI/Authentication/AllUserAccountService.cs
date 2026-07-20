using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HUDGLWebAPI.Authentication
{
    public class AllUserAccountService
    {
        SqlConnection myconnection;
        SqlCommand mycommand;
        SqlDataReader dr;
        private List<UserAccount> _userAccountList;

		public AllUserAccountService()
		{
			_userAccountList = new List<UserAccount>();
			string connectionString = new ClsGetConnection().PlsConnect();

			using (SqlConnection connection = new SqlConnection(connectionString))
			using (SqlCommand command = new SqlCommand("SELECT * FROM tblUser WHERE Active=1", connection))
			{
				connection.Open();
				using (SqlDataReader reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						string cnCode = reader["CNCode"].ToString();
                        string smCode = reader["SMCode"].ToString();
                        string cName = GetCNameByCNCode(cnCode);
						string whCode = GetWHCode(reader["SMCode"].ToString());
						var user = new UserAccount
						{
							UserCode = reader["UserCode"].ToString(),
							UserName = reader["UserName"].ToString(),
							PWord = reader["PWord"].ToString(),
							GroupCode = reader["GroupCode"].ToString(),
							CNCode = cnCode,
							Active = Convert.ToBoolean(reader["Active"]),
							CompleteName = reader["CompleteName"].ToString(),
							CName = cName,
							SMCode = reader["SMCode"].ToString(),
							WHCode= whCode,
						};

						_userAccountList.Add(user);
					}
				}
			}
		}
		

        public UserAccount? GetAllUserAccountByUserName(string userName)
        {
            return _userAccountList.FirstOrDefault(x => x.UserName == userName);
        }

		public string GetCNameByCNCode(string cncode)
		{
			string cname = string.Empty;
			string connectionString = new ClsGetConnection().PlsConnect();

			using (SqlConnection connection = new SqlConnection(connectionString))
			using (SqlCommand command = new SqlCommand("SELECT CName FROM tblCompanyName WHERE CNCode = @CNCode", connection))
			{
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 50) { Value = cncode });
				connection.Open();
				object result = command.ExecuteScalar();

				if (result != null && result != DBNull.Value)
				{
					cname = result.ToString();
				}
			}

			return cname;
		}

		public string GetWHCode(string smcode)
		{
			string whcode = string.Empty;
			string connectionString = new ClsGetConnection().PlsConnect();

			using (SqlConnection connection = new SqlConnection(connectionString))
			using (SqlCommand command = new SqlCommand("SELECT WHCode FROM tblSalesman WHERE SMCode = @SMCode", connection))
			{
				command.Parameters.Add(new SqlParameter("@SMCode", SqlDbType.VarChar, 50) { Value = smcode });
				connection.Open();
				object result = command.ExecuteScalar();

				if (result != null && result != DBNull.Value)
				{
					whcode = result.ToString();
				}
			}

			return whcode;
		}
	}
}
