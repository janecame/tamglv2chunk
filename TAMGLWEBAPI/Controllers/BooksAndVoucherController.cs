using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace TAMGLWebAPI.Controllers
{
	[ApiController]
	public class BooksAndVoucherController : ControllerBase
	{
		//SqlConnection myconnection;
		//SqlCommand mycommand;
		//SqlDataReader myreader;
		//string SqlStatement;
		//string SqlSentenceView;


		[HttpGet]
		[Route("API/WebAPI/BookDetailsAI")]
		public IEnumerable<ModelDetailsBooksAI> GetBooksDetailsAI(
   string strURIDocNum,
   string strURIBeginDate,
   string strURIEndDate,
   string strReportType,
   string cncode)
		{
			// Determine SQL based on report type
			string sql = strReportType == "1"
				? @"SELECT DocNum, UserName, TDate, Reference, Remarks, WHDesc, CNCode, StockNumber, AQty, RowNum, StockDesc, WHCode, CatDesc, UM
            FROM ViewDetailsBookAI
            WHERE DocNum = @DocNum AND CNCode = @CNCode
            ORDER BY RowNum"
				: @"SELECT DocNum, UserName, TDate, Reference, Remarks, WHDesc, CNCode, StockNumber, AQty, RowNum, StockDesc, WHCode, CatDesc, UM
            FROM ViewDetailsBookAI
            WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode
            ORDER BY RowNum";

			var result = new List<ModelDetailsBooksAI>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				// Add parameters
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelDetailsBooksAI
						{
							TDate = reader["TDate"] == DBNull.Value ? null : (DateTime?)reader["TDate"],
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							WHDesc = reader["WHDesc"].ToString(),
							CNCode = reader["CNCode"].ToString(),
							StockNumber = reader["StockNumber"].ToString(),
							AQty = reader["AQty"] == DBNull.Value
	? null
	: Convert.ToInt32(reader["AQty"]),

							RowNum = reader["RowNum"] == DBNull.Value
	? null
	: Convert.ToInt32(reader["RowNum"]),

							StockDesc = reader["StockDesc"].ToString(),
							WHCode = reader["WHCode"].ToString(),
							CatDesc = reader["CatDesc"].ToString(),
							UM = reader["UM"].ToString()
						});
					}
				}
			}

			return result;
		}


		[HttpGet]
		[Route("API/WebAPI/BookDetailsPD")]
		public IEnumerable<ModelDetailsBooks> GetBooksDetailsPD(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, WHDesc, ActSalesman, TDate, Term, Reference, Remarks, StockNumber, StockDesc, UM, PIn, UP, VAT, ActDisct, Cost, PDisct FROM ViewDetailsBookPD WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, WHDesc, ActSalesman, TDate, Term, Reference, Remarks, StockNumber, StockDesc, UM, PIn, UP, VAT, ActDisct, Cost, PDisct FROM ViewDetailsBookPD WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelDetailsBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))

            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
				connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelDetailsBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							WHDesc = reader["WHDesc"].ToString(),
							ActSalesman = reader["ActSalesman"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							StockNumber = reader["StockNumber"].ToString(),
							StockDesc = reader["StockDesc"].ToString(),
							UM = reader["UM"].ToString(),
							//HeadingDesc = reader["HeadingDesc"].ToString(),
							PIn = Convert.ToInt32(reader["PIn"]),
							UP = Convert.ToDouble(reader["UP"]),
							VAT = Convert.ToDouble(reader["VAT"]),
							ActDisct = Convert.ToDouble(reader["ActDisct"]),
							Cost = Convert.ToDouble(reader["Cost"]),
							PDisct = Convert.ToDouble(reader["PDisct"]),
							//CheckBy = reader["CheckBy"] as string,
							//PrepBy = reader["PrepBy"] as string,
							//AppBy = reader["AppBy"] as string,
							MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
                        });
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookDetailsRTS")]
		public IEnumerable<ModelDetailsBooks> GetBooksDetailsRTS(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, WHDesc, ActSalesman, TDate, Term, Reference, Remarks, StockNumber, StockDesc, UM, POut, UP, VAT, ActDisct, Cost, PDisct, GrossAmt FROM ViewDetailsBookRTS WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, WHDesc, ActSalesman, TDate, Term, Reference, Remarks, StockNumber, StockDesc, UM, POut, UP, VAT, ActDisct, Cost, PDisct, GrossAmt FROM ViewDetailsBookRTS WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelDetailsBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelDetailsBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							WHDesc = reader["WHDesc"].ToString(),
							ActSalesman = reader["ActSalesman"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							StockNumber = reader["StockNumber"].ToString(),
							StockDesc = reader["StockDesc"].ToString(),
							UM = reader["UM"].ToString(),
							POut = Convert.ToInt32(reader["POut"]),
							UP = Convert.ToDouble(reader["UP"]),
							VAT = Convert.ToDouble(reader["VAT"]),
							ActDisct = Convert.ToDouble(reader["ActDisct"]),
							Cost = Convert.ToDouble(reader["Cost"]),
							PDisct = Convert.ToDouble(reader["PDisct"]),
							GrossAmount = Convert.ToDouble(reader["GrossAmt"]),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookDetailsCI")]
		public IEnumerable<ModelDetailsBooks> GetBooksDetailsCI(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, WHDesc, ActSalesman, TDate, Term, Reference, Remarks, StockNumber, PIn, StockDesc, UM, Cost, POut, GrossAmt, UP, VAT, ActDisct, PDisct, Address FROM ViewDetailsBookCI WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, WHDesc, ActSalesman, TDate, Term, Reference, Remarks, StockNumber, PIn, StockDesc, UM, Cost, POut, GrossAmt, UP, VAT, ActDisct, PDisct, Address FROM ViewDetailsBookCI WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelDetailsBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
                using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelDetailsBooks
						{
							IC = reader["IC"].ToString(),
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							WHDesc = reader["WHDesc"].ToString(),
							ActSalesman = reader["ActSalesman"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							StockNumber = reader["StockNumber"].ToString(),
							StockDesc = reader["StockDesc"].ToString(),
							UM = reader["UM"].ToString(),
							PIn = Convert.ToInt32(reader["PIn"]),
							POut = Convert.ToInt32(reader["POut"]),
							UP = Convert.ToDouble(reader["UP"]),
							VAT = Convert.ToDouble(reader["VAT"]),
							ActDisct = Convert.ToDouble(reader["ActDisct"]),
							Cost = Convert.ToDouble(reader["Cost"]),
							PDisct = Convert.ToDouble(reader["PDisct"]),
							GrossAmount = Convert.ToDouble(reader["GrossAmt"]),
                            Address = reader["Address"].ToString(),
							//PrepBy = reader["PrepBy"].ToString(),
       //                     CheckBy = reader["CheckBy"].ToString(),
							//AppBy = reader["AppBy"].ToString(),

                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(),connection2)


                            //DRNum = reader["DRNum"].ToString()
                        });
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookDetailsRS")]
		public IEnumerable<ModelDetailsBooks> GetBooksDetailsRS(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, CustName, WHDesc, ActSalesman, TDate, Term, Reference, Remarks, StockNumber, StockDesc, UM, Cost, PIn, GrossAmt, UP, VAT, ActDisct, PDisct FROM ViewDetailsBookRS WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, CustName, WHDesc, ActSalesman, TDate, Term, Reference, Remarks, StockNumber, StockDesc, Cost, UM, PIn, GrossAmt, UP, VAT, ActDisct, PDisct FROM ViewDetailsBookRS WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelDetailsBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelDetailsBooks
						{
							DocNum = reader["DocNum"].ToString(),
							CustName = reader["CustName"].ToString(),
							WHDesc = reader["WHDesc"].ToString(),
							ActSalesman = reader["ActSalesman"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							StockNumber = reader["StockNumber"].ToString(),
							StockDesc = reader["StockDesc"].ToString(),
							UM = reader["UM"].ToString(),
							PIn = Convert.ToInt32(reader["PIn"]),
							UP = Convert.ToDouble(reader["UP"]),
							VAT = Convert.ToDouble(reader["VAT"]),
							ActDisct = Convert.ToDouble(reader["ActDisct"]),
							GrossAmount = Convert.ToDouble(reader["GrossAmt"]),
							Cost = Convert.ToDouble(reader["Cost"]),
							PDisct = Convert.ToDouble(reader["PDisct"]),
							//AppBy = reader["AppBy"].ToString(),
							//CheckBy = reader["CheckBy"].ToString(),
							//PrepBy = reader["PrepBy"].ToString(),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
                        });
					}
				}
			}

			return result;
		}


		[HttpGet]
		[Route("API/WebAPI/BookDetailsSO")]
		public IEnumerable<ModelDetailsBooks> GetBooksDetailsSO(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT DocNum, CustName, WHDesc, ActSalesman, TDate, Term, Reference, Remarks, StockNumber, StockDesc, UM, Cost, POut, GrossAmt, UP, VAT, ActDisct, PDisct FROM ViewDetailsBookSO WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT DocNum, CustName, WHDesc, ActSalesman, TDate, Term, Reference, Remarks, StockNumber, StockDesc, Cost, UM, POut, GrossAmt, UP, VAT, ActDisct, PDisct FROM ViewDetailsBookSO WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelDetailsBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelDetailsBooks
						{
							DocNum = reader["DocNum"].ToString(),
							CustName = reader["CustName"].ToString(),
							WHDesc = reader["WHDesc"].ToString(),
							ActSalesman = reader["ActSalesman"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							StockNumber = reader["StockNumber"].ToString(),
							StockDesc = reader["StockDesc"].ToString(),
							UM = reader["UM"].ToString(),
							POut = Convert.ToInt32(reader["POut"]),
							UP = Convert.ToDouble(reader["UP"]),
							VAT = Convert.ToDouble(reader["VAT"]),
							ActDisct = Convert.ToDouble(reader["ActDisct"]),
							GrossAmount = Convert.ToDouble(reader["GrossAmt"]),
							Cost = Convert.ToDouble(reader["Cost"]),
							PDisct = Convert.ToDouble(reader["PDisct"])
						});
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookDetailsDR")]
		public IEnumerable<ModelDetailsBooks> GetBooksDetailsDR(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, WHDesc, ActSalesman, TDate, Term, Reference, Remarks, StockNumber, PIn, StockDesc, UM, Cost, POut, GrossAmt, UP, VAT, ActDisct, PDisct FROM ViewDetailsBookDR WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, WHDesc, ActSalesman, TDate, Term, Reference, Remarks, StockNumber, PIn, StockDesc, Cost, UM, POut, GrossAmt, UP, VAT, ActDisct, PDisct FROM ViewDetailsBookDR WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelDetailsBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelDetailsBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							WHDesc = reader["WHDesc"].ToString(),
							ActSalesman = reader["ActSalesman"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							StockNumber = reader["StockNumber"].ToString(),
							StockDesc = reader["StockDesc"].ToString(),
							UM = reader["UM"].ToString(),
							PIn = Convert.ToInt32(reader["PIn"]),
							POut = Convert.ToInt32(reader["POut"]),
							UP = Convert.ToDouble(reader["UP"]),
							VAT = Convert.ToDouble(reader["VAT"]),
							ActDisct = Convert.ToDouble(reader["ActDisct"]),
							GrossAmount = Convert.ToDouble(reader["GrossAmt"]),
							Cost = Convert.ToDouble(reader["Cost"]),
							PDisct = Convert.ToDouble(reader["PDisct"]),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookDetailsAS")]
		public IEnumerable<ModelDetailsBooks> GetBooksDetailsAS(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, WHDesc, ActSalesman, TDate, Reference, Remarks, StockNumber, PIn, StockDesc, UM, Cost, POut, Qty, UP FROM ViewDetailsBookAS WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, WHDesc, ActSalesman, TDate, Reference, Remarks, StockNumber, PIn, StockDesc, Cost, UM, POut, Qty, UP FROM ViewDetailsBookAS WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelDetailsBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelDetailsBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							WHDesc = reader["WHDesc"].ToString(),
							ActSalesman = reader["ActSalesman"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							StockNumber = reader["StockNumber"].ToString(),
							StockDesc = reader["StockDesc"].ToString(),
							UM = reader["UM"].ToString(),
							PIn = Convert.ToInt32(reader["PIn"]),
							POut = Convert.ToInt32(reader["POut"]),
							UP = Convert.ToDouble(reader["UP"]),
							Cost = Convert.ToDouble(reader["Cost"]),
							QTY = Convert.ToDouble(reader["Qty"]),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}


		[HttpGet]
		[Route("API/WebAPI/BookDetailsCS")]
		public IEnumerable<ModelDetailsBooks> GetBooksDetailsCS(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, WHDesc, ActSalesman, TDate, Term, Reference, Remarks, StockNumber, StockDesc, PIn, Cost, UM, POut, UP, VAT, ActDisct, PDisct, GrossAmt FROM ViewDetailsBookCS WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, WHDesc, ActSalesman, TDate, Term, Reference, Remarks, StockNumber, StockDesc, PIn, Cost, UM, POut, UP, VAT, ActDisct, PDisct, GrossAmt FROM ViewDetailsBookCS WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelDetailsBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelDetailsBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							WHDesc = reader["WHDesc"].ToString(),
							ActSalesman = reader["ActSalesman"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							StockNumber = reader["StockNumber"].ToString(),
							StockDesc = reader["StockDesc"].ToString(),
							UM = reader["UM"].ToString(),
							PIn = Convert.ToInt32(reader["PIn"]),
							POut = Convert.ToInt32(reader["POut"]),
							UP = Convert.ToDouble(reader["UP"]),
							VAT = Convert.ToDouble(reader["VAT"]),
							ActDisct = Convert.ToDouble(reader["ActDisct"]),
							PDisct = Convert.ToDouble(reader["PDisct"]),
							Cost = Convert.ToDouble(reader["Cost"]),
							GrossAmount = Convert.ToDouble(reader["GrossAmt"]),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookAcctAS")]
		public IEnumerable<ModelAccountingBooks> GetBooksAcctAS(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookAS WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookAS WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelAccountingBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelAccountingBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							CheckNo = reader["CheckNo"].ToString(),
							CAmount = Convert.ToDouble(reader["CAmount"]),
							PA = reader["PA"].ToString(),
							AT = reader["AT"].ToString(),
							Refer = reader["Refer"].ToString(),
							Debit = Convert.ToDouble(reader["Debit"]),
							Credit = Convert.ToDouble(reader["Credit"]),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}


		[HttpGet]
		[Route("API/WebAPI/BookAcctPD")]
		public IEnumerable<ModelAccountingBooks> GetBooksAcctPD(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookPD WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookPD WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelAccountingBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelAccountingBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							CheckNo = reader["CheckNo"].ToString(),
							CAmount = Convert.ToDouble(reader["CAmount"]),
							PA = reader["PA"].ToString(),
							AT = reader["AT"].ToString(),
							Refer = reader["Refer"].ToString(),
							Debit = Convert.ToDouble(reader["Debit"]),
							Credit = Convert.ToDouble(reader["Credit"]),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookAcctRTS")]
		public IEnumerable<ModelAccountingBooks> GetBooksAcctRTS(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookRTS WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookRTS WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelAccountingBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelAccountingBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							CheckNo = reader["CheckNo"].ToString(),
							CAmount = Convert.ToDouble(reader["CAmount"]),
							PA = reader["PA"].ToString(),
							AT = reader["AT"].ToString(),
							Refer = reader["Refer"].ToString(),
							Debit = Convert.ToDouble(reader["Debit"]),
							Credit = Convert.ToDouble(reader["Credit"]),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookAcctCI")]
		public IEnumerable<ModelAccountingBooks> GetBooksAcctCI(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookCI WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookCI WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelAccountingBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelAccountingBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							CheckNo = reader["CheckNo"].ToString(),
							CAmount = Convert.ToDouble(reader["CAmount"]),
							PA = reader["PA"].ToString(),
							AT = reader["AT"].ToString(),
							Refer = reader["Refer"].ToString(),
							Debit = Convert.ToDouble(reader["Debit"]),
							Credit = Convert.ToDouble(reader["Credit"]),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookAcctRS")]
		public IEnumerable<ModelAccountingBooks> GetBooksAcctRS(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookRS WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookRS WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelAccountingBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelAccountingBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							CheckNo = reader["CheckNo"].ToString(),
							CAmount = Convert.ToDouble(reader["CAmount"]),
							PA = reader["PA"].ToString(),
							AT = reader["AT"].ToString(),
							Refer = reader["Refer"].ToString(),
							Debit = Convert.ToDouble(reader["Debit"]),
							Credit = Convert.ToDouble(reader["Credit"]),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookAcctDR")]
		public IEnumerable<ModelAccountingBooks> GetBooksAcctDR(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookDR WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookDR WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelAccountingBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelAccountingBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							CheckNo = reader["CheckNo"].ToString(),
							CAmount = Convert.ToDouble(reader["CAmount"]),
							PA = reader["PA"].ToString(),
							AT = reader["AT"].ToString(),
							Refer = reader["Refer"].ToString(),
							Debit = Convert.ToDouble(reader["Debit"]),
							Credit = Convert.ToDouble(reader["Credit"]),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookAcctCS")]
		public IEnumerable<ModelAccountingBooks> GetBooksAcctCS(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookCS WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookCS WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelAccountingBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelAccountingBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							CheckNo = reader["CheckNo"].ToString(),
							CAmount = Convert.ToDouble(reader["CAmount"]),
							PA = reader["PA"].ToString(),
							AT = reader["AT"].ToString(),
							Refer = reader["Refer"].ToString(),
							Debit = Convert.ToDouble(reader["Debit"]),
							Credit = Convert.ToDouble(reader["Credit"]),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}


		[HttpGet]
		[Route("API/WebAPI/BookAcctCV")]
		public IEnumerable<ModelAccountingBooks> GetBooksAcctCV(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit, ActRemarks FROM ViewBookCV WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit, ActRemarks FROM ViewBookCV WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelAccountingBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelAccountingBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							CheckNo = reader["CheckNo"].ToString(),
							CAmount = Convert.ToDouble(reader["CAmount"]),
							PA = reader["PA"].ToString(),
							AT = reader["AT"].ToString(),
							Refer = reader["Refer"].ToString(),
							Debit = Convert.ToDouble(reader["Debit"]),
							Credit = Convert.ToDouble(reader["Credit"]),
							ActRemarks = reader["ActRemarks"].ToString(),
                            //PrepBy = reader["PrepBy"].ToString(),
							//AppBy = reader["AppBy"].ToString(),
							//NoteBy = reader["NoteBy"].ToString(),
							//CheckBy = reader["CheckBy"].ToString(),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookAcctARV")]
		public IEnumerable<ModelAccountingBooks> GetBooksAcctARV(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookARV WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookARV WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelAccountingBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelAccountingBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							CheckNo = reader["CheckNo"].ToString(),
							CAmount = Convert.ToDouble(reader["CAmount"]),
							PA = reader["PA"].ToString(),
							AT = reader["AT"].ToString(),
							Refer = reader["Refer"].ToString(),
							Debit = Convert.ToDouble(reader["Debit"]),
							Credit = Convert.ToDouble(reader["Credit"]),

                              MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
                        });
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookAcctAPV")]
		public IEnumerable<ModelAccountingBooks> GetBooksAcctAPV(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookAPV WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookAPV WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelAccountingBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))

            using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelAccountingBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							CheckNo = reader["CheckNo"].ToString(),
							CAmount = Convert.ToDouble(reader["CAmount"]),
							PA = reader["PA"].ToString(),
							AT = reader["AT"].ToString(),
							Refer = reader["Refer"].ToString(),
							Debit = Convert.ToDouble(reader["Debit"]),
							Credit = Convert.ToDouble(reader["Credit"]),
							//PrepBy = reader["PrepBy"] as string,
							//CheckBy = reader["CheckBy"] as string,
							//AppBy = reader["AppBy"] as string,
							//NoteBy = reader["RevBy"] as string,

                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
                        });
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookAcctCRV")]
		public IEnumerable<ModelAccountingBooks> GetBooksAcctCRV(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookCRV WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookCRV WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelAccountingBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelAccountingBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							CheckNo = reader["CheckNo"].ToString(),
							CAmount = Convert.ToDouble(reader["CAmount"]),
							PA = reader["PA"].ToString(),
							AT = reader["AT"].ToString(),
							Refer = reader["Refer"].ToString(),
							Debit = Convert.ToDouble(reader["Debit"]),
							Credit = Convert.ToDouble(reader["Credit"]),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookAcctJV")]
		public IEnumerable<ModelAccountingBooks> GetBooksAcctJV(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookJV WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookJV WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelAccountingBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelAccountingBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							CheckNo = reader["CheckNo"].ToString(),
							CAmount = Convert.ToDouble(reader["CAmount"]),
							PA = reader["PA"].ToString(),
							AT = reader["AT"].ToString(),
							Refer = reader["Refer"].ToString(),
							Debit = Convert.ToDouble(reader["Debit"]),
							Credit = Convert.ToDouble(reader["Credit"]),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookAcctOR")]
		public IEnumerable<ModelAccountingBooks> GetBooksAcctOR(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookOR WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookOR WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelAccountingBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelAccountingBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							CheckNo = reader["CheckNo"].ToString(),
							CAmount = Convert.ToDouble(reader["CAmount"]),
							PA = reader["PA"].ToString(),
							AT = reader["AT"].ToString(),
							Refer = reader["Refer"].ToString(),
							Debit = Convert.ToDouble(reader["Debit"]),
							Credit = Convert.ToDouble(reader["Credit"]),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}


		[HttpGet]
		[Route("API/WebAPI/BookDetailsPO")]
		public IEnumerable<ModelDetailsBooks> GetBooksDetailsPO(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT DocNum, UserName, CustName, TDate, Term, Reference, Remarks, StockNumber, StockDesc, UM, PIn, UP, VAT, ActDisct, Cost, PDisct, PrepBy, AppBy, RecBy, RevBy FROM ViewDetailsBookPO WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT DocNum, UserName, CustName, TDate, Term, Reference, Remarks, StockNumber, StockDesc, UM, PIn, UP, VAT, ActDisct, Cost, PDisct, PrepBy, AppBy, RecBy, RevBy FROM ViewDetailsBookPO WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelDetailsBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelDetailsBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							StockNumber = reader["StockNumber"].ToString(),
							StockDesc = reader["StockDesc"].ToString(),
							UM = reader["UM"].ToString(),
							PIn = Convert.ToInt32(reader["PIn"]),
							UP = Convert.ToDouble(reader["UP"]),
							VAT = Convert.ToDouble(reader["VAT"]),
							ActDisct = Convert.ToDouble(reader["ActDisct"]),
							Cost = Convert.ToDouble(reader["Cost"]),
							PDisct = Convert.ToDouble(reader["PDisct"]),
							PrepBy = reader["PrepBy"].ToString(),
							AppBy = reader["AppBy"].ToString(),
							RecBy = reader["RecBy"].ToString(),
							RevBy = reader["RevBy"].ToString()

                        });
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookAcctMD")]
		public IEnumerable<ModelAccountingBooks> GetBooksAcctMD(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookMD WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT IC, DocNum, UserName, CustName, TDate, Term, Reference, Remarks, CheckNo, CAmount, PA, AT, Refer, Debit, Credit FROM ViewBookMD WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelAccountingBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelAccountingBooks
						{
							DocNum = reader["DocNum"].ToString(),
							UserName = reader["UserName"].ToString(),
							CustName = reader["CustName"].ToString(),
							TDate = Convert.ToDateTime(reader["TDate"]),
							Term = Convert.ToInt32(reader["Term"]),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							CheckNo = reader["CheckNo"].ToString(),
							CAmount = Convert.ToDouble(reader["CAmount"]),
							PA = reader["PA"].ToString(),
							AT = reader["AT"].ToString(),
							Refer = reader["Refer"].ToString(),
							Debit = Convert.ToDouble(reader["Debit"]),
							Credit = Convert.ToDouble(reader["Credit"]),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/BookDetailsMD")]
		public async Task<ActionResult<ModelMakeDeposit1>> GetDeposit(string docNum)
		{
			ModelMakeDeposit1 deposit = null;

			using (SqlConnection conn = new SqlConnection(new ClsGetConnection().PlsConnect()))
			{
				await conn.OpenAsync();

				// Main deposit header
				string sqlHeader = @"SELECT DocNum, UserName, CustName, CheckNo, CAmount, TDate, Reference, Remarks,
                                    CNCode FROM ViewBookMD1 WHERE DocNum=@DocNum";

				using (SqlCommand cmd = new SqlCommand(sqlHeader, conn))
				{
					cmd.Parameters.Add("@DocNum", SqlDbType.VarChar).Value = docNum;

					using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
					{
						if (await reader.ReadAsync())
						{
							deposit = new ModelMakeDeposit1
							{
								DocNum = reader["DocNum"].ToString(),
								UserName = reader["UserName"].ToString(),
								CustName = reader["CustName"].ToString(),
								CheckNo = reader["CheckNo"].ToString(),
								CAmount = double.Parse(reader["CAmount"].ToString()),
								TDate = reader["TDate"] as DateTime?,
								Reference = reader["Reference"].ToString(),
								Remarks = reader["Remarks"].ToString(),
								CNCode = reader["CNCode"].ToString(),
								SubModelMakeDeposit2 = new List<ModelMakeDeposit2>(),
								SubModelMakeDeposit3 = new List<ModelMakeDeposit3>()
							};
						}
					}
				}

				if (deposit == null)
					return NotFound();

				// SubModelMakeDeposit2 (checks deposited)
				string strMDNumber = $"MD{docNum}{deposit.CNCode}";
				string sqlChecks = @"SELECT CustName, Reference, TDate, CheckNo, DepositedAmt
                                     FROM ViewBookMD2 WHERE MDNumber=@MDNumber";

				using (SqlCommand cmd = new SqlCommand(sqlChecks, conn))
				{
					cmd.Parameters.Add("@MDNumber", SqlDbType.VarChar).Value = strMDNumber;

					using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
					{
						while (await reader.ReadAsync())
						{
							deposit.SubModelMakeDeposit2.Add(new ModelMakeDeposit2
							{
								CustName = reader["CustName"].ToString(),
								Reference = reader["Reference"].ToString(),
								TDate = reader["TDate"] as DateTime?,
								CheckNo = reader["CheckNo"].ToString(),
								DepositedAmt = double.Parse(reader["DepositedAmt"].ToString())
							});
						}
					}
				}

				// SubModelMakeDeposit3 (accounting entries)
				string sqlEntries = @"SELECT PA, AT, Refer, Debit, Credit, ActRemarks
                                      FROM ViewBookMD3 WHERE DocNum=@DocNum";

				using (SqlCommand cmd = new SqlCommand(sqlEntries, conn))
				{
					cmd.Parameters.Add("@DocNum", SqlDbType.VarChar).Value = docNum;

					using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
					{
						while (await reader.ReadAsync())
						{
							deposit.SubModelMakeDeposit3.Add(new ModelMakeDeposit3
							{
								PA = reader["PA"].ToString(),
								AT = reader["AT"].ToString(),
								Refer = reader["Refer"].ToString(),
								Debit = double.Parse(reader["Debit"].ToString()) ,
								Credit = double.Parse(reader["Credit"].ToString()),
                                ActRemarks = reader["ActRemarks"].ToString()
							});
						}
					}
				}
			}

			return Ok(deposit);
		}




		[HttpGet]
		[Route("API/WebAPI/BookDetailsTS")]
		public IEnumerable<ModelDetailsBooks> GetBookDetailsTS(string strURIDocNum, string strURIBeginDate, string strURIEndDate, string strReportType, string cncode)
		{
			string sql = strReportType == "1"
				? "SELECT * FROM ViewDetailsBookTS WHERE DocNum = @DocNum AND CNCode = @CNCode ORDER BY RowNum"
				: "SELECT * FROM ViewDetailsBookTS WHERE TDate BETWEEN @BeginDate AND @EndDate AND CNCode = @CNCode ORDER BY RowNum";

			var result = new List<ModelDetailsBooks>();

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var connection2 = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(sql, connection))
			{
				command.Parameters.Add(new SqlParameter("@DocNum", SqlDbType.VarChar, 20) { Value = strURIDocNum ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@BeginDate", SqlDbType.Date) { Value = strURIBeginDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@EndDate", SqlDbType.Date) { Value = strURIEndDate ?? (object)DBNull.Value });
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar, 10) { Value = cncode });

				connection.Open();
                connection2.Open();
				using (var reader = command.ExecuteReader())
				{
					while (reader.Read())
					{
						result.Add(new ModelDetailsBooks
						{
							TDate = DateTime.Parse(reader["TDate"].ToString()),
							DocNum = reader["DocNum"].ToString(),
							Reference = reader["Reference"].ToString(),
							Remarks = reader["Remarks"].ToString(),
							CustName = reader["CustName"].ToString(),
							SourceWH = reader["SourceWH"].ToString(),
							StockNumber = reader["StockNumber"].ToString(),
							StockDesc = reader["StockDesc"].ToString(),
							PIn = int.Parse(reader["PIn"].ToString()),
							//POut = double.Parse(dr["POut"].ToString()),
							Cost = double.Parse(reader["Cost"].ToString()),
							UM = reader["UM"].ToString(),
							WHDesc = reader["WHDesc"].ToString(),
							UserName = reader["UserName"].ToString(),
							QTY = double.Parse(reader["Qty"].ToString()),
                            MdlReportSignatories = new ClsFrancisVarious().GetReportSignatories(reader["IC"].ToString(), connection2)
						});
					}
				}
			}

			return result;
		}

	}
}
