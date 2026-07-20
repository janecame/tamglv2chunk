namespace TAMGLWebAPI.FldrClass
{
    public class ClsGetConnection
    {
        public string PlsConnect ()
        {

			/// Online Server
			//return "Server=tcp:mgtserver.database.windows.net,1433;Initial Catalog=MGPTGL_BE;Persist Security Info=False;User ID=AdminMgt123;Password=@Azu3re102938;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

			return "Server =  WINSERVER\\SQLEXPRESS; Database = TAMGL_BE; User ID = server2008; Password = Mssqlone1; Trusted_Connection = False; Encrypt = True; TrustServerCertificate = True;";
			
			//return "Server = LAPTOP-S0O7D7OK; Database = TAMGL_BE-04-15-2026; Integrated Security = SSPI; TrustServerCertificate = True; ";
			//return "Server = CHENG\\SQLEXPRESS; Database = TAMGL_BE; Integrated Security = SSPI; TrustServerCertificate = True; ";
			//return "Server =LAPTOP-ULSBCT28; Database = TAMGL_BE; Integrated Security = SSPI; TrustServerCertificate = True; ";
			//return "Server=tcp:tamglserver.database.windows.net,1433;Initial Catalog=TAMGL_BE;Persist Security Info=False;User ID=TriAceServer;Password=@Tri-AceS3rv3r;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";
		}
	}
}
        