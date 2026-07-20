namespace TAMGLWebAPI.FldrModel
{
	/*public class ModeltblGrouping
	{
		public string? GroupingCode { get; set; }
		public string? GroupingDesc { get; set; }
	}

	public class ModeltblFSFirstCaption
	{
		public string? FCCode { get; set; }
		public string? FCDesc { get; set; }
	}

	public class ModeltblFSSecondCaption
	{
		public string? SecondCaptioSCCode { get; set; }
		public string? SecondCaptioDescription { get; set; }
	}

	public class ModeltblClassificationUsage
	{
		public string? UsageCode { get; set; }
		public string? UsageDesc { get; set; }
	}

	public class Modeltbltitleacct
	{
		public string? AcctNo { get; set; }
		public string? TitleAcct { get; set; }
	}*/


	public class MdlMainAcct
	{
	    public string AcctNo { get; set; }
	    public string TitleAcct { get; set; }
	    public string FSClass { get; set; }
	    public string FCCode { get; set; }
	    public string SCCode { get; set; }
	    public string NormalBal { get; set; }
	    public string UsageCode { get; set; }
	}

	public class MdlPA
	{
	    public string PA { get; set; }
	    public string AcctNo { get; set; }
	    public string D1Code { get; set; }
	    public string D1Desc { get; set; }
	    public string D2Code { get; set; }
	    public string D2Desc { get; set; }
	    public string TitleAcct { get; set; }
	}

	public class ModelViewTrialBal
	{
	    public string? TDate { get; set; }
	    public string? AcctNo { get; set; }
	    public string? TitleAcct { get; set; }
	    public string? Debit { get; set; }
	    public string? Credit { get; set; }
	    public string? CNCode { get; set; }
	    public string? Void { get; set; }
	    public string? NormalBal { get; set; }
	    public string? FCCode { get; set; }
	}

	public class AcctTitle
	{
		public string? AcctNo { get; set; }
		public string? TitleAcct { get; set; }
		public string? FSClass { get; set; }
		public string? FCCode { get; set; }
		public string? SCCode { get; set; }
		public string? NormalBal { get; set; }
		public string? UsageCode { get; set; }
		public string? SearchKey { get; set; }
	}

	public class FSList
	{
		public string Code { get; set; }
		public string Description { get; set; }

	}
	public class FCList
	{
		public string FCCode { get; set; }
		public string FCDesc { get; set; }
	}

	public class SCList
	{
		public string SCCode { get; set; }
		public string Description { get; set; }
	}
	public class NormalBal
	{
		public string Code { get; set; }
		public string Description { get; set; }
	}
	public class ViewUsageCode
	{
		public string UsageCode { get; set; }
		public string UsageDesc { get; set; }
	}

	public class DepartmentModel
    {
        public string? D1Code { get; set; }
        public string? D1Desc { get; set; }
    }

    
    public class DepartmentModel2
    {
        public string? D2Code { get; set; }
        public string? D2Desc { get; set; }
    }

    public class PostingAccount
    {
        public string? D2Desc { get; set; }
        public string? D1Desc { get; set; }
        public string? PA { get; set; }
        public string? AT { get; set; }
        public string? D1Code { get; set; }
        public string? D2Code { get; set; }
        public string? AcctNo { get; set; }
        public int? Rownum { get; set; }
        public string? CurrentPa { get; set; }

    }


    public class PostingAccountUpdate
    {
        public string? currentPa { get; set; }
        public string? department2Code { get; set; }
        public string? departmentCode { get; set; }
        public string? accountNo { get; set; }

    }

	public class Department1
	{
		public string D1Code { get; set; }
		public string D1Desc { get; set; }
	}
	public class Department2
	{
		public string D2Code { get; set; }
		public string D2Desc { get; set; }
	}

    public class AccountTitle
	{
	    public string? AccountNo { get; set; }
	    public string? AcctTitle { get; set; }
	}





    public class ClsModelCustomerInfo1
    {
        public string? name { get; set; }
        public string? contactNo { get; set; }
        public string? address { get; set; }
        public string? channelCode { get; set; }
        public string? gaCode { get; set; }
        //public string? smCode { get; set; }
        public string? term { get; set; }
        public string? creditLimit { get; set; }
        public string? contactPerson { get; set; }
        public string? tin { get; set; }
        public string? spCode { get; set; }
        //public string? collectCode { get; set; }
        public string? custCode { get; set; }
        public string? controlNo { get; set; }
        public string? cnCode { get; set; }
        public string? nType { get; set; }
        //public List<ClsModelCustomerSalesman>? SubModelCustomerSalesMan { get; set; }

    }
    public class ClsModelCustomerInfo
    {
	    public string? name { get; set; }
	    public string? contactNo { get; set; }
	    public string? address { get; set; }
	    public string? channelCode { get; set; }
	    public string? gaCode { get; set; }
	    //public string? smCode { get; set; }
	    public string? term { get; set; }
	    public string? creditLimit { get; set; }
	    public string? contactPerson { get; set; }
	    public string? tin { get; set; }
	    public string? spCode { get; set; }
	    //public string? collectCode { get; set; }
	    public string? custCode { get; set; }
	    public string? controlNo { get; set; }
	    public string? cnCode { get; set; }
	    public string? nType { get; set; }
		public List<ClsModelCustomerSalesman>? SubModelCustomerSalesMan { get; set; }
		public List<ClsModelCustomerCollector>? SubModelCustomerCollector { get; set; }

	}

	public class ClsModelCustomerSalesman
	{
		public string ControlNo { get; set; }
		public int RowNum { get; set; }
		public string? SMCode { get; set; }
	}

    public class ClsModelCustomerCollector
    {
        public string ControlNo { get; set; }
        public int RowNum { get; set; }
        public string? CollectCode { get; set; }
    }

    public class CLsModelDeliveredChargeInvoice
	{
		public string? IC { get; set; }
		public string? DocNum { get; set; }
		public DateTime? TDate { get; set; }
		public DateTime? VDate { get; set; }
		public string? Name { get; set; }
		public int? Term { get; set; }
		public double? CAmount { get; set; }
		public string? Reference { get; set; }
	}

    // Supplier

    public class ClsModelSupplierInfo
    {
        public string? name { get; set; }
        public string? contactNo { get; set; }
        public string? address { get; set; }
      
        public string? term { get; set; }
       
        public string? contactPerson { get; set; }
        public string? tin { get; set; }
        public string? custCode { get; set; }
        public string? controlNo { get; set; }
        public string? cnCode { get; set; }
        public string? nType { get; set; }

    }


    public class ClsModelGetCustomerInfo
    {
        public ClsModelGetCustomerInfo()
        {
            SubModelCustomerSalesMan = new List<ClsModelGetCustomerSalesman>();
			SubModelCustomerCollector = new List<ClsModelGetCustomerCollector>();
        }

        public string? name { get; set; }
        public string? contactNo { get; set; }
        public string? address { get; set; }
        public string? channelCode { get; set; }
        public string? gaCode { get; set; }
        public string? smCode { get; set; }
        public string? term { get; set; }
        public decimal? creditLimit { get; set; }
        public string? contactPerson { get; set; }
        public string? tin { get; set; }
        public string? spCode { get; set; }
        public string? collectCode { get; set; }
        public string? custCode { get; set; }
        public string? controlNo { get; set; }
        public string? cnCode { get; set; }
        public string? nType { get; set; }

        public List<ClsModelGetCustomerSalesman>? SubModelCustomerSalesMan { get; set; }
        public List<ClsModelGetCustomerCollector>? SubModelCustomerCollector { get; set; }
    }


    public class ClsModelGetCustomerSalesman
    {
        public string ControlNo { get; set; }
        public int RowNum { get; set; }
        public string? SMCode { get; set; }
    }

    public class ClsModelGetCustomerCollector
    {
        public string ControlNo { get; set; }
        public int RowNum { get; set; }
        public string? CollectCode { get; set; }
    }

    public class ClsModelSellingPriceOption
    {
        public string? SPCode { get; set; }
        public string? SPDesc { get; set; }
        
    }

    public class ClsModelSupplier
    {
        public string? supplierCode { get; set; }
        public string? supplierName { get; set; }
        
    }


    //public class ClsModelProduct
    //{
    //    public string? productNo { get; set; }
    //    public string? productDesc { get; set; }
        
    //}


    public class ModelProductInfo
	{
		public string? StockNumber { get; set; } 
		public string? StockCode { get; set; }
		public string? StockDesc { get; set; }
		public string? CatCode { get; set; }
		public string? SupplierCode { get; set; }
		public double? UCost { get; set; }
		public int? ReorderPoint {  get; set; }
		public int? MaintainingBal {  get; set; }
		public double? VATAmt { get; set; }
		public int? IB {  get; set; }
		public int? Piece { get; set; }
		public string? UMCS { get; set; }
		public string? UMIB { get; set; }
		public string? UMPC { get; set; }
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
		public string? CNCode { get; set; }
	}

	//public class ClsModelInvetorySummary
	//{
	//    public string? productNo { get; set; } 
	//    public string? productDesc { get; set; }
	//    public decimal? balance { get; set; } 
	//    public decimal? currentCost { get; set; } 

	//}
	public class StockCardReportParams
	{
	    public DateTime beginDate { get; set; }
	    public DateTime endDate { get; set; }
	    public string stockNumber { get; set; }
	    public string whCode { get; set; }
	    public string cnCode { get; set; }
	}
	public class StockCardReportModel
	{
	    public DateTime TDate { get; set; }
	    public string CSeries { get; set; }
	    public string Reference { get; set; }
	    public string CustName { get; set; }
	    public int? PIn { get; set; }
	    public int? POut { get; set; }
	    public decimal? QtyBal { get; set; }
	    public decimal? TotalCost { get; set; }
	}

	/// Check Voucher Model ////

	public class tblMain1Model
	{
		public string? IC { get; set; }
		public string? DocNum { get; set; }
		public string? Voucher { get; set; }
		public string? UserCode { get; set; }
		public DateTime? TDate { get; set; }
		public string? Reference { get; set; }
		public string? Remarks { get; set; }
		public string? ControlNo { get; set; }
		public int? Term { get; set; }
		public string? CheckNo { get; set; }
		public double? CAmount { get; set; }
		public DateTime	? DE { get; set; }
		public string? CNCode { get; set; }
		public bool? Void { get; set; }
		public string? ASMCode { get; set; }
		public string? CollectCode { get; set; }
		public bool? CreditSales { get; set; }
		public bool? CheckPayment { get; set; }
		public string? SONumber { get; set; }
		public string? PONumber { get; set; }
		public List<tblMain3Model> MdlSubtblMain3 {get; set;}

	}

	public class tblMain3Model
	{
		public string? IC { get; set; }
		public string? Refer { get; set; }
		public double? Debit { get; set; }
		public double? Credit { get; set; }
		public string? PA { get; set; }
		public bool? Reconciled { get; set; }
		public bool? SIT { get; set; }
		public int? RowNum { get; set; }
		public string? ActRemarks { get; set; }
		public string? STCode { get; set; }

	}

	public class tblMain2Model
	{
		public string? IC { get; set; }
		public string? StockNumber { get; set; }
		public int? PIn { get; set; }
		public int? POut { get; set; }
		public double? UP { get; set; }
		public double? Cost { get; set; }
		public double? VAT { get; set; }
		public double? ActDisct { get; set; }
		public double? PDisct { get; set; }
		public string? WHCosde { get; set; }
		public int? RowNum { get; set; }
		public int? OrderQTY { get; set; }
		public double? D1 { get; set; }
		public double? D2 { get; set; }
		public double? D3 { get; set; }
	}

	public class tblMain4Model
	{
		public string? IC { get; set; }
		public string? DocNum { get; set; }
		public string? Voucher { get; set; }
		public string? UserCode { get; set; }
		public DateTime? TDate { get; set; }
		public string? Reference { get; set; }
		public string? Remarks { get; set; }
		public string? WHCode { get; set; }
		public DateTime? DE { get; set; }
		public string? CNCode { get; set; }
		public bool? Voide { get; set; }

	}

	public class MdlUpdateDCI
	{
		public string? IC { get; set; }
		public DateTime? VDate { get; set; }
	}

	public class MdlCollectorList
	{
		public string? CollectCode { get; set; }
		public string? CollectName { get; set; }
		
	}

}

