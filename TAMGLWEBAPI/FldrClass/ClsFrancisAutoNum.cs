using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace TAMGLWebAPI.FldrClass
{
	public class ClsFrancisAutoNum
	{
		SqlConnection myconnection;
		SqlCommand mycommand;
		SqlDataReader myreader;

		
		public async Task<string> GetLastDocNumAsync(string voucher, string cnCode)
		{
			const string defaultDocNum = "0000000";
			const string query = @"
        SELECT TOP 1 DocNum 
        FROM tblMain1 
        WHERE Voucher = @Voucher AND CNCode = @CNCode AND Void = 0 
        ORDER BY DocNum DESC";

			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			using var command = new SqlCommand(query, connection);
			command.Parameters.Add("@Voucher", SqlDbType.VarChar, 20).Value = voucher;
			command.Parameters.Add("@CNCode", SqlDbType.VarChar, 20).Value = cnCode;

			await connection.OpenAsync();
			using var reader = await command.ExecuteReaderAsync();

			if (await reader.ReadAsync())
			{
				return reader["DocNum"].ToString();
			}

			return defaultDocNum;
		}

		//public string GetLastDocNum(string strURIVoucher, string strURICNCode)
		//{
		//	string pristrLastDocNum = "0000000";
		//	string strSqlGet = "SELECT Top 1 DocNum FROM tblMain1 WHERE Voucher='" + strURIVoucher + "'" +
		//		" AND CNCode='" + strURICNCode + "' AND Void=0 ORDER BY DocNum DESC";
		//	myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//	myconnection.Open();
		//	mycommand = new SqlCommand(strSqlGet, myconnection);
		//	myreader = mycommand.ExecuteReader();
		//	myreader.Read();
		//	if (myreader.HasRows)
		//	{
		//		pristrLastDocNum = myreader["DocNum"].ToString();
		//	}
		//	return pristrLastDocNum;
		//}

		//// For SO ///
		public string GetLastDocNum6(string strURIVoucher, string strURICNCode)
		{
			string pristrLastDocNum = "0000000";
			string strSqlGet = "SELECT Top 1 DocNum FROM tblMain6 WHERE Voucher='" + strURIVoucher + "'" +
				" AND CNCode='" + strURICNCode + "' AND Void=0 ORDER BY DocNum DESC";
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(strSqlGet, myconnection);
			myreader = mycommand.ExecuteReader();
			myreader.Read();
			if (myreader.HasRows)
			{
				pristrLastDocNum = myreader["DocNum"].ToString();
			}
			return pristrLastDocNum;
		}

		public async Task<string> GetPLAutoNum(string strVoucher, string strCNCode)
		{
			string sqlStatement = "SELECT Top 1 DocNum FROM tblPLNumber WHERE Voucher='" + strVoucher + "' AND CNCode='" + strCNCode + "' ORDER BY DocNum DESC";
			string pristrNumber;
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(sqlStatement, myconnection);
			myreader = mycommand.ExecuteReader();
			myreader.Read();
			if (myreader.HasRows)
			{
				int no2;
				no2 = int.Parse(myreader["DocNum"].ToString()) + 1;
				pristrNumber = Convert.ToString(no2).PadLeft(7, '0');
			}
			else
			{
				pristrNumber = "0000001";
			}
			myconnection.Close();
			return pristrNumber;
		}

		public string GetLastPickListNo(string strURIVoucher, string strURICNCode)
		{
			string pristrLastDocNum = "0000000";
			string strSqlGet = "SELECT Top 1 DocNum FROM tblPLNumber WHERE Voucher='" + strURIVoucher + "'" +
				" AND CNCode='" + strURICNCode + "'  ORDER BY DocNum DESC";
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(strSqlGet, myconnection);
			myreader = mycommand.ExecuteReader();
			myreader.Read();
			pristrLastDocNum = myreader["DocNum"].ToString();
			return pristrLastDocNum;
		}

		public string GettblMain7LastRowNum(string strIC)
		{
			string pristrNumber;
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand("SELECT Top 1 RowNum FROM tblMain7 WHERE IC='"+strIC+"' ORDER BY RowNum DESC", myconnection);
			myreader = mycommand.ExecuteReader();
			myreader.Read();
			if (myreader.HasRows)
			{
				int no2;
				no2 = int.Parse(myreader["RowNum"].ToString()) + 1;
				pristrNumber = Convert.ToString(no2).PadLeft(1, '0');
			}
			else
			{
				pristrNumber = "1";
			}
			myconnection.Close();
			return pristrNumber;
		}

        public string GetLastDocNumPO(string strURIVoucher, string strURICNCode)
        {
            string pristrLastDocNum = "0000000";
            string strSqlGet = "SELECT Top 1 DocNum FROM tblPO1 WHERE Voucher='" + strURIVoucher + "'" +
                " AND CNCode='" + strURICNCode + "' AND Void=0 ORDER BY DocNum DESC";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(strSqlGet, myconnection);
            myreader = mycommand.ExecuteReader();
            myreader.Read();
            if (myreader.HasRows)
            {
                pristrLastDocNum = myreader["DocNum"].ToString();

            }
            return pristrLastDocNum;
		}

		public string GetGroupAutoNum()
		{
			string pristrNumber;
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand("SELECT Top 1 GroupCode FROM tblGroup ORDER BY GroupCode DESC", myconnection);
			myreader = mycommand.ExecuteReader();
			myreader.Read();
			if (myreader.HasRows)
			{
				int no2;
				no2 = int.Parse(myreader["GroupCode"].ToString()) + 1;
				pristrNumber = Convert.ToString(no2).PadLeft(2, '0');
			}
			else
			{
				pristrNumber = "01";
			}
			myconnection.Close();
			return pristrNumber;
		}

        public string GetMOPAutoNum()
        {
            string pristrNumber;
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand("SELECT Top 1 MopCode FROM tblMOP ORDER BY MopCode DESC", myconnection);
            myreader = mycommand.ExecuteReader();
            myreader.Read();
            if (myreader.HasRows)
            {
                int no2;
                no2 = int.Parse(myreader["MopCode"].ToString()) + 1;
                pristrNumber = Convert.ToString(no2).PadLeft(3, '0');
            }
            else
            {
                pristrNumber = "000";
            }
            myconnection.Close();
            return pristrNumber;
        }

        public string GetLastDocNumMain4(string strURIVoucher, string strURICNCode)
        {
            string pristrLastDocNum = "0000000";
            string strSqlGet = "SELECT Top 1 DocNum FROM tblMain4 WHERE Voucher='" + strURIVoucher + "'" +
                " AND CNCode='" + strURICNCode + "' AND Void=0 ORDER BY DocNum DESC";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(strSqlGet, myconnection);
            myreader = mycommand.ExecuteReader();
            myreader.Read();
            if (myreader.HasRows)
            {
                pristrLastDocNum = myreader["DocNum"].ToString();

            }
            return pristrLastDocNum;
        }

        public string GetLastDRNum(string strURICNCode)
        {
            string pristrLastDocNum = "0000000";
            string strSqlGet = @"
SELECT TOP 1 DRNum 
FROM tblCIDR 
INNER JOIN tblMain1 ON tblMain1.IC = tblCIDR.IC 
WHERE tblCIDR.CNCode = @CNCode 
AND tblMain1.Void = 0 
ORDER BY DRNum DESC";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(strSqlGet, myconnection);
            mycommand.Parameters.AddWithValue("@CNCode", strURICNCode);
            myreader = mycommand.ExecuteReader();
            myreader.Read();
            if (myreader.HasRows)
            {
                pristrLastDocNum = myreader["DRNum"].ToString();

            }
            return pristrLastDocNum;
        }
    }
}
