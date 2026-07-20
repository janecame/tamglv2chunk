using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TAMGLWebAPI.FldrModel
{
	public class ClsModelsCustomer
	{
		public string ControlNo { get; set; }
		public string CustName { get; set; }
		public int Term { get; set; }
		public string SPCode { get; set; }
	}

	public class ClsModelsCurrentSalesman
	{

		public string SMCode { get; set; }
		public string SMDesc { get; set; }
		public string WHCode { get; set; }
		public string CNCode { get; set; }
	}

	public class ClsModelsStocks
	{
		public string StockNumber { get; set; }
		public string StockDesc { get; set; }
		public int IB { get; set; }
		public int Piece { get; set; }
		public double UCost { get; set; }
		public string UMCS { get; set; }
		public string UMIB { get; set; }
		public string UMPC { get; set; }
		public double SPPC1 { get; set; }
		public double SPPI1 { get; set; }
		public double SPPP1 { get; set; }
		public double SPPC2 { get; set; }
		public double SPPI2 { get; set; }
		public double SPPP2 { get; set; }
		public double SPPC3 { get; set; }
		public double SPPI3 { get; set; }
		public double SPPP3 { get; set; }
		public double SPPC4 { get; set; }
		public double SPPI4 { get; set; }
		public double SPPP4 { get; set; }
		public double SPPC5 { get; set; }
		public double SPPI5 { get; set; }
		public double SPPP5 { get; set; }
		public double SPPC6 { get; set; }
		public double SPPI6 { get; set; }
		public double SPPP6 { get; set; }
		public double SPPC7 { get; set; }
		public double SPPI7 { get; set; }
		public double SPPP7 { get; set; }
		public double SPPC8 { get; set; }
		public double SPPI8 { get; set; }
		public double SPPP8 { get; set; }
		public double SPPC9 { get; set; }
		public double SPPI9 { get; set; }
		public double SPPP9 { get; set; }
		public double SPPC10 { get; set; }
		public double SPPI10 { get; set; }
		public double SPPP10 { get; set; }
		public bool Vatable { get; set; }
	}
	public class ClsModelsStocksCS
	{
		public string StockNumber { get; set; }
		public string StockDesc { get; set; }
		public int IB { get; set; }
		public int Piece { get; set; }
		public int ConvertedQty { get; set; }
		public string UMCS { get; set; }
		public string UMIB { get; set; }
		public string UMPC { get; set; }
		public double UCost { get; set; }
		public double SPPC1 { get; set; }
		public double SPPI1 { get; set; }
		public double SPPP1 { get; set; }
		public double SPPC2 { get; set; }
		public double SPPI2 { get; set; }
		public double SPPP2 { get; set; }
		public double SPPC3 { get; set; }
		public double SPPI3 { get; set; }
		public double SPPP3 { get; set; }
		public double SPPC4 { get; set; }
		public double SPPI4 { get; set; }
		public double SPPP4 { get; set; }
		public double SPPC5 { get; set; }
		public double SPPI5 { get; set; }
		public double SPPP5 { get; set; }
		public double SPPC6 { get; set; }
		public double SPPI6 { get; set; }
		public double SPPP6 { get; set; }
		public double SPPC7 { get; set; }
		public double SPPI7 { get; set; }
		public double SPPP7 { get; set; }
		public double SPPC8 { get; set; }
		public double SPPI8 { get; set; }
		public double SPPP8 { get; set; }
		public double SPPC9 { get; set; }
		public double SPPI9 { get; set; }
		public double SPPP9 { get; set; }
		public double SPPC10 { get; set; }
		public double SPPI10 { get; set; }
		public double SPPP10 { get; set; }
		public bool Vatable { get; set; }
	}

	public class ClsModelStocksCSBalance
	{
		public string StockNumber { get; set; }
		public int IB { get; set; }
		public int Piece { get; set; }
		public int ConvertedQty { get; set; }
	}

	public class ViewtblWarehouse
	{
		public string WHCode { get; set; }
		public string WHDesc { get; set; }
	}

	public class ClstblPricingSetup
	{
		public string PKCode { get; set; }
		public string ControlNo { get; set; }
		public string StockNumber { get; set; }
		public string StockDesc { get; set; }
		public double CSPrice { get; set; }
		public double IBPrice { get; set; }
		public double PCPrice { get; set; }
		public double D1 { get; set; }
		public double D2 { get; set; }
		public double D3 { get; set; }
		public int IB { get; set; }
		public int Piece { get; set; }
		public bool VAT { get; set; }

	}
}