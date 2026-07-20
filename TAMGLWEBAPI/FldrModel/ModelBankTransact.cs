namespace TAMGLWebAPI.FldrModel
{
	public class ModeltblBank
	{
		public string BankCode { get; set; }
		public string BankName { get; set; }
	}

	public class ModeltblBMTransact
	{
		public string BankCode { get; set; }
		public DateTime TDate { get; set; }
		public string Remarks { get; set; }
		public double Deposit { get; set; }
		public double Withdrawal { get; set; }
	}

	public class ModelEditTransact
	{
		public string PKNumber { get; set; }
		public string Remarks { get; set; }
	}
	//public class ModelBankList
	//{
	//	public string PA { get; set; }
	//	public string D2Desc { get; set; }
	//}

	public class ModelBankReconTransact
	{
		public DateTime? TDate { get; set; }
		public string? CNumber { get; set; }
		public string? Reference { get; set; }
		public string? CheckNo { get; set; }
		public double? Debit { get; set; }
		public double? Credit { get; set; }
		public bool? Reconciled { get; set; }
		public string? IC { get; set; }
		public int? RowNum { get; set; }
	}

	public class ModelReconciledTransact
	{
		public string IC { get; set; }
		public int RowNum { get; set; }
	}

	public class ModelUnreconciledBalance
	{
		public double OutstandingCheck { get; set; }
		public double DepositInTransit { get; set; }
	}

	public class ModelCheckStatus
	{
		public string DITOC { get; set; }
		public DateTime TDate { get; set; }
		public string CustName { get; set; }
		public string CheckNo { get; set; }
		public string Reference { get; set; }
		public double Amt { get; set; }
	}

	//public class ModelMakeDeposit
	//{
	//	public string IC { get; set; }
	//	public int RowNum { get; set; }
	//	public string CustName { get; set; }
	//	public DateTime TDate { get; set; }
	//	public string Reference { get; set; }
	//	public string CheckNo { get; set; }
	//	public double UndepositAmt { set; get; }
	//	public string PA { set; get; }
	//}

	
}
