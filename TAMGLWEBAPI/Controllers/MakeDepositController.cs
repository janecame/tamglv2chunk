using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace HJPCGLWebAPI.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class MakeDepositController : ControllerBase
    {
        SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
        SqlCommand mycommand;
        SqlDataReader myreader;
        string SqlSentenceView;

        [HttpGet]
        [Route("API/WebAPI/GetNotYetDeposit")]
        public IEnumerable<ModelMakeDeposit> GetNotYetDeposit(string strURIAsOfDate, bool boolURICheckDeposit)
        {
            List<ModelMakeDeposit> MSSQL = [];
            if (boolURICheckDeposit == true)
            {
                SqlSentenceView = "SELECT IC, RowNum, CustName, TDate, Reference, CheckNo, UndepositAmt, ";
                SqlSentenceView += "PA FROM ViewMakeDeposit WHERE TDate<='" + strURIAsOfDate + "' AND CheckPayment = 1 ";
            }
            else
            {
                SqlSentenceView = "SELECT IC, RowNum, CustName, TDate, Reference, CheckNo, UndepositAmt, ";
                SqlSentenceView += "PA FROM ViewMakeDeposit WHERE TDate<='" + strURIAsOfDate + "' AND CheckPayment = 0 ";
            }

            myconnection.Open();
            mycommand = new SqlCommand(SqlSentenceView, myconnection);
            myreader = mycommand.ExecuteReader();
            while (myreader.Read())
            {
                ModelMakeDeposit ModelMakeDeposit1 = new()
                {
                    IC = myreader["IC"].ToString(),
                    RowNum = int.Parse(myreader["RowNum"].ToString()),
                    CustName = myreader["CustName"].ToString(),
                    TDate = DateTime.Parse(myreader["TDate"].ToString()),
                    Reference = myreader["Reference"].ToString(),
                    CheckNo = myreader["CheckNo"].ToString(),
                    UndepositAmt = double.Parse(myreader["UndepositAmt"].ToString()),
                    PA = myreader["PA"].ToString(),
                };
                MSSQL.Add(ModelMakeDeposit1);
            }
            myconnection.Close();
            return MSSQL;
        }

        [HttpGet]
        [Route("API/WebAPI/GetBankList")]
        public IEnumerable<ModelBankList> GetBankList()
        {
            List<ModelBankList> MSSQL = [];

            string SqlSentenceView = "SELECT PA, D2Desc FROM ViewBankList ORDER BY D2Desc";
            myconnection.Open();
            mycommand = new SqlCommand(SqlSentenceView, myconnection);
            myreader = mycommand.ExecuteReader();
            while (myreader.Read())
            {
                ModelBankList ModelBankList1 = new()
                {
                    PA = myreader["PA"].ToString(),
                    D2Desc = myreader["D2Desc"].ToString(),
                };
                MSSQL.Add(ModelBankList1);
            }
            myconnection.Close();
            return MSSQL;
        }


        
    }
}
