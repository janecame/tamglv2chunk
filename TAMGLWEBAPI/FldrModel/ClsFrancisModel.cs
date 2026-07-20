using System.Transactions;

namespace TAMGLWebAPI.FldrModel
{
	public class ModeltblCategory
	{
		public string? CatCode { get; set; }
		public string? CatDesc { get; set; }
		public string? CNCode { get; set; }
	}

	public class ModeltblChannel
	{
		public string? ChannelCode { get; set; }
		public string? ChannelDesc { get; set; }
		public string? CNCode { get; set; }
	}

	public class ModeltblSalesman
	{
		public string? SMCode { get; set; }
		public string? SMDesc { get; set; }
		public string? CNCode { get; set; }
		public string? WHCode { get; set; }
		public string? WHDesc { get; set; }
		public bool? Active { get; set; }

	}

	public class ModeltblCollector
	{
		public string? CollectCode { get; set; }
		public string? CollectName { get; set; }
		public string? CNCode { get; set; }
	}

	public class ModeltblGeogArea
	{
		public string? GACode { get; set; }
		public string? GADesc { get; set; }
		public string? CNCode { get; set; }
	}

	public class ModeltblCustomerList
	{
		public string? ControlNo { get; set; }
		public string? CustName { get; set; }
		public string? SPCode { get; set; }
		public string? SMCode { get; set; }
		public string? CollectCode { get; set; }
		public int? Term { get; set; }
		public string? Address { get; set; }
	}



	public class ModelDetailsBooks
	{
		public string? IC { get; set; }
		public string? DocNum { get; set; }
		public string? UserName { get; set; }
		public string? CustName { get; set; }
		public string? WHDesc { get; set; }
		public string? ActSalesman { get; set; }
		public DateTime? TDate { get; set; }
		public int? Term { get; set; }
		public string? Reference { get; set; }
		public string? Remarks { get; set; }
		public string? StockNumber { get; set; }
		public string? StockDesc { get; set; }
		public string? SourceWH { get; set; }
		public string? UM { get; set; }
		public int? PIn { get; set; }
		public int? POut { get; set; }
		public double? UP { get; set; }
		public double? VAT { get; set; }
		public double? ActDisct { get; set; }
		public double? PDisct { get; set; }
		public double? Cost { get; set; }
		public double? GrossAmount { get; set; }
		public string? Address { get; set; }
		public string? DRNum { get; set; }
		public double? QTY { get; set; }
		public string? PrepBy { get; set; }
		public string? CheckBy { get; set; }
		public string? AppBy { get; set; }
        public string? RecBy { get; set; }
        public string? RevBy { get; set; }
		public List<ModelReportSignatories> MdlReportSignatories { get; set; }


    }

	public class ModelReportSignatories {

        public string? PrepBy { get; set; }
        public string? CheckBy { get; set; }
        public string? AppBy { get; set; }
        public string? RecBy { get; set; }
        public string? RevBy { get; set; }

    }

	public class ModelAccountingBooks
	{
		public string? DocNum { get; set; }
		public string? UserName { get; set; }
		public string? CustName { get; set; }
		public string? CheckNo { get; set; }
		public double? CAmount { get; set; }
		public DateTime? TDate { get; set; }
		public int? Term { get; set; }
		public string? Reference { get; set; }
		public string? Remarks { get; set; }
		public string? PA { get; set; }
		public string? AT { get; set; }
		public string? Refer { get; set; }
		public double? Debit { get; set; }
		public double? Credit { get; set; }
		public string? ActRemarks { get; set; }
		public string? AppBy { get; set; }
		public string? CheckBy { get; set; }
		public string? PrepBy { get; set; }
		public string? NoteBy { get; set; }
        public List<ModelReportSignatories> MdlReportSignatories { get; set; }

    }

	public class ModelMakeDeposit1
	{
        public string? DocNum { get; set; }
        public string? UserName { get; set; }
        public string? CustName { get; set; }
        public string? CheckNo { get; set; }
        public double? CAmount { get; set; }
        public DateTime? TDate { get; set; }
        public string? Reference { get; set; }
        public string? Remarks { get; set; }
		public string? CNCode { get; set; }
		public List<ModelMakeDeposit2> SubModelMakeDeposit2 { get; set; }
		public List<ModelMakeDeposit3> SubModelMakeDeposit3 { get; set; }
    }

	public class ModelMakeDeposit2
	{
		public string? CustName { get; set; }
		public string? Reference { get; set; }
		public DateTime? TDate { get; set; }
		public string? CheckNo { get; set; }
		public double? DepositedAmt { get; set; }
	}

	public class ModelMakeDeposit3
	{
        public string? PA { get; set; }
        public string? AT { get; set; }
        public string? Refer { get; set; }
        public double? Debit { get; set; }
        public double? Credit { get; set; }
        public string? ActRemarks { get; set; }
    }

