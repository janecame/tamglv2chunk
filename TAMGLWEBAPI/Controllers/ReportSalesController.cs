using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data.Common;
using System.Data;

namespace TAMGLWebAPI.Controllers
{
    [ApiController]
    public class ReportSalesController : ControllerBase
    {
		SqlConnection myconnection;
		SqlCommand mycommand;
		SqlDataReader myreader;
		ClsFrancisVarious ClsFrancisVarious1 = new ClsFrancisVarious();

		[HttpGet]
		[Route("API/SalesReports/GetSalesAllCustomer")]
		//[Authorize]
		public IEnumerable<ModelSalesReport> GetSalesAllCustomer(string strURIBeginDate, string strURIEndDate, string? varControlNo,
			string strURICNCode)
		{
			List<ModelSalesReport> ModelSalesReportMSSQL = new List<ModelSalesReport>();
            string SqlStatement = @"
        SELECT CustName, StockNumber, StockDesc, IB, Piece,
               SUM(ConvertedQty) AS ConvertedQty,
               SUM(GrossAmt) AS GrossAmt,
               SUM(TotalDisct) AS TotalDisct
        FROM ViewSalesCICSRS
        WHERE TDate BETWEEN @BeginDate AND @EndDate
          AND CNCode = @CNCode ";

            if (!string.IsNullOrWhiteSpace(varControlNo))
            {
                SqlStatement += " AND ControlNo = @ControlNo ";
            }

            SqlStatement += @"
        GROUP BY CustName, StockNumber, StockDesc, IB, Piece
        ORDER BY CustName";


            using SqlConnection myconnection = new(new ClsGetConnection().PlsConnect());
            using SqlCommand mycommand = new(SqlStatement, myconnection);

            mycommand.Parameters.AddWithValue("@BeginDate", strURIBeginDate);
            mycommand.Parameters.AddWithValue("@EndDate", strURIEndDate);
            mycommand.Parameters.AddWithValue("@CNCode", strURICNCode);

            if (!string.IsNullOrWhiteSpace(varControlNo))
            {
                mycommand.Parameters.AddWithValue("@ControlNo", varControlNo);
            }

            myconnection.Open();

            using SqlDataReader myreader = mycommand.ExecuteReader();
            //myreader = mycommand.ExecuteReader();
			while (myreader.Read())
			{
				int intIB = int.Parse(myreader["IB"].ToString());
				int intPC = int.Parse(myreader["Piece"].ToString());
				
				int intConvertedQty = int.Parse(myreader["ConvertedQty"].ToString());
				ClsFrancisVarious1.ClsGetConvertedPieceBal(intConvertedQty, intIB, intPC);
				int intPCtoCSBal = int.Parse(ClsFrancisVarious1.plvarcsbal);
				int intPCtoIBBal = int.Parse(ClsFrancisVarious1.plvaribbal);
				int intPCtoPieceBal = int.Parse(ClsFrancisVarious1.plvarpiecebal);

				ModelSalesReport ModelSalesReport1 = new ModelSalesReport
				{
					CustName = myreader["CustName"].ToString(),
					StockNumber = myreader["StockNumber"].ToString(),
					StockDesc = myreader["StockDesc"].ToString(),
					ConvertedQty = intConvertedQty,
					PCtoCS = intPCtoCSBal,
					PCtoIB = intPCtoIBBal,
					PCtoPiece = intPCtoPieceBal,
					GrossAmt = double.Parse(myreader["GrossAmt"].ToString()),
					TotalDisct = double.Parse(myreader["TotalDisct"].ToString()),
				};
				ModelSalesReportMSSQL.Add(ModelSalesReport1);
			}
			myreader.Close();
			myconnection.Close();
			return ModelSalesReportMSSQL;
		}

