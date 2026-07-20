namespace TAMGLWebAPI.FldrModel
{
	public class ModeltblCSUnposted
	{
		public string FldGuid { get; set; }
		public DateTime OrderDate { get; set; }
		public string CustName { get; set; }
		public string Reference { get; set; }
		public string SMDesc { get; set; }
		public double TotalAmt { get; set; }
		public string Remarks { get; set; }
		public DateTime UploadDate { get; set; }
		public string UploadTime { get; set; }
	}

	public class ModeltblSOUnposted
	{
		public string? FldGuid { get; set; }
		public string DocNum { get; set; }
		public DateTime OrderDate { get; set; }
		public string? PONum { get; set; }
		public string? ControlNo { get; set; }
		public string? CustName { get; set; }
		public string? SMDesc { get; set; }
		public string? Reference { get; set; }
		public double? TotalAmt { get; set; }
		public DateTime? UploadDate { get; set; }
		public string? UploadTime { get; set; }
		public string? Remarks { get; set; }
	}

	public class ModeltblCS1
	{
		public string FldGuid { get; set; }
		public DateTime OrderDate { get; set; }
		public string ControlNo { get; set; }
		public string CustName { get; set; }
		public string Reference { get; set; }
		public string SMCode { get; set; }
		public string SMDesc { get; set; }
		public string WHCode { get; set; }
		public string CNCode { get; set; }
		public double TotalAmt { get; set; }
		public string Remarks { get; set; }
		public List<ModeltblCS2> ModelSubtblMain2 { get; set; }
	}

	public class ModeltblCS2
	{
		public string StockNumber { get; set; }
		public string StockDesc { get; set; }
		public int POut { get; set; }
		public double UP { get; set; }
		public double Cost { get; set; }
		public double VAT { get; set; }
		public double ActDisct { get; set; }
		public double PDisct { get; set; }
		public string UM { get; set; }
		public double D1 { get; set; }
		public double D2 { get; set; }
		public double D3
		{
			get; set;

		}


        public class ModeltblSO1
        {
            public string? FldGuid { get; set; }
            public string? DocNum { get; set; }
            public DateTime? OrderDate { get; set; }
            public string? PONum { get; set; }
            public string? ControlNo { get; set; }
            public string? CustName { get; set; }
            public string? SMCode { get; set; }
            public string? SMDesc { get; set; }
            public double? TotalAmt { get; set; }
            public string? Remarks { get; set; }
            public List<ModeltblSO2> ModeltblSO2 { get; set; }
        }

        public class ModeltblSO2
        {
            public string StockNumber { get; set; }
            public string StockDesc { get; set; }
            public int POut { get; set; }
            public double UP { get; set; }
            public double Cost { get; set; }
            public double VAT { get; set; }
            public double ActDisct { get; set; }
            public double PDisct { get; set; }
            public string UM { get; set; }
            public double D1 { get; set; }
            public double D2 { get; set; }
            public double D3 { get; set; }
        }

    }
}