	public class ModelIndAcct
	{
		public string? Refer { get; set; }
		public DateTime MinDate { get; set; }
		public double Bal { get; set; }
	}

	public class ModeltblUM
	{
		public string UM { get; set; }
	}

	public class ModelIndProductDetails
	{
		public double? AppliedCost { get; set; } = 0;
		public double? AppliedSellingPrice { get; set; } = 0;
		public double? AppliedVATAmt { get; set; } = 0;
		public int? AppliedAvailableBalance { get; set; } = 0;
		public int? AppliedConvertCSBalance { get; set; } = 0;
		public int? AppliedConvertIBBalance { get; set; } = 0;
		public int? AppliedConvertPCBAlance { get; set; } = 0;

	}

	public class ModelDeliveryBatching
	{
		public string? IC { get; set; }
		public string? DocNum { get; set; }
		public DateTime? TDate { get; set; }
		public string? CustName { get; set; }
		public string? WHDesc { get; set; }
		public string? ActSalesman { get; set; }
		public string? GADesc { get; set; }
		public double? SOAmt { get; set; }
		public bool? Post { get; set; }

	}

	public class ModeltblPLNumber
	{
		public string? PLNum { get; set; }
		public string? Voucher { get; set; }
		public string? DocNum { get; set; }
		public DateTime? PLDate { get; set; }
		public string? UserCode { get; set; }
		public string? Remarks { get; set; }
		public DateTime? DE { get; set; }
		public string? CNCode { get; set; }
		public List<ModelPLNum>? ModelPLNum1 { get; set; }
	}

	public class ModelPLNum
	{
		public string? IC { set; get; }
		public string? PLNum { get; set; }
		public bool? Post { get; set; }
	}


	public class ModelPickList
	{
		public string? StockNumber { get; set; }
		public string? StockDesc { get; set; }
		public int? ConvertCSBalance { get; set; }
		public int? ConvertIBBalance { get; set; }
		public int? ConvertPCBAlance { get; set; }
	}

	public class ModelSOEditList
	{
		public string? IC { get; set; }
		public string? DocNum { set; get; }
		public DateTime? TDate { get; set; }
		public string? CustName { get; set; }
		public int? Term { get; set; }
		public double? SOAmt { get; set; }
	}

	public class ModelGettblMain6
	{
		public string IC { get; set; }
		public string DocNum { get; set; }
		public string TDate { get; set; }
		public string ControlNo { get; set; }

		public string Remarks { get; set; }
		public string ASMCode { get; set; }
		public string WHCode { get; set; }
		public double SOAmt { get; set; }
		public int Term { get; set; }
		public string CustName { get; set; }

		public string Reference { get; set; }
		public string PONum { get; set; }
		public string SPCode { get; set; }
		public List<ModelGettblMain7> ModelSubModelGettblMain7 { get; set; }
	}

	public class ModelGettblMain7
	{
		public string IC { get; set; }
		public string StockNumber { get; set; }
		public string StockDesc { get; set; }
		public int POut { get; set; }
		public double UP { get; set; }
		public double Cost { get; set; }
		public double VAT { get; set; }
		public double ActDisct { get; set; }
		public double PDisct { get; set; }
		public string UM { get; set; }
		public int RowNum { get; set; }
		public double D1 { get; set; }
		public double D2 { get; set; }
		public double D3 { get; set; }
		public double totalGrossWOVat { get; set; }
		public double totalReceivable { get; set; }
	}

	public class UpdateMain6Stat
	{
		public string? IC { get; set; }
		public string? Status { get; set; }
	}
	public class ModeltblCustomerList1
	{
		public string? ControlNo { get; set; }
		public string? CustName { get; set; }
		public string? SPCode { get; set; }
	}

	public class ModelSubsidiaryLedger
	{
		public DateTime? TDate1 { get; set; }
		public string? DocRef1 { get; set; }
		public string? Reference { get; set; }
		public string? CheckNo1 { get; set; }
		public string? CustName1 { get; set; }
		public string? Remarks1 { get; set; }
		public double? DRAmt { get; set; }
		public double? CRAmt { get; set; }
		//public double? RunningBal { get; set; }
		public string? AT { get; set; }
		public string? NormalBal { get; set; }
	}

	public class ModelGeneralLedger
	{
		public string AcctNo { get; set; }
		public string TitleAcct { get; set; }
		public string YearMonth { get; set; }
		public string Voucher { get; set; }
		public double SumDR { get; set; }
		public double SumCR { get; set; }
		public string? NormalBal { get; set; }
		//public double RunningBal { get; set; }
		//public double SumTotalDR { get; set; }
		//public double SumTotalCR { get; set; }
	}

