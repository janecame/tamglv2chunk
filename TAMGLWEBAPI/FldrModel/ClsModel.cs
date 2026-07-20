using System.Data.SqlTypes;

namespace TAMGLWebAPI.FldrModel
{
    public class SaveResponse
    {
        public string Response { get; set; }
        public string DocNum { get; set; }
    }

    public class ClsModelTblMain1
    {
        public string? IC { get; set; }
        public string? DocNum { get; set; }
        public string? Voucher { get; set; }
        public string? UserCode { get; set; }
        public DateTime? TDate { get; set; }

        public DateTime? VDate { get; set; }
        public string? Reference { get; set; }
        public string? ControlNo { get; set; }
        public int? Term { get; set; }
        public string? CheckNo { get; set; }
        public double? CAmount { get; set; }
        public string? Remarks { get; set; }
        public string? ASMCode { get; set; }
        public string? CollectCode { get; set; }
        public DateTime? DE { get; set; }
        public bool? CreditSales { get; set; }
        public bool? CheckPayment { get; set; }
        public string? SONumber { get; set; }
        public string? CNCode { get; set; }
        public string? PONumber { get; set; }
        public string? MopCode { get; set; }
        public string? WHCode { get; set; }
        public bool? Void { get; set; }
        //public string? PSID { get; set; }
        //public string? CSID { get; set; }
        //public string? ASID { get; set; }
        //public string? HeadingCode { get; set; }

        public List<ClsModelTblMain2>? ModelTblMain2 { get; set; }
        public List<ClsModelTblMain3>? ModelTblMain3 { get; set; }
        public List<MDPK>? ModelMDPK { get; set; }
        public List<ModeltblCIDR> ModeltblCIDR { get; set; } = new();
        public List<ModeltblSignatories>? ModeltblSignatories { get; set; } = new();



    }


