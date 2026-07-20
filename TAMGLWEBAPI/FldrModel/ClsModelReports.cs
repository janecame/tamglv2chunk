namespace TAMGLWebAPI.FldrModel
{
	public class ModelInventorySummary
	{
		public string StockNumber { get; set; }
		public string StockDesc { get; set; }
		public int ConvertedQty { get; set; }
		public string ConvertCSBalance { get; set; }
		public string ConvertIBBalance { get; set; }
		public string ConvertPCBalance { get; set; }
		public double TotalCost { get; set; }
		
	}

    public class ModelCategorizedInventorySummary
    {
        public string StockNumber { get; set; }
        public string StockDesc { get; set; }
        public int ConvertedQty { get; set; }
        public string ConvertCSBalance { get; set; }
        public string ConvertIBBalance { get; set; }
        public string ConvertPCBalance { get; set; }
        public double TotalCost { get; set; }
		public string CatCode { get; set; }
		public double UCost { get; set; }
    }

    public class ModelStockCard
	{
		public DateTime? TDate { get; set; }
		public string? CSeries { get; set; }
		public string? Reference { get; set; }
		public string? NameDesc { get; set; }
		public int? ConvertedQtyIn { get; set; }
		public int? ConvertedQtyOut { get; set; }
		public int? ConvertedQty { get; set; }
		public int? PCtoCSPIn { get; set; }
		public int? PCtoIBPIn { get; set; }
		public int? PCtoPiecePIn { get; set; }
		public int? PCtoCSPOut { get; set; }
		public int? PCtoIBPOut { get; set; }
		public int? PCtoPiecePOut { get; set; }
		public int? PCtoCSBal { get; set; }
		public int? PCtoIBBal { get; set; }
		public int? PCtoPieceBal { get; set; }
		public double? TotalCost { get; set; }
	public double? UnitCost { get; set; }
		
	}

	public class ModelSalesReport
	{
		public string StockNumber { get; set; }
		public string? StockDesc { get; set; }
		public int? ConvertedQty { get; set; }
		public double? GrossAmt { get; set; }
		public double? TotalDisct { get; set; }
		public double? TotalCost { get; set; }
		public string? CustName { get; set; }
		public string? ActSalesman { get; set; }
		public string? SupplierName { get; set; }
		public string? ChannelDesc { get; set; }
		public string? GADesc { get; set; }
		public int? PCtoCS { get; set; }
		public int? PCtoIB { get; set; }
		public int? PCtoPiece { get; set; }
	}

	public class MdlCollection
	{
		public DateTime TDate { get; set; }
		public string DocNum { get; set; }
		public string CustName { get; set; }
		public string CollectorName { get; set; }
		public string Reference { get; set; }
		public string MopDesc { get; set; }
		public double Amt { set; get; }
		public DateTime VDate { get; set; }
	}

	public class MdlCollectionTarget 
	{ 
	  public string? CustName { get; set; }
	  public DateTime MinTDate { get; set; }
	  public string? Refer { get; set; }
	  public double? BalanceAmt { get; set; }
	  public DateTime? DueDate { get; set; }
	  public int? MaxTerm { get; set; }
	}

	public class ModelCollectionTargetSalesman
	{
		public string SalesmanName { get; set; }
		public decimal TargetAmt { get; set; }

	}
	public class ModelViewListOfPendingPO
	{
		public string? IC { get; set; }
		public string DocNum { get; set; }
		public DateTime TDate { get; set; }
		public string CustName { get; set; }
		public int Term { get; set; }
	}

	public class ModelSuggestedOrder
	{
		public string StockNumber { get; set; }
		public string StockDesc { get; set; }
		public int FldLeadTime { get; set; }
		public int AveSalesQty { get; set; }
		public int InvBal { get; set; }
		public int LeadTimeDemand { get; set; }
		public int SuggestedOrderQty { get; set; }
		public double UCost { get; set; }
	}
}
