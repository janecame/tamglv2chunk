namespace TAMGLWebAPI.FldrModel
{
    public class UserAccount
    {
        public string? UserCode { get; set; }
        public string? UserName { get; set; }
        public string? CompleteName { get; set; }
        public string? PWord { get; set; }
        public string? CNCode { get; set; }
		public string? CName { get; set; }
		public string? GroupCode { get; set; }
        public string? GroupName { get; set; }
        public string? SMCode { get; set; }
        public string? WHCode { get; set; }
        public bool? Active { get; set; }
    }
	//Session Security
	public class UserSession
	{
		public string? UserCode { get; set; }
		public string? UserName { get; set; }
		public string? CompleteName { get; set; }
		public string? GroupCode { get; set; }
		public string? Token { get; set; }
		public int? ExpiresIn { get; set; }
		public DateTime? ExpiryTimeStamp { get; set; }
		public string? CNCode { get; set; }
		public string? CName { get; set; }
        public string SMCode { get; set; }
        public string WHCode { get; set; }
        public bool? Active { get; set; }
	}

	public class ModelUpdatePassword
	{
		public string Username { get; set; }
		public string NewPWord { get; set; }
	}

    public class ModeltblCustomer
    {
        public string? ControlNo { get; set; }
        public string? CustCode { get; set; }
        public string? CustName { get; set; }
        public string? ContactNo { get; set; }
        public string? Address { get; set; }
        public int? Term { get; set; }
        public string? NType { get; set; }
        public string? ContactPerson { get; set; }
        public string? TIN { get; set; }
        public bool? Active { get; set; }
        public string? CNCode { get; set; }
    }

    public class MDlCustomerSalesmanList
    {
        public string? ControlNo { get; set; }
        public string? SMCode { get; set; }
        public string? SMDesc { get; set; }
    }

    public class MDlCustomerCollectorList
    {
        public string? ControlNo { get; set; }
        public string? CollectCode { get; set; }
        public string? CollectName { get; set; }
    }
}
