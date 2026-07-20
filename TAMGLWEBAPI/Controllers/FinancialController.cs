using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace TAMGLWebAPI.Controllers
{
    public class FinancialController : ControllerBase
    {
      
		[HttpGet]
		[Route("API/WEBAPI/FS/TrialBalance")]
		public async Task<IActionResult> TrialBalance(DateTime strURIBeginDate, DateTime strURIEndDate, string strURICNCode)
		{
			var results = new List<ModelTrialBalance>();
			string connectionString = new ClsGetConnection().PlsConnect();

			try
			{
				await using var connection = new SqlConnection(connectionString);
				await using var command = new SqlCommand("usp_TrialBalance2", connection)
				{
					CommandType = CommandType.StoredProcedure
				};

				command.Parameters.Add("@ParamBeginDate2", SqlDbType.DateTime).Value = strURIBeginDate;
				command.Parameters.Add("@ParamEndDate2", SqlDbType.DateTime).Value = strURIEndDate;
				command.Parameters.Add("@ParamCNCode2", SqlDbType.Char, 10).Value = strURICNCode;

				await connection.OpenAsync();
				await using var reader = await command.ExecuteReaderAsync();

				while (await reader.ReadAsync())
				{
					results.Add(new ModelTrialBalance
					{
						AcctNo = reader["AcctNo"].ToString(),
						TitleAcct = reader["TitleAcct"].ToString(),
						SumPrevBal = Convert.ToDouble(reader["SumPrevBal"]),
						SumCurrentDR = Convert.ToDouble(reader["SumCurrentDR"]),
						SumCurrentCR = Convert.ToDouble(reader["SumCurrentCR"]),
						SumNetActivity = Convert.ToDouble(reader["SumNetActivity"])
					});
				}

				return Ok(results);
			}
			catch (Exception ex)
			{
				// Optional: log exception
				return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving trial balance: {ex.Message}");
			}
		}



		[HttpGet]
		[Route("API/WEBAPI/BalanceSheet")]
		public async Task<IActionResult> BalanceSheet(DateTime strURIEnterDate, string strCNCode)
		{
			double dblLiabCap = 0;
			var results = new List<ModelBalanceSheet>();
			string connectionString = new ClsGetConnection().PlsConnect();

			string sql = @"
        SELECT AcctNo, FCDesc, FCSort, TitleAcct, Description, Number, SUM(TotAmt) AS SumTotAmt
        FROM ViewFSBalanceSheet
        WHERE TDate <= @EnterDate AND CNCode = @CNCode
        GROUP BY AcctNo, FCDesc, FCSort, TitleAcct, Description, Number
        ORDER BY FCSort, Number, AcctNo ASC";

			try
			{
				await using var connection = new SqlConnection(connectionString);
				await using var command = new SqlCommand(sql, connection);

				command.Parameters.Add("@EnterDate", SqlDbType.DateTime).Value = strURIEnterDate;
				command.Parameters.Add("@CNCode", SqlDbType.VarChar, 10).Value = strCNCode;

				await connection.OpenAsync();
				await using var reader = await command.ExecuteReaderAsync();

				while (await reader.ReadAsync())
				{

					results.Add(new ModelBalanceSheet
					{
						AcctNo = reader["AcctNo"].ToString(),
						FCDesc = reader["FCDesc"].ToString(),
						FCSort = reader["FCSort"].ToString(),
						TitleAcct = reader["TitleAcct"].ToString(),
						Description = reader["Description"].ToString(),
						Number = reader["Number"].ToString(),
						SumTotAmt = Convert.ToDouble(reader["SumTotAmt"]),
					});
				}

				// Append retained earnings
				var retained = new ClsFrancisVarious();
				retained.GetDetailsRetainedEarning();

				double dblNetIncome = double.Parse(retained.GetNetIncome(strURIEnterDate, strCNCode));
				results.Add(new ModelBalanceSheet
				{
					AcctNo = "400",
					FCDesc = retained.plsFCDesc,
					FCSort = retained.plsFCSort,
					TitleAcct = retained.plsTitleAcct,
					Description = retained.plsDescription,
					Number = retained.plsNumber,
					SumTotAmt = dblNetIncome,
				});

				return Ok(results);
			}
			catch (Exception ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving balance sheet: {ex.Message}");
			}
		}

		[HttpGet]
		[Route("API/WebAPI/Report1/IncomeStatement")]
		public async Task<IActionResult> GetIncomeStatement(DateTime strURIBeginDate, DateTime strURIEndDate, string strURICNCode)
		{
			var results = new List<ModelIncomeStatement>();
			string sql = @"
        SELECT TitleAcct, FCDesc, SUM(TotalAmt) AS TotalAmt
        FROM ViewFSIncomeStatement
        WHERE TDate BETWEEN @BeginDate AND @EndDate
        AND CNCode = @CNCode
        GROUP BY TitleAcct, FCDesc, AcctNo
        ORDER BY AcctNo";

			string connectionString = new ClsGetConnection().PlsConnect();

			try
			{
				await using var connection = new SqlConnection(connectionString);
				await using var command = new SqlCommand(sql, connection);

				command.Parameters.Add("@BeginDate", SqlDbType.DateTime).Value = strURIBeginDate;
				command.Parameters.Add("@EndDate", SqlDbType.DateTime).Value = strURIEndDate;
				command.Parameters.Add("@CNCode", SqlDbType.Char, 10).Value = strURICNCode;

				await connection.OpenAsync();
				await using var reader = await command.ExecuteReaderAsync();

				while (await reader.ReadAsync())
				{
					results.Add(new ModelIncomeStatement
					{
						FCDesc = reader["FCDesc"].ToString(),
						TitleAcct = reader["TitleAcct"].ToString(),
						TotalAmt = double.Parse(reader["TotalAmt"].ToString())
					});
				}

				return Ok(results);
			}
			catch (Exception ex)
			{
				return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving income statement: {ex.Message}");
			}
		}


		
    }
}
