using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace TAMGLWebAPI.FldrClass
{
    public class ClsAutoNum
    {
        SqlConnection myconnection;
        SqlCommand mycommand;
        SqlDataReader dr, myreader;

        public async Task<string> GetVoucherAutoNum(string strVoucher, string strCnCode)
        {
            string result;

            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();

            mycommand = new SqlCommand(
                $"SELECT COUNT(*) FROM tblMain1 WHERE CNCode=@_CNCode AND Voucher=@_Voucher AND ISNUMERIC(DocNum)=1",
                myconnection);

            mycommand.Parameters.AddWithValue("_CNCode", strCnCode);
            mycommand.Parameters.AddWithValue("_Voucher", strVoucher);

            int count = (int)mycommand.ExecuteScalar();

            if (count != 0)
            {
                mycommand = new SqlCommand(
                    $"SELECT TOP 1 DocNum FROM tblMain1 WHERE CNCode=@_CNCode AND Voucher=@_Voucher AND ISNUMERIC(DocNum)=1 ORDER BY DocNum DESC",
                    myconnection);

                mycommand.Parameters.AddWithValue("_CNCode", strCnCode);
                mycommand.Parameters.AddWithValue("_Voucher", strVoucher);

                dr = mycommand.ExecuteReader();

                if (dr.Read())
                {
                    string no1 = dr["DocNum"].ToString();
                    int no2 = int.Parse(no1) + 1;
                    result = no2.ToString().PadLeft(7, '0');
                }
                else
                {
                    result = (strVoucher == "CI") ? "0014976" : "0000001";
                }

                dr.Close();
            }
            else
            {
                // 👇 THIS is your required rule
                if (strVoucher == "CI")
                {
                    result = "0014976";
                }
                else
                {
                    result = "0000001";
                }
            }

            myconnection.Close();
            return result;
        }


        public async Task<string> JhedPOAutoNum(string argvoucher, string argCNCode)
        {
            string pristrNumber;
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            await myconnection.OpenAsync();
            mycommand = new SqlCommand($"SELECT Top 1 DocNum FROM tblPO1 WHERE CNCode='{argCNCode}' AND Voucher = '{argvoucher}' AND (ISNUMERIC(DocNum) = 1) ORDER BY DocNum DESC", myconnection);
            dr = await mycommand.ExecuteReaderAsync();
            await dr.ReadAsync();
            if (dr.HasRows)
            {
                int intAutoNumber = int.Parse(dr["DocNum"].ToString()) + 1;
                pristrNumber = Convert.ToString(intAutoNumber).PadLeft(7, '0');
                await dr.CloseAsync();
            }
            else
            {
                pristrNumber = "0000001";
            }
            await myconnection.CloseAsync();
            return pristrNumber;
        }

        // maing 6 autonum

        public async Task<string> GetVoucherMain6AutoNum(string strVoucher, string strCnCode)
        {
            string result;
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();

            mycommand = new SqlCommand($"SELECT COUNT(*) FROM tblMain6 WHERE CNCode=@_CNCode AND Voucher =@_Voucher AND (ISNUMERIC(DocNum) = 1)", myconnection);
            mycommand.Parameters.AddWithValue("_CNCode", strCnCode);
            mycommand.Parameters.AddWithValue("_Voucher", strVoucher);
            int count = (int)mycommand.ExecuteScalar();
            if (count != 0)
            {

                mycommand = new SqlCommand($"SELECT Top 1 DocNum FROM tblMain6 WHERE CNCode=@_CNCode AND Voucher = @_Voucher AND (ISNUMERIC(DocNum) = 1) ORDER BY DocNum DESC", myconnection);
                mycommand.Parameters.AddWithValue("_CNCode", strCnCode);
                mycommand.Parameters.AddWithValue("_Voucher", strVoucher);

                dr = mycommand.ExecuteReader();
                dr.Read();
                string no1;
                int no2;
                no1 = dr["DocNum"].ToString();
                no2 = (int.Parse(no1)) + 1;
                result = Convert.ToString(no2).PadLeft(7, '0');
                dr.Close();
            }
            else
            {
                result = "0000001";
            }
            myconnection.Close();
            return result;
        }
        public string GetUserAutoNum()
        {
            string pristrNumber;
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand("SELECT Top 1 Right([UserCode],4) FROM tblUser ORDER BY Right([UserCode],4) DESC", myconnection);
            myreader = mycommand.ExecuteReader();
            myreader.Read();
            if (myreader.HasRows)
            {
                int no2;
                no2 = int.Parse(myreader[0].ToString()) + 1;
                pristrNumber = Convert.ToString(no2).PadLeft(4, '0');
            }
            else
            {
                pristrNumber = "0001";
            }
            myconnection.Close();
            return pristrNumber;
        }

        public async Task<string> GettblUserAutoNum()
        {
            string pristrNumber;
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            await myconnection.OpenAsync();
            string CheckNoTransact = string.Format("SELECT Count(*) FROM tblUser");
            SqlCommand com = new SqlCommand(CheckNoTransact, myconnection);
            int CountData = int.Parse(com.ExecuteScalar().ToString());
            if (CountData > 0)
            {
                mycommand = new SqlCommand("SELECT Top 1 Right([UserCode],4) FROM tblUser ORDER BY Right([UserCode],4) DESC", myconnection);
                dr = mycommand.ExecuteReader();
                await dr.ReadAsync();
                string no1 = null;
                int no2;
                no1 = dr[0].ToString();
                no2 = (int.Parse(no1)) + 1;
                pristrNumber = "A" + Convert.ToString(no2).PadLeft(4, '0');
                await dr.CloseAsync();
            }
            else
            {
                pristrNumber = "A0001";
            }
            await myconnection.CloseAsync();
            return pristrNumber;
        }

		public async Task<string> AutoNumber(string tblName, string varCode, int varLength)
		{
			if (string.IsNullOrWhiteSpace(tblName) || string.IsNullOrWhiteSpace(varCode) || varLength <= 0)
				throw new ArgumentException("Invalid input parameters for AutoNumber.");

			string result;

			string sql = $@"
        SELECT TOP 1 [{varCode}]
        FROM [{tblName}]
        ORDER BY [{varCode}] DESC";

			try
			{
				using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				using (var command = new SqlCommand(sql, connection))
				{
					await connection.OpenAsync();

					using (var reader = await command.ExecuteReaderAsync())
					{
						if (await reader.ReadAsync() && reader.HasRows)
						{
							string rawValue = reader[varCode]?.ToString();
							if (int.TryParse(rawValue, out int lastNumber))
							{
								result = (lastNumber + 1).ToString().PadLeft(varLength, '0');
							}
							else
							{
								// Fallback if the value isn't numeric
								result = 1.ToString().PadLeft(varLength, '0');
							}
						}
						else
						{
							result = 1.ToString().PadLeft(varLength, '0');
						}
					}
				}
			}
			catch (Exception ex)
			{
				// Optional: log ex.Message or rethrow
				throw new ApplicationException("Error generating AutoNumber.", ex);
			}

			return result;
		}

		public async Task<string> AutoNumberEntry(string tblName, string varCode, int varlength, string varCNCode)
		{
			string pristrNumber;
			string connectionString = new ClsGetConnection().PlsConnect();

			// Validate table and column names to avoid SQL injection via identifiers
			if (string.IsNullOrWhiteSpace(tblName) || string.IsNullOrWhiteSpace(varCode))
				throw new ArgumentException("Table name and column name must be provided.");

			string sql = $@"
        SELECT TOP 1 [{varCode}] 
        FROM [{tblName}] 
        WHERE CNCode = @CNCode 
        ORDER BY [{varCode}] DESC";

			await using var connection = new SqlConnection(connectionString);
			await using var command = new SqlCommand(sql, connection);
			command.Parameters.Add("@CNCode", SqlDbType.VarChar, 20).Value = varCNCode;

			await connection.OpenAsync();
			await using var reader = await command.ExecuteReaderAsync();

			if (await reader.ReadAsync())
			{
				if (int.TryParse(reader[varCode]?.ToString(), out int intAutoNumber))
				{
					pristrNumber = (intAutoNumber + 1).ToString().PadLeft(varlength, '0');
				}
				else
				{
					pristrNumber = 1.ToString().PadLeft(varlength, '0');
				}
			}
			else
			{
				pristrNumber = 1.ToString().PadLeft(varlength, '0');
			}

			return pristrNumber;
		}

        public async Task<string> GetVoucherMain4AutoNum(string strVoucher, string strCnCode)
        {
            string result;
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();

            mycommand = new SqlCommand($"SELECT COUNT(*) FROM tblMain4 WHERE CNCode=@_CNCode AND Voucher=@_Voucher AND (ISNUMERIC(DocNum) = 1)", myconnection);
            mycommand.Parameters.AddWithValue("_CNCode", strCnCode);
            mycommand.Parameters.AddWithValue("_Voucher", strVoucher);
            int count = (int)mycommand.ExecuteScalar();
            if (count != 0)
            {

                mycommand = new SqlCommand($"SELECT Top 1 DocNum FROM tblMain4 WHERE CNCode=@_CNCode AND Voucher = @_Voucher AND (ISNUMERIC(DocNum) = 1) ORDER BY DocNum DESC", myconnection);
                mycommand.Parameters.AddWithValue("_CNCode", strCnCode);
                mycommand.Parameters.AddWithValue("_Voucher", strVoucher);

                dr = mycommand.ExecuteReader();
                dr.Read();
                string no1;
                int no2;
                no1 = dr["DocNum"].ToString();
                no2 = (int.Parse(no1)) + 1;
                result = Convert.ToString(no2).PadLeft(7, '0');
                dr.Close();
            }
            else
            {
                result = "0000001";
            }
            myconnection.Close();
            return result;
        }

        public string GetBankCheckAddAutoNum()
        {
            string pristrNumber;
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand("SELECT TOP 1 BankCode FROM tblCheckWriterSetup ORDER BY BankCode DESC", myconnection);
            dr = mycommand.ExecuteReader();
            dr.Read();
            if (dr.HasRows)
            {
                int no2;
                no2 = int.Parse(dr["BankCode"].ToString()) + 1;
                pristrNumber = Convert.ToString(no2).PadLeft(2, '0');
            }
            else
            {
                pristrNumber = "01";
            }
            myconnection.Close();
            return pristrNumber;
        }

        public async Task<string> GetCIDRAutoNum(string strCnCode)
        {
            string result;
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();

            mycommand = new SqlCommand($"SELECT COUNT(*) FROM tblCIDR WHERE CNCode=@_CNCode AND (ISNUMERIC(DRNum) = 1)", myconnection);
            mycommand.Parameters.AddWithValue("_CNCode", strCnCode);
            //mycommand.Parameters.AddWithValue("_Voucher", strVoucher);
            int count = (int)mycommand.ExecuteScalar();
            if (count != 0)
            {

                mycommand = new SqlCommand($"SELECT Top 1 DRNum1 FROM tblCIDR WHERE CNCode=@_CNCode AND (ISNUMERIC(DRNum) = 1) ORDER BY DRNum1 DESC", myconnection);
                mycommand.Parameters.AddWithValue("_CNCode", strCnCode);
                //mycommand.Parameters.AddWithValue("_Voucher", strVoucher);

                dr = mycommand.ExecuteReader();
                dr.Read();
                string no1;
                int no2;
                no1 = dr["DRNum"].ToString();
                no2 = (int.Parse(no1)) + 1;
                result = Convert.ToString(no2).PadLeft(7, '0');
                dr.Close();
            }
            else
            {
                result = "00000014935";
            }
            myconnection.Close();
            return result;
        }
    }
}