	public class MDLIndLedger
	{
		public double DRAmt { set; get; }
		public double CRAmt { set; get; }
		public DateTime TDate1 { set; get; }
		public string Reference1 { set; get; }
		public string DocRef1 { set; get; }
		public string Remarks1 { set; get; }
		public string NormalBal { set; get; }
		public string Refer1 { set; get; }
		public string CheckNo1 { set; get; }
	}

	public class MdlReference
	{
		public string Reference { get; set; }
		public string DocNum { get; set; }
	}
	public class ModelMakeDeposit
	{
		public string IC { get; set; }
		public int RowNum { get; set; }
		public string CustName { get; set; }
		public DateTime TDate { get; set; }
		public string Reference { get; set; }
		public string CheckNo { get; set; }
		public double UndepositAmt { set; get; }
		public string PA { set; get; }
	}

	public class ModelBankList
	{
		public string PA { get; set; }
		public string D2Desc { get; set; }
	}
	public class ModelCollectionSummary
	{
		public DateTime TDate { get; set; }
		public string CustName { set; get; }
		public string Reference { set; get; }
		public string MopDesc { set; get; }
		public string CheckNo { set; get; }
		public double Amt { set; get; }
		public string? DocNum { get; set; }

	}
	public class ModelDailyTransactionSummary
	{
		public DateTime TDate { get; set; }
		public string CustName { set; get; }
		public string Reference { set; get; }
		public string MopDesc { set; get; }
		public string DocNum { set; get; }
		public double Amt { set; get; }
		public string? Voucher { get; set; }
		public string? ActRemarks { get; set; }

	}

	public class ModellisttblMOP
	{
		public string? MopCode { get; set; }
		public string? MopDesc { get; set; }
	}

	//public class ModellisttblHeadReport
	//{
	//	public string? HeadingCode { get; set; }
	//	public string? HeadingDesc { get; set; }
	//}

	public class MdlActiveProduct
	{
		public string? Stocknumber { get; set; }
		public bool? Active { get; set; }

	}

	public class ClsModeltblCS1
	{
		public string? FldGuid { get; set; }
		public bool? Pending { get; set; }
	}

	public class ModelDetailsBooksAI
	{
		public DateTime? TDate { get; set; }
		public string? DocNum { get; set; }
		public string? UserName { get; set; }
		public string? Reference { get; set; }
		public string? Remarks { get; set; }
		public string? WHDesc { get; set; }
		public string? CNCode { get; set; }
		public string? StockNumber { get; set; }
		public int? AQty { get; set; }
		public int? RowNum { get; set; }
		public string? StockDesc { get; set; }
		public string? WHCode { get; set; }
		public string? CatDesc { get; set; }
		public string? UM { get; set; }
	}

	public class StockforSO
	{
		public string StockNumber { get; set; }
		public int IB { get; set; }
		public int Piece { get; set; }
	}

	public class ModelGetViewPO1
	{
		public string IC { get; set; }
		public string DocNum { get; set; }
		public string TDate { get; set; }
		public string ControlNo { get; set; }

		public string Remarks { get; set; }
		public int Term { get; set; }
		public string CustName { get; set; }

		public string Reference { get; set; }
		public string PONum { get; set; }
		public string SPCode { get; set; }
		public List<ModelGetViewPO2> ModelSubModelGetViewPO2 { get; set; }
		public string? PSID { get; set; }
		public string? ASID { get; set; }
		public string? RVID { get; set; }
		public string? RCID { get; set; }
	}

	public class ModelUpdatePO2
	{
		public string? IC { get; set; }
		public int? RowNum { get; set; }
		public double? Aqty { get; set; }
		public double? Rqty { get; set; }
		public bool? CancelItem { get; set; }

	}
	public class ModelGetViewPO2
	{
		public string IC { get; set; }
		public string StockNumber { get; set; }
		public string StockDesc { get; set; }
		public int PIn { get; set; }
		public double UP { get; set; }
		public double Cost { get; set; }
		public double VAT { get; set; }
		public double ActDisct { get; set; }
		public double PDisct { get; set; }
		public string UM { get; set; }
		public int RowNum { get; set; }
		public double D1 { get; set; }
		public double D2 { get; set; }
		public double D3 { get; set; }
		public double Aqty { get; set; }
		public double Rqty { get; set; }
		public bool CancelItem { get; set; }
	}

    public class ModelMerge
    {
        public string PosiRefer { get; set; }
        public string NegaRefer { get; set; }
    }

	public class ModelCIList
	{
		public string IC { get; set; }
		public string DocNum { get; set; }
		public string CustName { get; set; }
		public DateTime TDate { get; set; }
		public string Reference { get; set; }
	}
	public class ModelSignatories {
	   public string? SID { get; set; }
	   public string? SName { get; set; }
	public string? SType { get; set; }
		public string? CNCode { get; set; }
		public string? Position { get; set; }

    }
}
