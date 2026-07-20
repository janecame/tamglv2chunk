namespace TAMGLWebAPI.FldrModel
{
    public class ModeltblCheckWriterSetup
    {
        public string BankCode { get; set; }
        public string BankName { get; set; }
        public int XDate { get; set; }
        public int YDate { get; set; }
        public int FontDate { get; set; }
        public int XCustName { get; set; }
        public int YCustName { get; set; }
        public int FontCustName { get; set; }
        public int XCAmount { get; set; }
        public int FontCAmt { get; set; }
        public int XAmtInWord { get; set; }
        public int YAmtInWord { get; set; }
        public int FontAmtWord { get; set; }
        public int XCompDoc { get; set; }
        public int YCompDoc { get; set; }
        public bool BoxDate { get; set; }
        public int YCAmount { get; set; }
        public int FontCompDoc { get; set; }
    }
    public class ModelViewCheckWriter
    {
        public string CheckNo { get; set; }
        public double CAmount { get; set; }
        public DateTime TDate { get; set; }
        public string CustName { get; set; }
        public string Voucher { get; set; }
        public string DocNum { get; set; }
        public double Credit { get; set; }
        public string AcctNo { get; set; }
        public string CNCode { get; set; }
        public bool Void { get; set; }
        public string BankActEntry { get; set; }
    }

    public class CompanyName
    {
        public string CNCode { get; set; }
        public string CName { get; set; }
        public string CName1 { get; set; }
        public string CAddress { get; set; }
        public string? CTelNo { get; set; }
        public string? ContactNum { get; set; }
    }

}