    public class ClsModelTblMain2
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
		public string? WHCode { get; set; }
		public string? DestWHCode { get; set; }
		public string? UM { get; set; }
        public int? RowNum { get; set; }
		public double? OrderQty { get; set; }
		public double? D1 { get; set; }
        public double? D2 { get; set; }
        public double? D3 { get; set; }
        public string? StockDesc { get; set; }
    }

   
    public class ClsModelTblMain3
    {
        public string? IC { get; set; }
        public string? Refer { get; set; }
        public double? Debit { get; set; }
        public double? Credit { get; set; }
        public string? PA { get; set; }
        public bool? Reconciled {get; set;} 
        public bool? SIT { get; set; }
        public int? RowNum { get; set; }
        public string? ActRemarks { get; set; }
        public string? STCode { get; set; }
        public string? PAName { get; set; }
    }

    public class MDPK
    {
		public string? ExistIC { get; set; }
		public int? ExistRowNum { get; set; }

	}

    public class ModeltblCIDR { 
         public string? IC { get; set; }
        public string? DRNum { get; set; }
    }

    public class ModeltblSignatories
    {
        public string? IC { get; set; }
        public string? PSID { get; set; }
        public string? CSID { get; set; }
        public string? ASID { get; set; }
        public string? RCID { get; set; }
        public string? RVID { get; set; }
    }

    public class ModeltblPO1
    {
        public string? IC { get; set; }
        public string? Voucher { get; set; }
        public string? UserCode { get; set; }
        public DateTime? TDate { get; set; }
        public DateTime? DE { get; set; }
        public string? Reference { get; set; }
        public string? ControlNo { get; set; }
        public string? Remarks { get; set; }
        public string? CNCode { get; set; }
        public double? Term { get; set; } 
        public double? PercentDisct { get; set; } 
        public bool? Void { get; set; }
        public List<ModeltblPO2>? SubModeltblPO2 { get; set; }
        public List<ModeltblSignatories>? ModelSignatories { get; set; }
    }
    
    public class ModeltblPO2
    {
        public string? IC { get; set; }
        public string? StockNumber { get; set; }
        public int? PIn { get; set; }
        public double? UP { get; set; }
        public double? Cost { get; set; }
        public double? VAT { get; set; }
        public double? ActDisct { get; set; }
        public double? PDisct { get; set; }
        public string? UM { get; set; }
        public int? RowNum { get; set; }
      
        public int? Aqty { get; set; }
        public int? Rqty { get; set; }
        public bool? CancelItem { get; set; } 
        public double? D1 { get; set; } 
        public double? D2 { get; set; } 
        public double? D3 { get; set; }
        public string? LineRemarks { get; set; }
        //public string? BatchNo { get; set; }
        //public DateTime? ExpDate { get; set; }
    }

    public class ModelTrialBalance
    {
        public string AcctNo { get; set; }
        public string TitleAcct { get; set; }
        public double SumPrevBal { get; set; }
        public double SumCurrentDR { get; set; }
        public double SumCurrentCR { get; set; }
        public double SumNetActivity { get; set; }
    }

    public class ModelBalanceSheet
    {
        public string? AcctNo { get; set; }
        public string? FCDesc { set; get; }
        public string? FCSort { set; get; }
        public string? TitleAcct { set; get; }
        public string? Description { set; get; }
        public string? Number { set; get; }
        public double? SumTotAmt { set; get; }
    }

    public class ModelIncomeStatement
    {
        public string FCDesc { get; set; }
        public string TitleAcct { get; set; }
        public double TotalAmt { get; set; }
        //public double NetTotal { get; set; }
    }

    public class ClsModelTblMain6
    {
        public string? IC { get; set; }
        public string? Voucher { get; set; }
        public string? DocNum { get; set; }
        public string? UserCode { get; set; }
        public string? Reference { get; set; }
        public DateTime? TDate { get; set; }
        public string? ControlNo { get; set; }
        public int? Term { get; set; }
        public string? WHCode { get; set; }
        public string? ASMCode { get; set; }
        public bool? Serve { get; set; }
        public int? ActDays { get; set; }
        public double?  ReceiveAmt { get; set;}
        public bool? CancelledTran { get; set; }
        public DateTime? DE { get; set; }
        public double? SOAmt { get; set; }
        public string? PONum { get; set; }
        public string? PLNum { get; set; }
        public bool? Post { get; set; }
        public string? DestCode { get; set; }
        public string? SPLevel { get; set; }
        public string? CNCode { get; set; }
        public string? Remarks { get; set; }
        public bool? Void { get; set; }
        public List<ClsModeltblMain7> SubModelTblMain7 { get; set; }
     }

	
	public class ClsModeltblMain7
    {
        public string? IC { get; set; }
        public string? StockNumber { get; set; }
        public int POut { get; set; }
        public double? UP { get; set; }
        public double? Cost { get; set; }
        public double? VAT { get; set; }
        public double? ActDisct { get; set; }
        public double? PDisct { get; set; }
        public  string? UM { get; set; }
        public int? RowNum { get; set; }
        public int? OrderQty { get; set; }
        public double? D1 { get; set; }
        public double? D2 { get; set; }
        public double? D3 { get; set; }
        public double? SOAmt { get; set; }

	 }

    public class VoidTblMain6
    {
        public string? IC { get; set; }
        public bool? Void { get; set; }
    
    }
    public class ServeTblMain6
    {
        public string? IC { get; set; }

        public bool? Serve { get; set; }
    }

    public class UserList
    {
        public string? UserCode { get; set; }
        public string? UserName { get; set; }
        public string? PWord { get; set; }

        public bool? Active { get; set; }

    }

    public class MdltblUsers
    {
        public string? UserCode { get; set; }
        public string? PWord { get; set; }
        public string? GroupCode { get; set; }
        public string? UserName { get; set; }
        public string? CNCode { get; set; }
        //public string? FullName { get; set; }
        //public string? DistrictCode { get; set; }
        //public string? TCCode { get; set; }
        //public string? ProvinceCode { get; set; }
    }
    public class ModelAdmintblGroup
    {
        public string? GroupCode { get; set; }
        public string? GroupName { get; set; }
    }
    public class ModelAdmintblUsers
    {
        public string? UserCode { get; set; }
        public string? PWord { get; set; }
        public string? GroupCode { get; set; }
        public string? UserName { get; set; }
        public string? CompleteName { get; set; }
        public string? CNCode { get; set; }
        public bool? Active { get; set; }
		public string? CName { get; set; }
		public string? CAddress { get; set; }
		public string? CTelNo { get; set; }
        public string? SMCode { get; set; }
	}
    public class ModeltblObjects
    {
        public string? ObjectName { get; set; }
        public string? Path { get; set; }
    }
    public class ModeltblPermission
    {
        public string? GroupCode { get; set; }
        public string? ObjectName { get; set; }
        public string? Path { get; set; }
        public string? RowNum { get; set; }
    }
    public class ModeltblGroup
    {
        public string? GroupCode { get; set; }
        public string? GroupName { get; set; }
        public string? CNCode { get; set; }
    }

    //public class ClsModelNewtbl7
    //{
    //    public string? IC { get; set; }
    //    public string? StockNumber { get; set; }
    //    public int? POut { get; set; }
    //    public double? UP { get; set; }
    //    public double? Cost { get; set; }
    //    public double? VAT { get; set; }
    //    public double? ActDisct { get; set; }
    //    public double? PDisct { get; set; }
    //    public string? UM { get; set; }
    //    public int? RowNum { get; set; }
    //    public int? OrderQty { get; set; }
    //    public double? D1 { get; set; }
    //    public double? D2 { get; set; }
    //    public double? D3 { get; set; }

    //    public List<ClsModelNewTbl6> SubModelNewtbl6 { get; set; }
    //}

    //public class ClsModelNewTbl6
    //{
    //    public string? IC { get; set; }
    //    public double? SOAmt { get; set; }
    //}

    public class ModelPostingAccount
    {

        public string? PA { get; set; }
        public string? AcctNo { get; set; }
        public string? D1Code { get; set; }
        public string? D2Code { get; set; }
        public string? TitleAcct { get; set; }
        public string? D1Desc { get; set; }
        public string? D2Desc { get; set; }

    }

    public class ModelTblTitleAccount
    {
        public string? AcctNo { get; set; }
        public string? TitleAcct { get; set; }
        public string? FSClass { get; set; }
        public string? FCCode { get; set; }
        public string? SCCode { get; set; }
        public string? NormalBal { get; set; }
        public string? UsageCode { get; set; }

    }

    public class ModeltblMOP
    {
        public string? MopCode { get; set; }
        public string? MopDesc { get; set; }
    }

    public class MdlViewAP1Aging
    {
        public DateTime? MinTDate { get; set; }
        public string? Refer { get; set; }
        public string? CustName { get; set; }
        public double? Balance { get; set; }
        public string? ControlNo { get; set; }
        public string? UsageCode { get; set; }
        public string? CNCode { get; set; }
        public int MaxTerm { get; set; }
    }

    public class MdlViewARAging
    {
        public DateTime? MinTDate { get; set; }
        public string? Refer { get; set; }
        public string? CustName { get; set; }
        public double? Balance { get; set; }
        public string? ControlNo { get; set; }
        public string? UsageCode { get; set; }
        public string? CNCode { get; set; }
        public int MaxTerm { get; set; }
    }

    public class ClsModelTblMain4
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
        public bool? Void { get; set; }
        public List<ClsModelTblMain5>? SubModeltblMain5 { get; set; }
    }

    public class ClsModelTblMain5
    {
        public string? IC { get; set; }
        public string? StockNumber { get; set; }
        public int? AQty { get; set; }
        public int? RowNum { get; set; }
        public string? UM { get; set; }


    }

    public class ModelDescripancy
    {
        //public bool? VatSetup { get; set; }
        public string? StockNumber { get; set; }
        public string? StockDesc { get; set; }
        public int? RecordQtyCS { get; set; }
        public int? RecordQtyIB { get; set; }
        public int? RecordQtyPC { get; set; }
        public int? ActualQtyCS { get; set; }
        public int? ActualQtyIB { get; set; }
        public int? ActualQtyPC { get; set; }
        public int? DesQtyCS { get; set; }
        public int? DesQtyIB { get; set; }
        public int? DesQtyPC { get; set; }
        public double? RecordAmt { get; set; }
        public double? ActualAmt { get; set; }
        public double? DescripancyAmt { get; set; }
        public string? CatDesc { get; set; }
        public double? MaxSPAmt { get; set; }
    }

    public class ModelSOA
    {

        public string? Refer { get; set; }
        public double? Balance { get; set; }
        public string? PONumber { get; set; }
        public DateTime? TDate { get; set; }
        public string? InvoiceNo { get; set; }
        public string? Salesman { get; set; }
        //public int? Term { get; set; }
        public string? Voucher { get; set; }
        public string? DocNum { get; set; }
        public int? CustTerm { get; set; }
        //public int? TransactionTerm { get; set; }
        public double? Charges { get; set; }
        public double? Payment { get; set; }
        public DateTime? DueDate { get; set; }
        public string? Agents { get; set; }

    }

    // Void voucher request model
    public class VoidVoucherRequest
    {
        public string? IC { get; set; }
        public string? VoucherType { get; set; }
        public string? UserCode { get; set; }
    }

    // Passcode validation request model
    public class ValidatePasscodeRequest
    {
        public string? PassCode { get; set; }
        public string? CNCode { get; set; }
    }

    public class ModelVoidHistoryReport
    {
        public string IC { get; set; }
        public string DocNum { get; set; }
        public string Reference { get; set; }
        public string Voucher { get; set; }
        public DateTime? TDate { get; set; }
        public DateTime? VoidDate { get; set; }
        public string UserName { get; set; }
        public string CompleteName { get; set; }
    }

    public class ModelUpdateHistoryReport
    {
        public string IC { get; set; }
        public string DocNum { get; set; }
        public string Reference { get; set; }
        public string Voucher { get; set; }
        public DateTime? TDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public string UserName { get; set; }
        public string CompleteName { get; set; }
    }
}
