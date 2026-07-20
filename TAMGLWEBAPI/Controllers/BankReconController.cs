using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Net;

namespace TAMGLWebAPI.Controllers
{
	[ApiController]
	public class BankReconController : ControllerBase
	{
	
		[HttpGet]
		[Route("API/WebAPI/BankRecon/BankList")]
		public IEnumerable<ModelBankList> GetBankList()
		{
			const string query = @"
        SELECT PA, D2Desc 
        FROM ViewBankList 
        ORDER BY D2Desc";

			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			using var command = new SqlCommand(query, connection);

			connection.Open();
			using var reader = command.ExecuteReader();

			while (reader.Read())
			{
				yield return new ModelBankList
				{
					PA = reader["PA"]?.ToString(),
					D2Desc = reader["D2Desc"]?.ToString()
				};
			}
		}

		
		[HttpGet]
		[Route("API/WebAPI/BankRecon/GetBookBalance")]
		public async Task<decimal> GetBookBalance(DateTime DTURIAsOfDate, string strURIBankCode, string strURICNCode)
		{
			const string query = @"
        SELECT SUM(Balance) AS SumBalance
        FROM ViewBankReconTransact
        WHERE TDate <= @AsOfDate AND PA = @BankCode AND CNCode = @CNCode";

			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			using var command = new SqlCommand(query, connection);
			command.Parameters.AddWithValue("@AsOfDate", DTURIAsOfDate);
			command.Parameters.AddWithValue("@BankCode", strURIBankCode);
			command.Parameters.AddWithValue("@CNCode", strURICNCode);

			await connection.OpenAsync();
			var result = await command.ExecuteScalarAsync();

			return result != DBNull.Value ? Convert.ToDecimal(result) : 0m;
		}


		[HttpGet]
		[Route("API/WebAPI/BankRecon/ShowTransaction")]
		public IEnumerable<ModelBankReconTransact> GetShowTransact(
	bool boolURIHide,
	DateTime DTURIAsOfDate,
	string strURIBankCode,
	string strURICNCode)
		{
			const string baseQuery = @"
        SELECT TDate, CNumber, Reference, CheckNo, Debit, Credit, Reconciled, IC, RowNum
        FROM ViewBankReconTransact
        WHERE TDate <= @AsOfDate AND PA = @BankCode AND CNCode = @CNCode";

			string query = boolURIHide
				? baseQuery + " AND Reconciled = 0"
				: baseQuery;

			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			using var command = new SqlCommand(query, connection);
			command.Parameters.Add("@AsOfDate", SqlDbType.DateTime).Value = DTURIAsOfDate;
			command.Parameters.Add("@BankCode", SqlDbType.VarChar).Value = strURIBankCode;
			command.Parameters.Add("@CNCode", SqlDbType.VarChar).Value = strURICNCode;

			connection.Open();
			using var reader = command.ExecuteReader();

			while (reader.Read())
			{
				yield return new ModelBankReconTransact
				{
					TDate = reader.GetDateTime(reader.GetOrdinal("TDate")),
					CNumber = reader["CNumber"]?.ToString(),
					Reference = reader["Reference"]?.ToString(),
					CheckNo = reader["CheckNo"]?.ToString(),
					Debit = Convert.ToDouble(reader["Debit"]),
					Credit = Convert.ToDouble(reader["Credit"]),
					Reconciled = Convert.ToBoolean(reader["Reconciled"]),
					IC = reader["IC"]?.ToString(),
					RowNum = Convert.ToInt32(reader["RowNum"])
				};
			}
		}

		
		[HttpPut]
		[Route("API/WebAPI/BankRecon/Reconcile")]
		public HttpResponseMessage UpdateReconTransact(ModelReconciledTransact ModelReconciledTransact1)
		{
			const string query = @"
        UPDATE tblMain3 
        SET Reconciled = @Reconciled 
        WHERE IC = @IC AND RowNum = @RowNum";

			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			using var command = new SqlCommand(query, connection);

			command.Parameters.Add("@Reconciled", SqlDbType.Bit).Value = true;
			command.Parameters.Add("@IC", SqlDbType.VarChar).Value = ModelReconciledTransact1.IC;
			command.Parameters.Add("@RowNum", SqlDbType.VarChar).Value= ModelReconciledTransact1.RowNum;

			connection.Open();
			command.ExecuteNonQuery();

			return new HttpResponseMessage(HttpStatusCode.OK);
		}

		
		[HttpGet]
		[Route("API/WebAPI/BankRecon/UnreconciledBalance")]
		public ModelUnreconciledBalance GetUnreconciledBalance(
	DateTime DTURIAsOfDate,
	string strURIBankCode,
	string strURICNCode)
		{
			const string query = @"
        SELECT 
            SUM(Debit) AS DepositInTransit, 
            SUM(Credit) AS OutstandingCheck 
        FROM ViewBankReconTransact 
        WHERE TDate <= @AsOfDate 
          AND PA = @BankCode 
          AND CNCode = @CNCode 
          AND Reconciled = 0";

			var result = new ModelUnreconciledBalance();

			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			using var command = new SqlCommand(query, connection);
			command.Parameters.AddWithValue("@AsOfDate", DTURIAsOfDate);
			command.Parameters.AddWithValue("@BankCode", strURIBankCode);
			command.Parameters.AddWithValue("@CNCode", strURICNCode);

			connection.Open();
			using var reader = command.ExecuteReader();

			if (reader.Read())
			{
				result.DepositInTransit = reader["DepositInTransit"] != DBNull.Value
					? Convert.ToDouble(reader["DepositInTransit"])
					: 0.0;

				result.OutstandingCheck = reader["OutstandingCheck"] != DBNull.Value
					? Convert.ToDouble(reader["OutstandingCheck"])
					: 0.0;
			}

			return result;
		}

		
		[HttpGet]
		[Route("API/WebAPI/BankRecon/CheckStatus")]
		public IEnumerable<ModelCheckStatus> GetCheckStatus(
	DateTime strURIAsOfDate,
	string strURIBankCode,
	string strURICNCode)
		{
			const string query = @"
        SELECT DITOC, TDate, CustName, CheckNo, Reference, Amt
        FROM ViewBankReconTransact
        WHERE TDate <= @AsOfDate AND PA = @BankCode AND CNCode = @CNCode AND Reconciled=0";

			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			using var command = new SqlCommand(query, connection);
			command.Parameters.Add("@AsOfDate", SqlDbType.DateTime).Value= strURIAsOfDate;
			command.Parameters.Add("@BankCode", SqlDbType.VarChar).Value= strURIBankCode;
			command.Parameters.Add("@CNCode", SqlDbType.VarChar).Value = strURICNCode;

			connection.Open();
			using var reader = command.ExecuteReader();

			while (reader.Read())
			{
				yield return new ModelCheckStatus
				{
					DITOC = reader["DITOC"]?.ToString(),
					TDate = Convert.ToDateTime(reader["TDate"]),
					CustName = reader["CustName"]?.ToString(),
					CheckNo = reader["CheckNo"]?.ToString(),
					Reference = reader["Reference"]?.ToString(),
					Amt = Convert.ToDouble(reader["Amt"])
				};
			}
		}
	}
}
		