		[HttpGet]
		[Route("API/SalesReports/GetSalesAllSupplier")]
		//[Authorize]
		public IEnumerable<ModelSalesReport> GetSalesAllSupplier(string strURIBeginDate, string strURIEndDate,
			string strURICNCode, string? varControlNo)
		{
			List<ModelSalesReport> ModelSalesReportMSSQL = new List<ModelSalesReport>();
            string SqlStatement = "SELECT SupplierName, StockNumber, StockDesc, IB, Piece, ";
            SqlStatement += "SUM(ConvertedQty) AS ConvertedQty, ";
            SqlStatement += "SUM(GrossAmt) AS GrossAmt, ";
            SqlStatement += "SUM(TotalDisct) AS TotalDisct ";
            SqlStatement += "FROM ViewSalesCICSRS ";
            SqlStatement += "WHERE TDate Between '" + strURIBeginDate + "' AND '" + strURIEndDate + "' ";
            SqlStatement += "AND CNCode = '" + strURICNCode + "' ";

            if (!string.IsNullOrWhiteSpace(varControlNo))
            {
                SqlStatement += "AND SupplierCode = '" + varControlNo + "' ";
            }

            SqlStatement += "GROUP BY SupplierName, StockNumber, StockDesc, IB, Piece ";
            SqlStatement += "ORDER BY SupplierName";

            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(SqlStatement, myconnection);


            using SqlDataReader myreader = mycommand.ExecuteReader();
            while (myreader.Read())
			{
				int intIB = int.Parse(myreader["IB"].ToString());
				int intPC = int.Parse(myreader["Piece"].ToString());

				int intConvertedQty = int.Parse(myreader["ConvertedQty"].ToString());
				ClsFrancisVarious1.ClsGetConvertedPieceBal(intConvertedQty, intIB, intPC);
				int intPCtoCSBal = int.Parse(ClsFrancisVarious1.plvarcsbal);
				int intPCtoIBBal = int.Parse(ClsFrancisVarious1.plvaribbal);
				int intPCtoPieceBal = int.Parse(ClsFrancisVarious1.plvarpiecebal);

				ModelSalesReport ModelSalesReport1 = new ModelSalesReport
				{
					SupplierName = myreader["SupplierName"].ToString(),
					StockNumber = myreader["StockNumber"].ToString(),
					StockDesc = myreader["StockDesc"].ToString(),
					PCtoCS = intPCtoCSBal,
					PCtoIB = intPCtoIBBal,
					PCtoPiece = intPCtoPieceBal,
					GrossAmt = double.Parse(myreader["GrossAmt"].ToString()),
					TotalDisct = double.Parse(myreader["TotalDisct"].ToString()),
				};
				ModelSalesReportMSSQL.Add(ModelSalesReport1);
			}
			myreader.Close();
			myconnection.Close();
			return ModelSalesReportMSSQL;
		}

		[HttpGet]
		[Route("API/SalesReports/GetSalesAllGADesc")]
		//[Authorize]
		public IEnumerable<ModelSalesReport> GetSalesAllGADesc(string strURIBeginDate, string strURIEndDate,
			string strURICNCode, string? varGACode)
		{
			List<ModelSalesReport> ModelSalesReportMSSQL = new List<ModelSalesReport>();
            string SqlStatement = "SELECT GADesc, StockNumber, StockDesc, IB, Piece, ";
            SqlStatement += "SUM(ConvertedQty) AS ConvertedQty, ";
            SqlStatement += "SUM(GrossAmt) AS GrossAmt, ";
            SqlStatement += "SUM(TotalDisct) AS TotalDisct ";
            SqlStatement += "FROM ViewSalesCICSRS ";
            SqlStatement += "WHERE TDate Between '" + strURIBeginDate + "' AND '" + strURIEndDate + "' ";
            SqlStatement += "AND CNCode = '" + strURICNCode + "' ";

            if (!string.IsNullOrWhiteSpace(varGACode))
            {
                SqlStatement += "AND GACode = '" + varGACode + "' ";
            }

            SqlStatement += "GROUP BY GADesc, StockNumber, StockDesc, IB, Piece ";
            SqlStatement += "ORDER BY GADesc";

            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(SqlStatement, myconnection);
			//mycommand.CommandTimeout = 900;
			myreader = mycommand.ExecuteReader();
			while (myreader.Read())
			{
				int intIB = int.Parse(myreader["IB"].ToString());
				int intPC = int.Parse(myreader["Piece"].ToString());

				int intConvertedQty = int.Parse(myreader["ConvertedQty"].ToString());
				ClsFrancisVarious1.ClsGetConvertedPieceBal(intConvertedQty, intIB, intPC);
				int intPCtoCSBal = int.Parse(ClsFrancisVarious1.plvarcsbal);
				int intPCtoIBBal = int.Parse(ClsFrancisVarious1.plvaribbal);
				int intPCtoPieceBal = int.Parse(ClsFrancisVarious1.plvarpiecebal);

				ModelSalesReport ModelSalesReport1 = new ModelSalesReport
				{
					GADesc = myreader["GADesc"].ToString(),
					StockNumber = myreader["StockNumber"].ToString(),
					StockDesc = myreader["StockDesc"].ToString(),
					PCtoCS = intPCtoCSBal,
					PCtoIB = intPCtoIBBal,
					PCtoPiece = intPCtoPieceBal,
					GrossAmt = double.Parse(myreader["GrossAmt"].ToString()),
					TotalDisct = double.Parse(myreader["TotalDisct"].ToString()),
				};
				ModelSalesReportMSSQL.Add(ModelSalesReport1);
			}
			myreader.Close();
			myconnection.Close();
			return ModelSalesReportMSSQL;
		}

