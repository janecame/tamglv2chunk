using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Net;

namespace TAMGLWebAPI.Controllers
{
	[ApiController]
	public class VariousListController : ControllerBase
	{
		SqlConnection myconnection;
		SqlCommand mycommand;
		SqlDataReader myreader;

		[HttpGet]
		[Route("API/VariousList/GetIndAccountList")]
		public IEnumerable<ModelIndAcct> GetIndAccountList(string strURITDate, string strURIControlNo)
		{
			List<ModelIndAcct> ModelIndAcctMSSQL = new List<ModelIndAcct>();
			string sqlStatement = $"SELECT Refer, MinDate, Bal FROM ViewIndAccount WHERE MinDate <='{strURITDate}' AND ControlNo = '{strURIControlNo}' ORDER BY MinDate";

			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(sqlStatement, myconnection);
			myreader = mycommand.ExecuteReader();
			while (myreader.Read())
			{
				ModelIndAcct ModelIndAcct1 = new ModelIndAcct
				{
					Refer = myreader["Refer"].ToString(),
					MinDate = DateTime.Parse(myreader["MinDate"].ToString()),
					Bal = double.Parse(myreader["Bal"].ToString())
				};
				ModelIndAcctMSSQL.Add(ModelIndAcct1);
			}
			myconnection.Close();
			return ModelIndAcctMSSQL;
		}
        [HttpGet]
        [Route("API/WebAPI/GetAllUsers")]
        public IActionResult GetUserList(string strUriCncode)
        {
            // Check if the provided CnCode is not "01"
            if (strUriCncode != "01")
            {
                return Unauthorized(new { message = "You are not authorized" });
            }

            List<UserList> UserListMSSQL = new List<UserList>();
            string sqlStatement = "SELECT UserName, PWord, UserCode, Active FROM tblUser WHERE CnCode = @CnCode";

            using (SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                myconnection.Open();
                using (SqlCommand mycommand = new SqlCommand(sqlStatement, myconnection))
                {
                    mycommand.Parameters.AddWithValue("@CnCode", strUriCncode);
                    using (SqlDataReader myreader = mycommand.ExecuteReader())
                    {
                        while (myreader.Read())
                        {
                            UserList UserList1 = new UserList
                            {
                                UserCode = myreader["UserCode"].ToString(),
                                UserName = myreader["UserName"].ToString(),
                                PWord = myreader["PWord"].ToString(),
                                Active = bool.Parse(myreader["Active"].ToString())
                            };
                            UserListMSSQL.Add(UserList1);
                        }
                    }
                }
            }

            return Ok(UserListMSSQL);
        }

        [HttpGet]
        [Route("API/VariousList/GetDailyTransactionSummary")]
        public IEnumerable<ModelDailyTransactionSummary> GetDailyTransacionSummary(string strURIBeginDate, string strURIEndDate)
        {
            List<ModelDailyTransactionSummary> ModelDailyTransactionSummaryMSSQL = new List<ModelDailyTransactionSummary>();
            string sqlStatement = $"SELECT TDate, CustName, Reference, MopDesc, DocNum, Voucher,  Amt, ActRemarks FROM ViewDailyTransaction " +
                $"WHERE TDate Between '{strURIBeginDate}' AND '{strURIEndDate}' ORDER BY TDate";

            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());  
            myconnection.Open();
            mycommand = new SqlCommand(sqlStatement, myconnection);
            myreader = mycommand.ExecuteReader();
            while (myreader.Read())
            {
                ModelDailyTransactionSummary ModelDailyTransactionSummary1 = new ModelDailyTransactionSummary
                {
                    TDate = DateTime.Parse(myreader["TDate"].ToString()),
                    CustName = myreader["CustName"].ToString(),
                    Reference = myreader["Reference"].ToString(),
                    MopDesc = myreader["MopDesc"].ToString(),
                    DocNum = myreader["DocNum"].ToString(),
                    Amt = double.Parse(myreader["Amt"].ToString()),
                    Voucher = myreader["Voucher"].ToString(),
                    ActRemarks = myreader["ActRemarks"].ToString()
                };
                ModelDailyTransactionSummaryMSSQL.Add(ModelDailyTransactionSummary1);
            }
            myconnection.Close();
            return ModelDailyTransactionSummaryMSSQL;
        }

    }
}
