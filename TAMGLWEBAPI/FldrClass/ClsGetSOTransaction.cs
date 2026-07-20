using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;
using TAMGLWebAPI.FldrModel;

namespace TAMGLWebAPI.FldrClass
{
	public class ClsGetSOTransaction
	{
		public async Task<string> ClsGetReceiveBalAsync(string controlNo, string cnCode, DateTime tDate)
		{
			string connectionString = new ClsGetConnection().PlsConnect();
			string totalReceivable = "0";

			await using var connection = new SqlConnection(connectionString);
			await connection.OpenAsync();

			const string checkQuery = @"
        SELECT COUNT(*) 
        FROM ViewSOSaveReceiveBal 
        WHERE ControlNo = @ControlNo AND CNCode = @CNCode AND TDate <= @TDate";

			await using var checkCommand = new SqlCommand(checkQuery, connection);
			checkCommand.Parameters.Add(new SqlParameter("@ControlNo", SqlDbType.VarChar) { Value = controlNo });
			checkCommand.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cnCode });
			checkCommand.Parameters.Add(new SqlParameter("@TDate", SqlDbType.DateTime) { Value = tDate });

			int countData = (int)await checkCommand.ExecuteScalarAsync();

			if (countData > 0)
			{
				const string sumQuery = @"
            SELECT SUM(ReceiveBal) AS AlsReceiveBal 
            FROM ViewSOSaveReceiveBal 
            WHERE ControlNo = @ControlNo AND CNCode = @CNCode AND TDate <= @TDate";

				await using var sumCommand = new SqlCommand(sumQuery, connection);
				sumCommand.Parameters.Add(new SqlParameter("@ControlNo", SqlDbType.VarChar) { Value = controlNo });
				sumCommand.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cnCode });
				sumCommand.Parameters.Add(new SqlParameter("@TDate", SqlDbType.DateTime) { Value = tDate });

				object result = await sumCommand.ExecuteScalarAsync();
				totalReceivable = result != DBNull.Value ? result.ToString() : "0";
			}

			return totalReceivable;
		}

		public async Task<string> ClsGetReceiveSOAsync(string controlNo, string cnCode)
		{
			string connectionString = new ClsGetConnection().PlsConnect();
			string totalReceivable = "0";

			await using var connection = new SqlConnection(connectionString);
			await connection.OpenAsync();

			const string checkQuery = @"
        SELECT COUNT(*) 
        FROM ViewSOSaveReceiveSO 
        WHERE ControlNo = @ControlNo AND CNCode = @CNCode";

			await using var checkCommand = new SqlCommand(checkQuery, connection);
			checkCommand.Parameters.Add(new SqlParameter("@ControlNo", SqlDbType.VarChar) { Value = controlNo });
			checkCommand.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cnCode });

			int countData = (int)await checkCommand.ExecuteScalarAsync();

			if (countData > 0)
			{
				const string sumQuery = @"
            SELECT SUM(SOAmt) AS AlsReceiveBal 
            FROM ViewSOSaveReceiveSO 
            WHERE ControlNo = @ControlNo AND CNCode = @CNCode";

				await using var sumCommand = new SqlCommand(sumQuery, connection);
				sumCommand.Parameters.Add(new SqlParameter("@ControlNo", SqlDbType.VarChar) { Value = controlNo });
				sumCommand.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cnCode });

				object result = await sumCommand.ExecuteScalarAsync();
				totalReceivable = result != DBNull.Value ? result.ToString() : "0";
			}

			return totalReceivable;
		}

		public async Task<string> ClsGetCreditLimitAsync(string controlNo)
		{
			string connectionString = new ClsGetConnection().PlsConnect();
			string creditLimit = "0";

			await using var connection = new SqlConnection(connectionString);
			await connection.OpenAsync();

			const string query = "SELECT CreditLimit FROM tblCustomer WHERE ControlNo = @ControlNo";

			await using var command = new SqlCommand(query, connection);
			command.Parameters.Add(new SqlParameter("@ControlNo", SqlDbType.VarChar) { Value = controlNo });

			object result = await command.ExecuteScalarAsync();
			creditLimit = result is not null and not DBNull ? result.ToString() : "0";

			return creditLimit;
		}

		public async Task<int> ClsGetOverdueAsync(string controlNo, DateTime enterDate, string cnCode)
		{
			string connectionString = new ClsGetConnection().PlsConnect();
			int creditStatus = 0;

			await using var connection = new SqlConnection(connectionString);
			await connection.OpenAsync();

			await using var command = new SqlCommand("usp_Overdue", connection)
			{
				CommandType = CommandType.StoredProcedure,
				CommandTimeout = 900
			};

			command.Parameters.Add(new SqlParameter("@Paramenterdate", SqlDbType.DateTime) { Value = enterDate });
			command.Parameters.Add(new SqlParameter("@ParamControlNo", SqlDbType.VarChar) { Value = controlNo });
			command.Parameters.Add(new SqlParameter("@ParamCNCode", SqlDbType.VarChar) { Value = cnCode });

			await using var reader = await command.ExecuteReaderAsync();
			var dataTable = new DataTable();
			dataTable.Load(reader);

			creditStatus = dataTable.Rows.Count;
			return creditStatus;
		}



		public async Task InsertMain6Async(ClsModelTblMain6 model, string autonum, string strStatus, DateTime deDate, SqlConnection conn, SqlTransaction tran)
		{
			const string sqlquery1 = @"INSERT INTO tblMain6 
            (IC, DocNum, Voucher, UserCode, TDate, Reference, ControlNo, Remarks, Term, ASMCode, CNCode, PONum, DestCode, SPLevel, Status, ActDays, ReceiveAmt, SOAmt, DE, Serve, CancelledTran, Post, Void, WHCode)
            VALUES (@_IC, @_DocNum, @_Voucher, @_UserCode, @_TDate, @_Reference, @_ControlNo, @_Remarks, @_Term, @_ASMCode, @_CNCode, @_PONum, @_DestCode, @_SPLevel, @_Status, @_ActDays, @_ReceiveAmt, @_SOAmt, @_DE, @_Serve, @_CancelledTran, @_Post, @_Void, @_WHCode)";

			using (var cmd = new SqlCommand(sqlquery1, conn, tran))
			{
				cmd.Parameters.Add("_IC", SqlDbType.VarChar).Value = model.Voucher + autonum + model.CNCode;
				cmd.Parameters.Add("_DocNum", SqlDbType.VarChar).Value = autonum;
				cmd.Parameters.Add("_Voucher", SqlDbType.VarChar).Value = model.Voucher;
				cmd.Parameters.Add("_UserCode", SqlDbType.VarChar).Value = model.UserCode;
				cmd.Parameters.Add("_TDate", SqlDbType.DateTime).Value = model.TDate;
				cmd.Parameters.Add("_Reference", SqlDbType.VarChar).Value = model.Reference;
				cmd.Parameters.Add("_ControlNo", SqlDbType.VarChar).Value = model.ControlNo;
				cmd.Parameters.Add("_Remarks", SqlDbType.VarChar).Value = model.Remarks;
				cmd.Parameters.Add("_Term", SqlDbType.Int).Value = model.Term;
				cmd.Parameters.Add("_ASMCode", SqlDbType.VarChar).Value = model.ASMCode;
				cmd.Parameters.Add("_CNCode", SqlDbType.VarChar).Value = model.CNCode;
				cmd.Parameters.Add("_PONum", SqlDbType.VarChar).Value = model.PONum;
				cmd.Parameters.Add("_DestCode", SqlDbType.VarChar).Value = model.DestCode;
				cmd.Parameters.Add("_SPLevel", SqlDbType.VarChar).Value = model.SPLevel;
				cmd.Parameters.Add("_Status", SqlDbType.VarChar).Value = strStatus;
				cmd.Parameters.Add("_ActDays", SqlDbType.Int).Value = model.ActDays ?? (object)DBNull.Value;
				cmd.Parameters.Add("_ReceiveAmt", SqlDbType.Money).Value = model.ReceiveAmt ?? (object)DBNull.Value;
				cmd.Parameters.Add("_SOAmt", SqlDbType.Money).Value = model.SOAmt ?? (object)DBNull.Value;
				cmd.Parameters.Add("_DE", SqlDbType.DateTime).Value = deDate;
				cmd.Parameters.Add("_Serve", SqlDbType.Bit).Value = model.Serve ?? false;
				cmd.Parameters.Add("_CancelledTran", SqlDbType.Bit).Value = model.CancelledTran ?? false;
				cmd.Parameters.Add("_Post", SqlDbType.Bit).Value = model.Post ?? false;
				cmd.Parameters.Add("_Void", SqlDbType.Bit).Value = model.Void ?? false;
				cmd.Parameters.Add("_WHCode", SqlDbType.VarChar).Value = model.WHCode;

				await cmd.ExecuteNonQueryAsync();
			}

		}
	}
}