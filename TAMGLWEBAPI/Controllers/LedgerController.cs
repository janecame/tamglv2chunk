using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace HJPCGLWebAPI.Controllers
{

	[ApiController]
	public class LedgerController : ControllerBase
	{
		SqlConnection myconnection;
		SqlCommand mycommand;
		SqlDataReader myreader;

		[HttpGet]
		[Route("API/Ledger/GetSubsidiaryLedgerPA")]
		public async Task<IActionResult> GetSubsidiaryPA(DateTime strURIBeginDate, DateTime strURIEndDate,
	string strURIPA, string strURICNCode, string strURISType)
		{

			var results = new List<ModelSubsidiaryLedger>();
			string connectionString = new ClsGetConnection().PlsConnect();

			await using var connection = new SqlConnection(connectionString);
			await connection.OpenAsync();

			// Balance Forwarded (Real Accounts only)
			if (strURISType == "1")
			{
				string sqlBalanceForward = @"
            SELECT SUM(Debit) AS DRAmt, SUM(Credit) AS CRAmt, NormalBal
            FROM ViewSubsidiaryLedger1
            WHERE PA = @PA AND TDate < @BeginDate AND CNCode = @CNCode
            GROUP BY NormalBal";

				await using var cmdBalance = new SqlCommand(sqlBalanceForward, connection);
				cmdBalance.Parameters.Add("@PA", SqlDbType.VarChar, 20).Value = strURIPA;
				cmdBalance.Parameters.Add("@BeginDate", SqlDbType.DateTime).Value = strURIBeginDate;
				cmdBalance.Parameters.Add("@CNCode", SqlDbType.Char, 10).Value = strURICNCode;

				await using var readerBalance = await cmdBalance.ExecuteReaderAsync();
				if (await readerBalance.ReadAsync())
				{
					results.Add(new ModelSubsidiaryLedger
					{
						TDate1 = strURIBeginDate.AddDays(-1),
						DocRef1 = "",
						CheckNo1 = "",
						CustName1 = "Balance Forwarded",
						Reference = "",
						Remarks1 = "",
						DRAmt = Convert.ToDouble(readerBalance["DRAmt"].ToString()),
						CRAmt = Convert.ToDouble(readerBalance["CRAmt"].ToString()),
						NormalBal = readerBalance["NormalBal"].ToString()
					});
				}
				await readerBalance.CloseAsync();
			}

			// Ledger Entries
			string sqlLedger = @"
        SELECT TDate, DocRef, Reference, CheckNo, CustName, Remarks, Debit, Credit, NormalBal
        FROM ViewSubsidiaryLedger1
        WHERE PA = @PA AND TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode
        ORDER BY TDate";

			await using var cmdLedger = new SqlCommand(sqlLedger, connection);
			cmdLedger.Parameters.Add("@PA", SqlDbType.VarChar, 20).Value = strURIPA;
			cmdLedger.Parameters.Add("@BeginDate", SqlDbType.DateTime).Value = strURIBeginDate;
			cmdLedger.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = strURIEndDate;
			cmdLedger.Parameters.Add("@CNCode", SqlDbType.Char, 10).Value = strURICNCode;

			await using var readerLedger = await cmdLedger.ExecuteReaderAsync();
			while (await readerLedger.ReadAsync())
			{
				results.Add(new ModelSubsidiaryLedger
				{
					TDate1 = readerLedger.GetDateTime(readerLedger.GetOrdinal("TDate")),
					DocRef1 = readerLedger["DocRef"].ToString(),
					Reference = readerLedger["Reference"].ToString(),
					CheckNo1 = readerLedger["CheckNo"].ToString(),
					CustName1 = readerLedger["CustName"].ToString(),
					Remarks1 = readerLedger["Remarks"].ToString(),
					DRAmt = Convert.ToDouble(readerLedger["Debit"].ToString()),
					CRAmt = Convert.ToDouble(readerLedger["Credit"].ToString()),
					NormalBal = readerLedger["NormalBal"].ToString()
				});
			}

			return Ok(results);
		}

		//[HttpGet]
		//      [Route("API/Ledger/GetSubsidiaryLedgerPA")]
		//      //[Authorize]
		//      public IEnumerable<ModelSubsidiaryLedger> GetSubsidiaryPA(string strURIBeginDate, string strURIEndDate,
		//          string strURIPA, string strURICNCode)
		//      {
		//          List<ModelSubsidiaryLedger> ModelSubsidiaryLedgerMSSQL = new List<ModelSubsidiaryLedger>();
		//          myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//          myconnection.Open();
		//          mycommand = new SqlCommand("usp_subsidiaryledger2", myconnection);
		//          mycommand.CommandType = CommandType.StoredProcedure;
		//          mycommand.Parameters.Add("@Parambegindate2", SqlDbType.DateTime).Value = strURIBeginDate;
		//          mycommand.Parameters.Add("@Paramenddate2", SqlDbType.DateTime).Value = strURIEndDate;
		//          mycommand.Parameters.Add("@ParamPA2", SqlDbType.VarChar).Value = strURIPA;
		//          mycommand.Parameters.Add("@ParamCNCode2", SqlDbType.VarChar).Value = strURICNCode;
		//          mycommand.CommandTimeout = 900;
		//          myreader = mycommand.ExecuteReader();

		//          while (myreader.Read())
		//          {
		//              //double dblRBal = 0;
		//              //double dblDRAmt = double.Parse(myreader["DRAmt"].ToString());
		//              //double dblCRAmt = double.Parse(myreader["CRAmt"].ToString());

		//              //string strNormalBal = myreader["NormalBal"].ToString();
		//              //if (strNormalBal == "D")
		//              //{
		//              //	dblRBal = dblRBal + (dblDRAmt - dblCRAmt);
		//              //}
		//              //else
		//              //{
		//              //	dblRBal = dblRBal + (dblCRAmt - dblDRAmt);
		//              //}
		//              ModelSubsidiaryLedger ModelSubsidiaryLedger1 = new ModelSubsidiaryLedger
		//              {
		//                  TDate1 = DateTime.Parse(myreader["TDate1"].ToString()),
		//                  DocRef1 = myreader["DocRef1"].ToString(),
		//                  CheckNo1 = myreader["CheckNo1"].ToString(),
		//                  CustName1 = myreader["CustName1"].ToString(),
		//                  Remarks1 = myreader["Remarks1"].ToString(),
		//                  DRAmt = double.Parse(myreader["DRAmt"].ToString()),
		//                  CRAmt = double.Parse(myreader["CRAmt"].ToString()),
		//                  NormalBal = myreader["NormalBal"].ToString(),
		//                  //RunningBal = dblRBal,
		//              };
		//              ModelSubsidiaryLedgerMSSQL.Add(ModelSubsidiaryLedger1);
		//          }
		//          myreader.Close();
		//          myconnection.Close();
		//          return ModelSubsidiaryLedgerMSSQL;
		//      }

		[HttpGet]
		[Route("API/Ledger/GetSubsidiaryLedgerMain")]
		//[Authorize]
		public async Task<IActionResult> GetSubsidiaryMain(DateTime strURIBeginDate, DateTime strURIEndDate,
		string strURIAcctNo, string strURICNCode, string strURISType)
		{


			var results = new List<ModelSubsidiaryLedger>();
			string connectionString = new ClsGetConnection().PlsConnect();

			await using var connection = new SqlConnection(connectionString);
			await connection.OpenAsync();

			// Balance Forwarded (Real Accounts only)
			if (strURISType == "1")
			{
				string sqlBalance = @"
            SELECT SUM(Debit) AS DRAmt, SUM(Credit) AS CRAmt, NormalBal, AT
            FROM ViewSubsidiaryLedger1
            WHERE AcctNo = @AcctNo AND TDate < @BeginDate AND CNCode = @CNCode
            GROUP BY NormalBal, AT";

				await using var cmdBalance = new SqlCommand(sqlBalance, connection);
				cmdBalance.Parameters.Add("@AcctNo", SqlDbType.VarChar, 20).Value = strURIAcctNo;
				cmdBalance.Parameters.Add("@BeginDate", SqlDbType.DateTime).Value = strURIBeginDate;
				cmdBalance.Parameters.Add("@CNCode", SqlDbType.Char, 10).Value = strURICNCode;

				await using var readerBalance = await cmdBalance.ExecuteReaderAsync();
				if (await readerBalance.ReadAsync())
				{
					results.Add(new ModelSubsidiaryLedger
					{
						AT = readerBalance["AT"].ToString(),
						TDate1 = strURIBeginDate.AddDays(-1),
						DocRef1 = "",
						CheckNo1 = "",
						CustName1 = "",
						Remarks1 = "Balance Forwarded",
						DRAmt = Convert.ToDouble(readerBalance["DRAmt"].ToString()),
						CRAmt = Convert.ToDouble(readerBalance["CRAmt"].ToString()),
						NormalBal = readerBalance["NormalBal"].ToString()
					});
				}
				await readerBalance.CloseAsync();
			}

			// Ledger Entries
			string sqlLedger = @"
        SELECT TDate, DocRef, CheckNo, CustName, Remarks, Debit, Credit, NormalBal, AT
        FROM ViewSubsidiaryLedger1
        WHERE AcctNo = @AcctNo AND TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode
        ORDER BY TDate";

			await using var cmdLedger = new SqlCommand(sqlLedger, connection);
			cmdLedger.Parameters.Add("@AcctNo", SqlDbType.VarChar, 20).Value = strURIAcctNo;
			cmdLedger.Parameters.Add("@BeginDate", SqlDbType.DateTime).Value = strURIBeginDate;
			cmdLedger.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = strURIEndDate;
			cmdLedger.Parameters.Add("@CNCode", SqlDbType.Char, 10).Value = strURICNCode;

			await using var readerLedger = await cmdLedger.ExecuteReaderAsync();
			while (await readerLedger.ReadAsync())
			{
				results.Add(new ModelSubsidiaryLedger
				{
					AT = readerLedger["AT"].ToString(),
					TDate1 = readerLedger.GetDateTime(readerLedger.GetOrdinal("TDate")),
					DocRef1 = readerLedger["DocRef"].ToString(),
					CheckNo1 = readerLedger["CheckNo"].ToString(),
					CustName1 = readerLedger["CustName"].ToString(),
					Remarks1 = readerLedger["Remarks"].ToString(),
					DRAmt = Convert.ToDouble(readerLedger["Debit"].ToString()),
					CRAmt = Convert.ToDouble(readerLedger["Credit"].ToString()),
					NormalBal = readerLedger["NormalBal"].ToString()
				});
			}

			return Ok(results);
		}

		//[HttpGet]
		//      [Route("API/Ledger/GetSubsidiaryLedgerMain")]
		//      //[Authorize]
		//      public IEnumerable<ModelSubsidiaryLedger> GetSubsidiaryMain(string strURIBeginDate, string strURIEndDate,
		//          string strURIAcctNo, string strURICNCode)
		//      {
		//          List<ModelSubsidiaryLedger> ModelSubsidiaryLedgerMSSQL = new List<ModelSubsidiaryLedger>();
		//          myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//          myconnection.Open();
		//          mycommand = new SqlCommand("usp_subsidiaryledgerMain2", myconnection);
		//          mycommand.CommandType = CommandType.StoredProcedure;
		//          mycommand.Parameters.Add("@Parambegindate2", SqlDbType.DateTime).Value = strURIBeginDate;
		//          mycommand.Parameters.Add("@Paramenddate2", SqlDbType.DateTime).Value = strURIEndDate;
		//          mycommand.Parameters.Add("@ParamAcctNo2", SqlDbType.VarChar).Value = strURIAcctNo;
		//          mycommand.Parameters.Add("@ParamCNCode2", SqlDbType.VarChar).Value = strURICNCode;
		//          mycommand.CommandTimeout = 900;
		//          myreader = mycommand.ExecuteReader();

		//          while (myreader.Read())
		//          {
		//              double dblRBal = 0;
		//              double dblDRAmt = double.Parse(myreader["DRAmt"].ToString());
		//              double dblCRAmt = double.Parse(myreader["CRAmt"].ToString());

		//              string strNormalBal = myreader["NormalBal"].ToString();
		//              if (strNormalBal == "D")
		//              {
		//                  dblRBal = dblRBal + (dblDRAmt - dblCRAmt);
		//              }
		//              else
		//              {
		//                  dblRBal = dblRBal + (dblCRAmt - dblDRAmt);
		//              }
		//              ModelSubsidiaryLedger ModelSubsidiaryLedger1 = new ModelSubsidiaryLedger
		//              {
		//                  AT = myreader["AT"].ToString(),
		//                  TDate1 = DateTime.Parse(myreader["TDate1"].ToString()),
		//                  DocRef1 = myreader["DocRef1"].ToString(),
		//                  CheckNo1 = myreader["CheckNo1"].ToString(),
		//                  CustName1 = myreader["CustName1"].ToString(),
		//                  Remarks1 = myreader["Remarks1"].ToString(),
		//                  DRAmt = double.Parse(myreader["DRAmt"].ToString()),
		//                  CRAmt = double.Parse(myreader["CRAmt"].ToString()),
		//                  NormalBal = myreader["NormalBal"].ToString(),
		//                  //RunningBal = dblRBal,
		//              };
		//              ModelSubsidiaryLedgerMSSQL.Add(ModelSubsidiaryLedger1);
		//          }
		//          myreader.Close();
		//          myconnection.Close();
		//          return ModelSubsidiaryLedgerMSSQL;
		//      }

		[HttpGet]
		[Route("API/Ledger/GetGeneralLedger")]
		//[Authorize]
		public async Task<IActionResult> GetGeneralLedger(DateTime strURIBeginDate, DateTime strURIEndDate, string strURICNCode)
		{

			var results = new List<ModelGeneralLedger>();
			string connectionString = new ClsGetConnection().PlsConnect();

			try
			{
				await using var connection = new SqlConnection(connectionString);
				await using var command = new SqlCommand("usp_GeneralLedger2", connection)
				{
					CommandType = CommandType.StoredProcedure,
					CommandTimeout = 900
				};

				command.Parameters.Add("@ParamBeginDate2", SqlDbType.DateTime).Value = strURIBeginDate;
				command.Parameters.Add("@ParamEndDate2", SqlDbType.DateTime).Value = strURIEndDate;
				command.Parameters.Add("@ParamCNCode2", SqlDbType.VarChar, 10).Value = strURICNCode;

				await connection.OpenAsync();
				await using var reader = await command.ExecuteReaderAsync();

				while (await reader.ReadAsync())
				{
					results.Add(new ModelGeneralLedger
					{
						AcctNo = reader["AcctNo"].ToString(),
						TitleAcct = reader["TitleAcct"].ToString(),
						YearMonth = reader["YearMonth"].ToString(),
						Voucher = reader["Voucher"].ToString(),
						SumDR = Convert.ToDouble(reader["SumDR"].ToString()),
						SumCR = Convert.ToDouble(reader["SumCR"].ToString()),
						NormalBal = reader["NormalBal"].ToString()
					});
				}

				return Ok(results);
			}
			catch (Exception ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving general ledger: {ex.Message}");
			}
		}

		[HttpGet]
		[Route("API/WebAPI/IndLedgerCustomer")]
		public async Task<IActionResult> IndLedger(string strURIControlNo, DateTime strURIBeginDate,
	DateTime strURIEndDate, string strURICNCode, string strURIGroupType)
		{

			var results = new List<MDLIndLedger>();
			string connectionString = new ClsGetConnection().PlsConnect();

			try
			{
				await using var connection = new SqlConnection(connectionString);
				await using var command = new SqlCommand("usp_IndLedCust2", connection)
				{
					CommandType = CommandType.StoredProcedure
				};

				command.Parameters.Add("@ParamControlNo1", SqlDbType.VarChar, 20).Value = strURIControlNo;
				command.Parameters.Add("@Parambegindate1", SqlDbType.DateTime).Value = strURIBeginDate;
				command.Parameters.Add("@Paramenddate1", SqlDbType.DateTime).Value = strURIEndDate;
				command.Parameters.Add("@ParamCNCode1", SqlDbType.VarChar, 10).Value = strURICNCode;
				command.Parameters.Add("@ParamGroupType1", SqlDbType.VarChar, 2).Value = strURIGroupType;

				await connection.OpenAsync();
				await using var reader = await command.ExecuteReaderAsync();

				while (await reader.ReadAsync())
				{
					results.Add(new MDLIndLedger
					{
						DRAmt = Convert.ToDouble(reader["DRAmt"].ToString()),
						CRAmt = Convert.ToDouble(reader["CRAmt"].ToString()),
						TDate1 = reader.GetDateTime(reader.GetOrdinal("TDate1")),
						Reference1 = reader["Reference1"].ToString(),
						DocRef1 = reader["DocRef1"].ToString(),
						Remarks1 = reader["Remarks1"].ToString(),
						NormalBal = reader["NormalBal"].ToString(),
						Refer1 = reader["Refer1"].ToString(),
						CheckNo1 = reader["CheckNo1"].ToString()
					});
				}

				return Ok(results);
			}
			catch (Exception ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving individual ledger: {ex.Message}");
			}
		}

		[HttpGet]
		[Route("API/WebAPI/IndLedgerSupplier")]
		public async Task<IActionResult> IndLedgerSupplier(string strURIControlNo, DateTime strURIBeginDate,
	DateTime strURIEndDate, string strURICNCode, string strURIGroupType)
		{

			var results = new List<MDLIndLedger>();
			string connectionString = new ClsGetConnection().PlsConnect();

			try
			{
				await using var connection = new SqlConnection(connectionString);
				await using var command = new SqlCommand("usp_IndLedSupplier2", connection)
				{
					CommandType = CommandType.StoredProcedure
				};

				command.Parameters.Add("@ParamControlNo1", SqlDbType.VarChar, 20).Value = strURIControlNo;
				command.Parameters.Add("@Parambegindate1", SqlDbType.DateTime).Value = strURIBeginDate;
				command.Parameters.Add("@Paramenddate1", SqlDbType.DateTime).Value = strURIEndDate;
				command.Parameters.Add("@ParamCNCode1", SqlDbType.VarChar, 10).Value = strURICNCode;
				command.Parameters.Add("@ParamGroupType1", SqlDbType.VarChar, 2).Value = strURIGroupType;

				await connection.OpenAsync();
				await using var reader = await command.ExecuteReaderAsync();

				while (await reader.ReadAsync())
				{
					results.Add(new MDLIndLedger
					{
						DRAmt = Convert.ToDouble(reader["DRAmt"].ToString()),
						CRAmt = Convert.ToDouble(reader["CRAmt"].ToString()),
						TDate1 = reader.GetDateTime(reader.GetOrdinal("TDate1")),
						Reference1 = reader["Reference1"].ToString(),
						DocRef1 = reader["DocRef1"].ToString(),
						Remarks1 = reader["Remarks1"].ToString(),
						NormalBal = reader["NormalBal"].ToString(),
						Refer1 = reader["Refer1"].ToString(),
						CheckNo1 = reader["CheckNo1"].ToString()
					});
				}

				return Ok(results);
			}
			catch (Exception ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving individual ledger: {ex.Message}");
			}
		}

		//[HttpGet]
		//      [Route("API/WebAPI/IndLedger")]
		//      public IEnumerable<MDLIndLedger> IndLedger(string strControlNo, string strbeginDate,
		//          string strendDate, string strUsageCode, string strpristrCNCode)
		//      {
		//          myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//          myconnection.Open();
		//          mycommand = new SqlCommand("usp_IndLedCust2", myconnection);
		//          mycommand.CommandType = CommandType.StoredProcedure;
		//          mycommand.Parameters.Add("@ParamControlNo1", SqlDbType.VarChar).Value = strControlNo;
		//          mycommand.Parameters.Add("@Parambegindate1", SqlDbType.DateTime).Value = strbeginDate;
		//          mycommand.Parameters.Add("@Paramenddate1", SqlDbType.DateTime).Value = strendDate;
		//          mycommand.Parameters.Add("@ParamUsageCode1", SqlDbType.VarChar).Value = strUsageCode;
		//          mycommand.Parameters.Add("@ParamCNCode1", SqlDbType.VarChar).Value = strpristrCNCode;
		//          myreader = mycommand.ExecuteReader();
		//          while (myreader.Read())
		//          {
		//              MDLIndLedger MDLIndLedger1 = new MDLIndLedger()
		//              {
		//                  DRAmt = double.Parse(myreader["DRAmt"].ToString()),
		//                  CRAmt = double.Parse(myreader["CRAmt"].ToString()),
		//                  TDate1 = DateTime.Parse(myreader["TDate1"].ToString()),
		//                  Reference1 = myreader["Reference1"].ToString(),
		//                  DocRef1 = myreader["DocRef1"].ToString(),
		//                  Remarks1 = myreader["Remarks1"].ToString(),
		//                  NormalBal = myreader["NormalBal"].ToString(),
		//                  Refer1 = myreader["Refer1"].ToString(),
		//                  CheckNo1 = myreader["CheckNo1"].ToString(),
		//              };
		//              yield return MDLIndLedger1;
		//          }
		//          myreader.Close();
		//          myconnection.Close();
		//      }
	}
}