		[HttpGet]
		[Route("API/SalesReports/GetSalesAllChannelDesc")]
		//[Authorize]
		public IEnumerable<ModelSalesReport> GetSalesAllChannelDesc(string strURIBeginDate, string strURIEndDate,
			string strURICNCode, string? varChannelCode)
		{
			List<ModelSalesReport> ModelSalesReportMSSQL = new List<ModelSalesReport>();
			string SqlStatement = "SELECT ChannelDesc, StockNumber, StockDesc, IB, Piece, SUM(ConvertedQty) AS ConvertedQty , SUM(GrossAmt) AS GrossAmt, SUM(TotalDisct) AS TotalDisct ";
            SqlStatement += "FROM ViewSalesCICSRS WHERE TDate Between '" + strURIBeginDate + "' AND '" + strURIEndDate + "' ";
            SqlStatement += "AND CNCode = '" + strURICNCode + "' ";

            if (!string.IsNullOrWhiteSpace(varChannelCode))
            {
                SqlStatement += "AND ChannelCode = '" + varChannelCode + "' ";
            }

            SqlStatement += "GROUP BY ChannelDesc, StockNumber, StockDesc, IB, Piece ";
            SqlStatement += "ORDER BY ChannelDesc";

            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(SqlStatement, myconnection);
			//mycommand.CommandTimeout = 900;
			myreader = mycommand.ExecuteReader();
			while (myreader.Read())
			{
				int intIB = int.Parse(myreader["IB"].ToString());
				int intPC = int.Parse(myreader["Piece"].ToString());

				int intConvertedQty = int.Parse(myreader["ConvertedQty"].ToString());
				ClsFrancisVarious1.ClsGetConvertedPieceBal(intConvertedQty, intIB, intPC);
				int intPCtoCSBal = int.Parse(ClsFrancisVarious1.plvarcsbal);
				int intPCtoIBBal = int.Parse(ClsFrancisVarious1.plvaribbal);
				int intPCtoPieceBal = int.Parse(ClsFrancisVarious1.plvarpiecebal);

				ModelSalesReport ModelSalesReport1 = new ModelSalesReport
				{
					ChannelDesc = myreader["ChannelDesc"].ToString(),
					StockNumber = myreader["StockNumber"].ToString(),
					StockDesc = myreader["StockDesc"].ToString(),
					PCtoCS = intPCtoCSBal,
					PCtoIB = intPCtoIBBal,
					PCtoPiece = intPCtoPieceBal,
					GrossAmt = double.Parse(myreader["GrossAmt"].ToString()),
					TotalDisct = double.Parse(myreader["TotalDisct"].ToString()),
				};
				ModelSalesReportMSSQL.Add(ModelSalesReport1);
			}
			myreader.Close();
			myconnection.Close();
			return ModelSalesReportMSSQL;
		}

		[HttpGet]
		[Route("API/SalesReports/GetSalesAllActSalesman")]
		//[Authorize]
		public IEnumerable<ModelSalesReport> GetSalesAllActSalesman(string strURIBeginDate, string strURIEndDate,
			string strURICNCode, string? varasmCode)
		{
			List<ModelSalesReport> ModelSalesReportMSSQL = new List<ModelSalesReport>();
			string SqlStatement = "SELECT ActSalesman,StockNumber, StockDesc, IB, Piece, SUM(ConvertedQty) AS ConvertedQty , SUM(GrossAmt) AS GrossAmt, SUM(TotalDisct) AS TotalDisct ";
            SqlStatement += "FROM ViewSalesCICSRS WHERE TDate Between '" + strURIBeginDate + "' AND '" + strURIEndDate + "' ";
            SqlStatement += "AND CNCode = '" + strURICNCode + "' ";

            if (!string.IsNullOrWhiteSpace(varasmCode))
            {
                SqlStatement += "AND ASMCode = '" + varasmCode + "' ";
            }

            SqlStatement += "GROUP BY ActSalesman, StockNumber, StockDesc, IB, Piece ";
            SqlStatement += "ORDER BY ActSalesman";

            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(SqlStatement, myconnection);
			//mycommand.CommandTimeout = 900;
			myreader = mycommand.ExecuteReader();
			while (myreader.Read())
			{
				int intIB = int.Parse(myreader["IB"].ToString());
				int intPC = int.Parse(myreader["Piece"].ToString());

				int intConvertedQty = int.Parse(myreader["ConvertedQty"].ToString());
				ClsFrancisVarious1.ClsGetConvertedPieceBal(intConvertedQty, intIB, intPC);
				int intPCtoCSBal = int.Parse(ClsFrancisVarious1.plvarcsbal);
				int intPCtoIBBal = int.Parse(ClsFrancisVarious1.plvaribbal);
				int intPCtoPieceBal = int.Parse(ClsFrancisVarious1.plvarpiecebal);

				ModelSalesReport ModelSalesReport1 = new ModelSalesReport
				{
					ActSalesman = myreader["ActSalesman"].ToString(),
					StockNumber = myreader["StockNumber"].ToString(),
					StockDesc = myreader["StockDesc"].ToString(),
					PCtoCS = intPCtoCSBal,
					PCtoIB = intPCtoIBBal,
					PCtoPiece = intPCtoPieceBal,
					GrossAmt = double.Parse(myreader["GrossAmt"].ToString()),
					TotalDisct = double.Parse(myreader["TotalDisct"].ToString()),
				};
				ModelSalesReportMSSQL.Add(ModelSalesReport1);
			}
			myreader.Close();
			myconnection.Close();
			return ModelSalesReportMSSQL;
		}
	}
}
