namespace TAMGLWebAPI.FldrModel
{

    public class ClsModelCustomer
    {
        public string? ControlNo { get; set; }
        public string? CustCode { get; set; }
		public string? CustName { get; set; }
        public string? SPCode { get; set; }
    }

    public class ClsModelWarehouse
    {
        public string? WHCode { get; set; }
        public string? WHDesc { get; set; }
        public string? CNCode { get; set; }
	}

	
	public class ClsModelSignatories
    {
        public string? SID { get; set; }
        public string? Name { get; set; }
        public string? Position { get; set; }
    }
    public class ClsModelProducts
    {
        public string? StockNumber { get; set; }
        public string? SupplierCode { get; set; }
        public string? MaintainingBal { get; set; }
        public string? ReorderPoint { get; set; }
        public string? VATAmt { get; set; }
        public string? StockCode { get; set; }
		public string? StockDesc { get; set; }
		public string? UMCS { get; set; }
		public string? UMIB { get; set; }
		public string? UMPC { get; set; }
        public int? IB {  get; set; }
        public int? Piece { get; set; }
        public bool? Active { get; set; }
        public string? CatCode { get; set; }
        public double? UCost { get; set; }
        public double? SPPC1 { get; set; }
		public double? SPPI1 { get; set; }
		public double? SPPP1 { get; set; }
		public double? SPPC2 { get; set; }
		public double? SPPI2 { get; set; }
		public double? SPPP2 { get; set; }
		public double? SPPC3 { get; set; }
		public double? SPPI3 { get; set; }
		public double? SPPP3 { get; set; }
		public double? SPPC4 { get; set; }
		public double? SPPI4 { get; set; }
		public double? SPPP4 { get; set; }
		public double? SPPC5 { get; set; }
		public double? SPPI5 { get; set; }
		public double? SPPP5 { get; set; }
	}

	public class ClsModelProductsPaged
	{
		public List<ClsModelProducts>? Items { get; set; }
		public int TotalCount { get; set; }
	}

    public class ClsModelProductsDetails
    {
        public int? plvarib { get; set; }
        public int? plvarpiece { get; set; }
        public double? plvarUCost { get; set; }
        public string? plsvarUMCS { get; set; }
        public string? plsvarUMIB { get; set; }
        public string? plsvarUMPC { get; set; }
        public double? plsvarVATAmt { get; set; }
        public double? plvarSPPC { get; set; }
        public double? plvarSPPP { get; set; }
        public double? plvarSPPI { get; set; }

        public List<ClsModelUM>? ClsModelUM { get; set; }

    }


    public class ClsModelUM
    {
        public string? um1 { get; set; }
        public string? um2 { get; set; }
    }

    public class ClsModelPA
    {
        public string? PA { get; set; }
        public string? AT { get; set; }
    }

    public class ClsModelSalesman
    {
        public string? SMCode { get; set; }
        public string? SMDesc { get; set; }
        
    }
   
    public class ClsModelCompany
    {
        public string? CompanyName { get; set; }
        public string? Address { get; set; }
        //public string? TIN { get; set;}
    }
    public class ModelUserStatus
    {
        public string? UserCode { get; set; }
        public bool? Active { get; set; }
    }
    public class ModelAging
    {
        public DateTime? MinDate { get; set; }
        public string? CustName { get; set; }
        public string? Refer { get; set; }
        public int? MaxTerm { get; set; }
        public double? Balance { get; set; }
        public int? ActDay { get; set; }
        public double? Current { get; set; }
        public double? First { get; set; }
        public double? Second { get; set; }
        public double? Third { get; set; }
        public double? Fourth { get; set; }
        public double? Over { get; set; }
        public string? Address { get; set; }
    }

    public class TotalCounts
    {
        public int? TotalProducts { get; set; }
        public int? TotalDelivery { get; set; }
        public decimal? TotalSales { get; set; }
    }

    public class RecentTransactions
    {
        public DateTime? TDate { get; set; }
        public string? Voucher { get; set; }
        public string? Reference { get; set; }
        public string? CustName { get; set; }
        public string? UserName { get; set; }
        public Decimal? CAmount { get; set; }
    }

    public class SalesDataPoint
    {
        public string Date { get; set; }  // The date (formatted based on filter)
        public decimal Sales { get; set; } // Total sales amount
    }

    public class ModelDefaultValue
    {
        public string? ChannelCode { get; set; }
        public string? GACode { get; set; }
        public string? SMCode { get; set; }
        public string? CollectCode { get; set; }
    }
}
