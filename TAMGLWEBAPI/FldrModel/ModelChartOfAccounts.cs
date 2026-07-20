namespace TAMGLWebAPI.FldrModel
{
	//COA
	public class ModeltblFSFirstCaption
	{
		public string? FCCode { get; set; }
		public string? FCDesc { get; set; }
		public string? FCSort { get; set; }
	}
	public class ModeltblFSSecondCaption
	{
		public string? SCCode { get; set; }
		public string? Description { get; set; }
		public string? Number { get; set; }
	}
	public class ModeltblClassificationUsage
	{
		public string? UsageCode { get; set; }
		public string? UsageDesc { get; set; }
	}
	public class ModeltblTitleAcct
	{
		public string? AcctNo { get; set; }
		public string? TitleAcct { get; set; }
		public string? FSClass { get; set; }
		public string? FCCode { get; set; }
		public string? SCCode { get; set; }
		public string? NormalBal { get; set; }
		public string? UsageCode { get; set; }
		public string? FCDesc { get; set; }
		public string? Description { get; set; }
		public string? UsageDesc { get; set; }
	}
	public class ModeltblDept1
	{
		public string? D1Code { get; set; }
		public string? D1Desc { get; set; }
	}
	public class ModeltblDept2
	{
		public string? D2Code { get; set; }
		public string? D2Desc { get; set; }
	}
	public class ModeltblPA
	{
		public string? PA { get; set; }
		public string? AcctNo { get; set; }
		public string? D1Code { get; set; }
		public string? D2Code { get; set; }
		public string? D1Desc { get; set; }
		public string? D2Desc { get; set; }
		public string? TitleAcct { get; set; }
		public string? AT { get; set; }
	}

	public class ModelPostingAccountSubsidiary
	{
		public string? PA { get; set; }
		public string? AT { get; set; }
	}

	public class ModelMainAccount
	{
		public string? AcctNo { get; set; }
		public string? TitleAcct { get; set; }
	}
}
