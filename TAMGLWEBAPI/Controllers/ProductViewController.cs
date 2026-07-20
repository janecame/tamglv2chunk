using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace TAMGLWebAPI.Controllers
{
	[ApiController]
	public class ProductViewController : ControllerBase
	{
		SqlConnection myconnection;
		SqlCommand mycommand;
		SqlDataReader myreader;

		string strAppliedUCost, strAppliedSellingPrice, strAppliedVATAmt, strUCCS, strAppliedAvailableBalance;
		int varintIB, varintPC;

		//[HttpGet]
		//[Route("API/WebAPI/GetIndProductsEncode")]
		////[Authorize]
		//public List<ModelIndProductDetails> GetProductsDetails(string strURIStockNumber, string strURISPO, string strURIUM, string strURICostMethod, string strURIWHCode, string strURICNCode)
		//{

		//	List<ModelIndProductDetails> ModelIndProductDetailsMSSQL = new List<ModelIndProductDetails>();
		//	myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//	myconnection.Open();

		//	mycommand = new SqlCommand($"Select *  FROM tblStocks WHERE StockNumber=@_StockNumber", myconnection);
		//	mycommand.Parameters.AddWithValue("_StockNumber", strURIStockNumber);
		//	myreader = mycommand.ExecuteReader();
		//	myreader.Read(); 
		//	varintIB = int.Parse(myreader["IB"].ToString());
		//	varintPC = int.Parse(myreader["Piece"].ToString());
		//	strUCCS = double.Parse(myreader["UCost"].ToString()).ToString("N2");
		//	strAppliedVATAmt = double.Parse(myreader["VATAmt"].ToString()).ToString("N2");

		//	if (varintIB == 0)
		//	{
		//		if (strURIUM == "CS")
		//		{
		//			strAppliedUCost = double.Parse(myreader["UCost"].ToString()).ToString("N2");
		//		}
		//		else if (strURIUM == "PC")
		//		{
		//			strAppliedUCost = (double.Parse(strUCCS) / varintPC).ToString("N2");
		//		}

		//	}
		//	else
		//	{
		//		if (strURIUM == "CS")
		//		{
		//			strAppliedUCost = double.Parse(myreader["UCost"].ToString()).ToString("N2");
		//		}
		//		else if (strURIUM == "IB")
		//		{
		//			strAppliedUCost = (double.Parse(strUCCS) / varintIB).ToString("N2");
		//		}
		//		else if (strURIUM == "PC")
		//		{
		//			strAppliedUCost = ((double.Parse(strUCCS) / varintIB) / varintPC).ToString("N2");
		//		}
		//	}
		//	if (strURISPO == "01")
		//	{
		//		if (strURIUM == "CS")
		//		{
		//			strAppliedSellingPrice = myreader["SPPC1"].ToString();
		//		}
		//		else if (strURIUM == "IB")
		//		{
		//			strAppliedSellingPrice = myreader["SPPI1"].ToString();
		//		}
		//		else if (strURIUM == "PC")
		//		{
		//			strAppliedSellingPrice = myreader["SPPP1"].ToString();
		//		}
		//	}
		//	else if (strURISPO == "02")
		//	{
		//		if (strURIUM == "CS")
		//		{
		//			strAppliedSellingPrice = myreader["SPPC2"].ToString();
		//		}
		//		else if (strURIUM == "IB")
		//		{
		//			strAppliedSellingPrice = myreader["SPPI2"].ToString();
		//		}
		//		else if (strURIUM == "PC")
		//		{
		//			strAppliedSellingPrice = myreader["SPPP2"].ToString();
		//		}
		//	}
		//	else if (strURISPO == "03")
		//	{
		//		if (strURIUM == "CS")
		//		{
		//			strAppliedSellingPrice = myreader["SPPC3"].ToString();
		//		}
		//		else if (strURIUM == "IB")
		//		{
		//			strAppliedSellingPrice = myreader["SPPI3"].ToString();
		//		}
		//		else if (strURIUM == "PC")
		//		{
		//			strAppliedSellingPrice = myreader["SPPP3"].ToString();
		//		}
		//	}
		//	else if (strURISPO == "04")
		//	{
		//		if (strURIUM == "CS")
		//		{
		//			strAppliedSellingPrice = myreader["SPPC4"].ToString();
		//		}
		//		else if (strURIUM == "IB")
		//		{
		//			strAppliedSellingPrice = myreader["SPPI4"].ToString();
		//		}
		//		else if (strURIUM == "PC")
		//		{
		//			strAppliedSellingPrice = myreader["SPPP4"].ToString();
		//		}
		//	}
		//	else if (strURISPO == "05")
		//	{
		//		if (strURIUM == "CS")
		//		{
		//			strAppliedSellingPrice = myreader["SPPC5"].ToString();
		//		}
		//		else if (strURIUM == "IB")
		//		{
		//			strAppliedSellingPrice = myreader["SPPI5"].ToString();
		//		}
		//		else if (strURIUM == "PC")
		//		{
		//			strAppliedSellingPrice = myreader["SPPP5"].ToString();
		//		}
		//	}
		//	else
		//	{
		//		if (strURIUM == "CS")
		//		{
		//			strAppliedSellingPrice = myreader["SPPC1"].ToString();
		//		}
		//		else if (strURIUM == "IB")
		//		{
		//			strAppliedSellingPrice = myreader["SPPI1"].ToString();
		//		}
		//		else if (strURIUM == "PC")
		//		{
		//			strAppliedSellingPrice = myreader["SPPP1"].ToString();
		//		}
		//	}
		//	strAppliedAvailableBalance = new ClsFrancisVarious().ClsGetAvailSaleBal(strURIStockNumber, strURIWHCode, strURICNCode);
		//	ClsFrancisVarious ClsFrancisVarious1 = new ClsFrancisVarious();
		//	ClsFrancisVarious1.ClsGetConvertedPieceBal(int.Parse(strAppliedAvailableBalance), varintIB, varintPC);

		//	ModelIndProductDetails ModelIndProductDetails1 = new ModelIndProductDetails
		//	{
		//		AppliedCost = strAppliedUCost,
		//		AppliedSellingPrice = strAppliedSellingPrice,
		//		AppliedVATAmt = strAppliedVATAmt,
		//		AppliedAvailableBalance = strAppliedAvailableBalance,
		//		AppliedConvertCSBalance = ClsFrancisVarious1.plvarcsbal,
		//		AppliedConvertIBBalance = ClsFrancisVarious1.plvaribbal,
		//		AppliedConvertPCBAlance = ClsFrancisVarious1.plvarpiecebal,
		//	};
		//	ModelIndProductDetailsMSSQL.Add(ModelIndProductDetails1);
		//	myreader.Close();
		//	myconnection.Close();
		//	return ModelIndProductDetailsMSSQL;
		//}

		[HttpGet]
		[Route("API/WebAPI/GetIndProductsEncode")]
		//[Authorize]
		public async Task<ModelIndProductDetails> GetProductsDetailsAsync(
	string strURIStockNumber,
	string strURISPO,
	string strURIUM,
	string strURICostMethod,
	string strURIWHCode,
	string strURICNCode)
		{
			
			ModelIndProductDetails result = new ModelIndProductDetails();
			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			await connection.OpenAsync();

			using var command = new SqlCommand("SELECT * FROM tblStocks WHERE StockNumber = @StockNumber AND CNCode=@CNCode", connection);
			command.Parameters.Add("@StockNumber", SqlDbType.VarChar, 50).Value = strURIStockNumber;
			command.Parameters.Add("@CNCode", SqlDbType.VarChar, 50).Value = strURICNCode;

			using var reader = await command.ExecuteReaderAsync();
			if (!reader.Read()) return result;

			int ib = Convert.ToInt32(reader["IB"]);
			int pc = Convert.ToInt32(reader["Piece"]);
			double uCost = Convert.ToDouble(reader["UCost"]);
			string appliedVATAmt = Convert.ToDouble(reader["VATAmt"]).ToString("N2");

			string appliedUCost = strURIUM switch
			{
				"CS" => uCost.ToString("N2"),
				"PC" when ib == 0 => (uCost / pc).ToString("N2"),
				"PC" when ib != 0 => ((uCost / ib) / pc).ToString("N2"),
				"IB" => (uCost / ib).ToString("N2"),
				_ => uCost.ToString("N2")

			};

			string appliedSellingPrice = GetSellingPrice(reader, strURISPO, strURIUM);

			string appliedAvailableBalance = await new ClsFrancisVarious().ClsGetAvailSaleBalAsync(strURIStockNumber, strURIWHCode, strURICNCode);
			var converter = new ClsFrancisVarious();
			converter.ClsGetConvertedPieceBal(int.Parse(appliedAvailableBalance), ib, pc);

			result = new ModelIndProductDetails
			{
				AppliedCost = Convert.ToDouble(appliedUCost),
				AppliedSellingPrice = Convert.ToDouble(appliedSellingPrice),
				AppliedVATAmt = Convert.ToDouble(appliedVATAmt),
				AppliedAvailableBalance = Convert.ToInt32(appliedAvailableBalance),
				AppliedConvertCSBalance = Convert.ToInt32(converter.plvarcsbal),
				AppliedConvertIBBalance = Convert.ToInt32(converter.plvaribbal),
				AppliedConvertPCBAlance = Convert.ToInt32(converter.plvarpiecebal)
			};
			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/GetIndProductsEncodeCostUP")]
		//[Authorize]
		public async Task<ModelIndProductDetails> GetProductsDetailsCostUPAsync(
	string strURIStockNumber,
	string strURISPO,
	string strURIUM,
	string strURICostMethod,
	string strURIWHCode,
	string strURICNCode)
		{
			ModelIndProductDetails result = new ModelIndProductDetails();

			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			await connection.OpenAsync();

			using var command = new SqlCommand("SELECT * FROM tblStocks WHERE StockNumber = @StockNumber AND CNCode=@CNCode", connection);
			command.Parameters.Add("@StockNumber", SqlDbType.VarChar, 50).Value = strURIStockNumber;
			command.Parameters.Add("@CNCode", SqlDbType.VarChar, 50).Value = strURICNCode;

			using var reader = await command.ExecuteReaderAsync();
			if (!reader.Read()) return result;

			int ib = Convert.ToInt32(reader["IB"]);
			int pc = Convert.ToInt32(reader["Piece"]);
			double uCost = Convert.ToDouble(reader["UCost"]);

			string appliedUCost = strURIUM switch
			{
				"CS" => uCost.ToString("N2"),
				"PC" when ib == 0 => (uCost / pc).ToString("N2"),
				"PC" when ib != 0 => ((uCost / ib) / pc).ToString("N2"),
				"IB" => (uCost / ib).ToString("N2"),
				_ => uCost.ToString("N2")
			};

			string appliedSellingPrice = GetSellingPrice(reader, strURISPO, strURIUM);

			result = new ModelIndProductDetails
			{
				AppliedCost = Convert.ToDouble(appliedUCost),
				AppliedSellingPrice = Convert.ToDouble(appliedSellingPrice),
			};

			return result;
		}

		private static string GetSellingPrice(SqlDataReader reader, string spo, string um)
		{
			var priceMap = new Dictionary<string, string>
			{
				["01_CS"] = "SPPC1",
				["01_IB"] = "SPPI1",
				["01_PC"] = "SPPP1",
				["02_CS"] = "SPPC2",
				["02_IB"] = "SPPI2",
				["02_PC"] = "SPPP2",
				["03_CS"] = "SPPC3",
				["03_IB"] = "SPPI3",
				["03_PC"] = "SPPP3",
				["04_CS"] = "SPPC4",
				["04_IB"] = "SPPI4",
				["04_PC"] = "SPPP4",
				["05_CS"] = "SPPC5",
				["05_IB"] = "SPPI5",
				["05_PC"] = "SPPP5"
			};

			string key = $"{spo}_{um}";
			string column = priceMap.ContainsKey(key) ? priceMap[key] : $"SPP{um}1";
			return reader[column].ToString();
		}

		[HttpGet]
		[Route("API/WebAPI/GetIndProductsEncodeCostOnly")]
		//[Authorize]
		public async Task<ModelIndProductDetails> GetProductsDetailsCostOnlyAsync(
	string strURIStockNumber,
	string strURIUM,
	string strURICostMethod,
	string strURICNCode)
		{
			ModelIndProductDetails result = new ModelIndProductDetails();

			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			await connection.OpenAsync();

			using var command = new SqlCommand("SELECT * FROM tblStocks WHERE StockNumber = @StockNumber AND CNCode=@CNCode", connection);
			command.Parameters.Add("@StockNumber", SqlDbType.VarChar, 50).Value = strURIStockNumber;
			command.Parameters.Add("@CNCode", SqlDbType.VarChar, 50).Value = strURICNCode;

			using var reader = await command.ExecuteReaderAsync();
			if (!reader.Read()) return result;

			int ib = Convert.ToInt32(reader["IB"]);
			int pc = Convert.ToInt32(reader["Piece"]);
			double uCost = Convert.ToDouble(reader["UCost"]);
			double VATAmt = Convert.ToDouble(reader["VATAmt"]);

			string appliedUCost = strURIUM switch
			{
				"CS" => uCost.ToString("N2"),
				"PC" when ib == 0 => (uCost / pc).ToString("N2"),
				"PC" when ib != 0 => ((uCost / ib) / pc).ToString("N2"),
				"IB" => (uCost / ib).ToString("N2"),
				_ => uCost.ToString("N2")
			};

			string appliedVATAmt = strURIUM switch
			{
				"CS" => VATAmt.ToString("N2"),
				"PC" when ib == 0 => (VATAmt / pc).ToString("N2"),
				"PC" when ib != 0 => ((VATAmt / ib) / pc).ToString("N2"),
				"IB" => (VATAmt / ib).ToString("N2"),
				_ => VATAmt.ToString("N2")
			};

			result = new ModelIndProductDetails
			{
				AppliedCost = Convert.ToDouble(appliedUCost),
				AppliedVATAmt = Convert.ToDouble(appliedVATAmt),
				
			};

			return result;
		}

		[HttpGet]
		[Route("API/WebAPI/QtyConverttoPiece")]
		public async Task<string> GetQtyConverttoPiece(string strURIUM, int intURIQty, int intURIIB, int intURIPiece)
		{
			return new ClsFrancisVarious().ClsConvertToPieceQty(strURIUM, intURIQty, intURIIB, intURIPiece);
		}
	}
}
