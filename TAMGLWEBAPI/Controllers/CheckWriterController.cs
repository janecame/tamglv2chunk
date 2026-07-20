using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using System.Data;
using System.Data.Common;
using System.Net;
using System.Windows.Input;

namespace MGPTGLWebAPI.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class CheckWriterController : ControllerBase
    {
        [HttpGet]
        [Route("API/ListEntry/CheckWriterSetupListsEdit")]
        public IEnumerable<ModeltblCheckWriterSetup> CheckWriterSetupListsEdit()
        {
            string SqlSentenceView;
            SqlSentenceView = "SELECT * FROM tblCheckWriterSetup ORDER BY BankCode";

            SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            SqlCommand mycommand = new SqlCommand(SqlSentenceView, myconnection);
            SqlDataReader dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
                ModeltblCheckWriterSetup ModeltblCheckWriterSetup1 = new ModeltblCheckWriterSetup
                {
                    BankCode = dr["BankCode"].ToString(),
                    BankName = dr["BankName"].ToString(),
                    XDate = int.Parse(dr["XDate"].ToString()),
                    YDate = int.Parse(dr["YDate"].ToString()),
                    XCustName = int.Parse(dr["XCustName"].ToString()),
                    YCustName = int.Parse(dr["YCustName"].ToString()),
                    XCAmount = int.Parse(dr["XCAmount"].ToString()),
                    YCAmount = int.Parse(dr["YCAmount"].ToString()),
                    XAmtInWord = int.Parse(dr["XAmtInWord"].ToString()),
                    YAmtInWord = int.Parse(dr["YAmtInWord"].ToString()),
                    XCompDoc = int.Parse(dr["XCompDoc"].ToString()),
                    YCompDoc = int.Parse(dr["YCompDoc"].ToString()),
                    FontDate = int.Parse(dr["FontDate"].ToString()),
                    FontCustName = int.Parse(dr["FontCustName"].ToString()),
                    FontCAmt = int.Parse(dr["FontCAmt"].ToString()),
                    FontAmtWord = int.Parse(dr["FontAmtWord"].ToString()),
                    FontCompDoc = int.Parse(dr["FontCompDoc"].ToString()),
                    BoxDate = Convert.ToBoolean(dr["BoxDate"]),


                };
                yield return ModeltblCheckWriterSetup1;
            }
            myconnection.Close();
        }

        [HttpGet]
        [Route("API/ListEntry/ModelViewCheckWriterList")]
        public IEnumerable<ModelViewCheckWriter> ModelViewCheckWriterList(string strUrifrom, string strUrito, string strUriCncode)
        {
            List<ModelViewCheckWriter> MSSQL = new List<ModelViewCheckWriter>();
            string SqlSentenceView;

            SqlSentenceView = $"SELECT CAmount, TDate, CustName, Voucher, CheckNo, DocNum, Credit, AcctNo, CNCode, BankActEntry FROM ViewCheckWriter WHERE CNCode = '{strUriCncode}' AND TDate BETWEEN '{strUrifrom}' AND '{strUrito}' ORDER BY DocNum";
            SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            SqlCommand mycommand = new SqlCommand(SqlSentenceView, myconnection);
            SqlDataReader dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
                ModelViewCheckWriter ModelViewCheckWriter1 = new ModelViewCheckWriter
                {
                    DocNum = dr["DocNum"].ToString(),
                    Credit = double.Parse(dr["Credit"].ToString()),
                    AcctNo = dr["AcctNo"].ToString(),
                    CNCode = dr["CNCode"].ToString(),
                    BankActEntry = dr["BankActEntry"].ToString(),
                    CheckNo = dr["CheckNo"].ToString(),
                    CAmount = double.Parse(dr["CAmount"].ToString()),
                    TDate = DateTime.Parse(dr["TDate"].ToString()),
                    CustName = dr["CustName"].ToString(),
                    Voucher = dr["Voucher"].ToString(),
                };
                MSSQL.Add(ModelViewCheckWriter1);
            }
            myconnection.Close();
            return MSSQL;
        }

        [HttpGet]
        [Route("API/ListOthers/CheckWriterSetupList")]
        public IEnumerable<ModeltblCheckWriterSetup> CheckWriterSetupList()
        {
            List<ModeltblCheckWriterSetup> MSSQL = new List<ModeltblCheckWriterSetup>();
            string SqlSentenceView = "SELECT BankCode, BankName FROM tblCheckWriterSetup ORDER BY BankName ";

            SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            SqlCommand mycommand = new SqlCommand(SqlSentenceView, myconnection);
            SqlDataReader dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
                ModeltblCheckWriterSetup ModeltblCheckWriterSetup1 = new ModeltblCheckWriterSetup
                {
                    BankCode = dr["BankCode"].ToString(),
                    BankName = dr["BankName"].ToString(),

                };
                MSSQL.Add(ModeltblCheckWriterSetup1);
            }
            myconnection.Close();
            return MSSQL;
        }

        [HttpGet]
        [Route("API/VMACV/ListEntry/ListCompanyName")]
        public IEnumerable<CompanyName> GetCompanyName()
        {
            List<CompanyName> CompanyNameMSSQL = new List<CompanyName>();
            string SqlSentenceView;
            SqlSentenceView = "SELECT * FROM tblCompanyName ORDER BY CName ";
            SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            SqlCommand mycommand = new SqlCommand(SqlSentenceView, myconnection);
            SqlDataReader dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
                CompanyName CompanyName1 = new CompanyName
                {
                    CNCode = dr["CNCode"].ToString(),
                    CName = dr["CName"].ToString(),
                    CName1 = dr["CName"].ToString(),
                    CAddress = dr["CAddress"].ToString(),
                    CTelNo = dr["CTelNo"].ToString(),
                    ContactNum = dr["ContactNum"].ToString(),
                 };
                CompanyNameMSSQL.Add(CompanyName1);
            }
            myconnection.Close();
            return CompanyNameMSSQL;
        }

        [HttpGet]
        [Route("API/ListEntry/GetCheckWriterSetup")]
        public IEnumerable<ModeltblCheckWriterSetup> GetCheckWriterSetup(string BankCode)
        {
            string SqlSentenceView = "SELECT * FROM tblCheckWriterSetup WHERE BankCode = @BankCode ORDER BY BankCode";

            using (var myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                myconnection.Open();
                using (var mycommand = new SqlCommand(SqlSentenceView, myconnection))
                {
                    mycommand.Parameters.Add(new SqlParameter("@BankCode", SqlDbType.Char) { Value = BankCode });

                    using (var dr = mycommand.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            ModeltblCheckWriterSetup ModeltblCheckWriterSetup1 = new ModeltblCheckWriterSetup
                            {
                                BankCode = dr["BankCode"].ToString(),
                                BankName = dr["BankName"].ToString(),
                                XDate = int.Parse(dr["XDate"].ToString()),
                                YDate = int.Parse(dr["YDate"].ToString()),
                                XCustName = int.Parse(dr["XCustName"].ToString()),
                                YCustName = int.Parse(dr["YCustName"].ToString()),
                                XCAmount = int.Parse(dr["XCAmount"].ToString()),
                                YCAmount = int.Parse(dr["YCAmount"].ToString()),
                                XAmtInWord = int.Parse(dr["XAmtInWord"].ToString()),
                                YAmtInWord = int.Parse(dr["YAmtInWord"].ToString()),
                                XCompDoc = int.Parse(dr["XCompDoc"].ToString()),
                                YCompDoc = int.Parse(dr["YCompDoc"].ToString()),
                                FontDate = int.Parse(dr["FontDate"].ToString()),
                                FontCustName = int.Parse(dr["FontCustName"].ToString()),
                                FontCAmt = int.Parse(dr["FontCAmt"].ToString()),
                                FontAmtWord = int.Parse(dr["FontAmtWord"].ToString()),
                                FontCompDoc = int.Parse(dr["FontCompDoc"].ToString()),
                                BoxDate = Convert.ToBoolean(dr["BoxDate"]),

                            };
                            yield return ModeltblCheckWriterSetup1;
                        }
                    }
                }
            }
        }
        [HttpGet]
        [Route("API/ListEntry/GetDuplicateCheckWriterSetup")]
        public int GetDuplicateCheckWriterSetup(string BankName)
        {
            string SqlSentenceView = @"SELECT COUNT(*) FROM tblCheckWriterSetup WHERE LOWER(REPLACE(BankName, ' ', '')) = LOWER(REPLACE(@BankName, ' ', ''))";

            using (var myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                myconnection.Open();
                using (var mycommand = new SqlCommand(SqlSentenceView, myconnection))
                {
                    mycommand.Parameters.Add(new SqlParameter("@BankName", SqlDbType.VarChar) { Value = BankName });

                    int count = (int)mycommand.ExecuteScalar();

                    return count > 0 ? 1 : 0;
                }
            }
        }

        [HttpPost]
        [Route("API/Entry/UpdateCheckFormat")]
        public HttpResponseMessage UpdateCheckFormat(ModeltblCheckWriterSetup model)
        {
            string SqlStatement = "UPDATE tblCheckWriterSetup SET ";
            SqlStatement += "BankName = @_BankName, XDate = @_XDate, YDate = @_YDate, ";
            SqlStatement += "XCustName = @_XCustName, YCustName = @_YCustName, ";
            SqlStatement += "XCAmount = @_XCAmount, YCAmount = @_YCAmount, ";
            SqlStatement += "XAmtInWord = @_XAmtInWord, YAmtInWord = @_YAmtInWord, ";
            SqlStatement += "XCompDoc = @_XCompDoc, YCompDoc = @_YCompDoc, ";
            SqlStatement += "BoxDate = @_BoxDate, FontDate = @_FontDate, ";
            SqlStatement += "FontCustName = @_FontCustName, FontCAmt = @_FontCAmt, ";
            SqlStatement += "FontAmtWord = @_FontAmtWord, FontCompDoc = @_FontCompDoc ";
            SqlStatement += "WHERE BankCode = @_BankCode";

            using (var myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                myconnection.Open();
                using (var mycommand = new SqlCommand(SqlStatement, myconnection))
                {
                    mycommand.Parameters.Add("_BankCode", SqlDbType.Char).Value = model.BankCode;
                    mycommand.Parameters.Add("_BankName", SqlDbType.VarChar).Value = model.BankName;
                    mycommand.Parameters.Add("_XDate", SqlDbType.SmallInt).Value = model.XDate;
                    mycommand.Parameters.Add("_YDate", SqlDbType.SmallInt).Value = model.YDate;
                    mycommand.Parameters.Add("_XCustName", SqlDbType.SmallInt).Value = model.XCustName;
                    mycommand.Parameters.Add("_YCustName", SqlDbType.SmallInt).Value = model.YCustName;
                    mycommand.Parameters.Add("_XCAmount", SqlDbType.SmallInt).Value = model.XCAmount;
                    mycommand.Parameters.Add("_YCAmount", SqlDbType.SmallInt).Value = model.YCAmount;
                    mycommand.Parameters.Add("_XAmtInWord", SqlDbType.SmallInt).Value = model.XAmtInWord;
                    mycommand.Parameters.Add("_YAmtInWord", SqlDbType.SmallInt).Value = model.YAmtInWord;
                    mycommand.Parameters.Add("_XCompDoc", SqlDbType.SmallInt).Value = model.XCompDoc;
                    mycommand.Parameters.Add("_YCompDoc", SqlDbType.SmallInt).Value = model.YCompDoc;
                    mycommand.Parameters.Add("_BoxDate", SqlDbType.Bit).Value = model.BoxDate;
                    mycommand.Parameters.Add("_FontDate", SqlDbType.SmallInt).Value = model.FontDate;
                    mycommand.Parameters.Add("_FontCustName", SqlDbType.SmallInt).Value = model.FontCustName;
                    mycommand.Parameters.Add("_FontCAmt", SqlDbType.SmallInt).Value = model.FontCAmt;
                    mycommand.Parameters.Add("_FontAmtWord", SqlDbType.SmallInt).Value = model.FontAmtWord;
                    mycommand.Parameters.Add("_FontCompDoc", SqlDbType.SmallInt).Value = model.FontCompDoc;

                    mycommand.ExecuteNonQuery();
                }
            }

            return new HttpResponseMessage(HttpStatusCode.OK);
        }



        [HttpPost]
        [Route("API/Entry/InsertNewCheckFormat")]
        public HttpResponseMessage InsertNewCheckFormat(ModeltblCheckWriterSetup model)
        {
            string SqlStatement = "INSERT INTO tblCheckWriterSetup (BankCode, BankName, XDate, YDate, XCustName, YCustName, XCAmount, YCAmount, XAmtInWord, YAmtInWord, XCompDoc, YCompDoc, BoxDate, FontDate, FontCustName, FontCAmt, FontAmtWord, FontCompDoc)";
            SqlStatement += "Values (@_BankCode, @_BankName, @_XDate, @_YDate, @_XCustName, @_YCustName, @_XCAmount, @_YCAmount, @_XAmtInWord, @_YAmtInWord, @_XCompDoc, @_YCompDoc, @_BoxDate, @_FontDate, @_FontCustName, @_FontCAmt, @_FontAmtWord, @_FontCompDoc)";

            using (var myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                myconnection.Open();
                using (var mycommand = new SqlCommand(SqlStatement, myconnection))
                {
                    mycommand.Parameters.Add("_BankCode", SqlDbType.Char).Value = new ClsAutoNum().GetBankCheckAddAutoNum();
                    mycommand.Parameters.Add("_BankName", SqlDbType.VarChar).Value = model.BankName;
                    mycommand.Parameters.Add("_XDate", SqlDbType.SmallInt).Value = model.XDate;
                    mycommand.Parameters.Add("_YDate", SqlDbType.SmallInt).Value = model.YDate;
                    mycommand.Parameters.Add("_XCustName", SqlDbType.SmallInt).Value = model.XCustName;
                    mycommand.Parameters.Add("_YCustName", SqlDbType.SmallInt).Value = model.YCustName;
                    mycommand.Parameters.Add("_XCAmount", SqlDbType.SmallInt).Value = model.XCAmount;
                    mycommand.Parameters.Add("_YCAmount", SqlDbType.SmallInt).Value = model.YCAmount;
                    mycommand.Parameters.Add("_XAmtInWord", SqlDbType.SmallInt).Value = model.XAmtInWord;
                    mycommand.Parameters.Add("_YAmtInWord", SqlDbType.SmallInt).Value = model.YAmtInWord;
                    mycommand.Parameters.Add("_XCompDoc", SqlDbType.SmallInt).Value = model.XCompDoc;
                    mycommand.Parameters.Add("_YCompDoc", SqlDbType.SmallInt).Value = model.YCompDoc;
                    mycommand.Parameters.Add("_BoxDate", SqlDbType.Bit).Value = model.BoxDate;
                    mycommand.Parameters.Add("_FontDate", SqlDbType.SmallInt).Value = model.FontDate;
                    mycommand.Parameters.Add("_FontCustName", SqlDbType.SmallInt).Value = model.FontCustName;
                    mycommand.Parameters.Add("_FontCAmt", SqlDbType.SmallInt).Value = model.FontCAmt;
                    mycommand.Parameters.Add("_FontAmtWord", SqlDbType.SmallInt).Value = model.FontAmtWord;
                    mycommand.Parameters.Add("_FontCompDoc", SqlDbType.SmallInt).Value = model.FontCompDoc;

                    mycommand.ExecuteNonQuery();
                }
            }

            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }
}
