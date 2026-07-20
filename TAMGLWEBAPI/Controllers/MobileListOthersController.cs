using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace TAMGLWebAPI.Controllers
{
    [ApiController]
    public class MobileListOthersController : ControllerBase
    {
        SqlConnection myconnection;
        SqlCommand mycommand;
        SqlDataReader dr;
        List<ViewtblCompany> ViewtblCompanyMSSQL = new List<ViewtblCompany>();
        List<ViewtblCompanyName> ViewtblCompanyNameMSSQL = new List<ViewtblCompanyName>();
        List<ViewtblDetailsUser> ViewtblDetailsUserMSSQL = new List<ViewtblDetailsUser>();
        List<ClsViewDescripancy> ClsViewDescripancyMSSQL = new List<ClsViewDescripancy>();

		[HttpGet]
		[Route("API/SWMGLWebAPI/ListOthers/CompanyNameInfo")]
		public ActionResult<ViewtblCompany> GetCompanyNameInfo()
		{
			const string sql = "SELECT TOP 1 Company, Address, TIN FROM tblCompany";

			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			using var command = new SqlCommand(sql, connection);

			connection.Open();
			using var reader = command.ExecuteReader();

			if (reader.Read())
			{
				var company = new ViewtblCompany
				{
					Company = reader["Company"].ToString(),
					Address = reader["Address"].ToString(),
					TIN = reader["TIN"].ToString()
				};

				return Ok(company);
			}

			return NotFound();
		}

		[HttpGet]
        [Route("API/SWMGLWebAPI/ListOthers/CNCode")]
        public IEnumerable<ViewtblCompanyName> GetCNameInfo()
        {
            GetCNameInfoList();
            return ViewtblCompanyNameMSSQL;
        }

        private void GetCNameInfoList()
        {
            string SqlSentenceView = "SELECT CNCode, CName FROM tblCompanyName ORDER BY CName ";

			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()); 
            myconnection.Open();
            mycommand = new SqlCommand(SqlSentenceView, myconnection);
            dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
                ViewtblCompanyName ViewtblCompanyName1 = new ViewtblCompanyName
                {
                    CNCode = dr["CNCode"].ToString(),
                    CName = dr["CName"].ToString(),
                    

                };
                ViewtblCompanyNameMSSQL.Add(ViewtblCompanyName1);
            }
            myconnection.Close();
        }

        [HttpGet]
        [Route("API/SWMGLWebAPI/ListOthers/CNCodeDetails")]
        public IEnumerable<ViewtblCompanyName> GetCNCodeDetails(string strURICNCode)
        {
            GetCNCodeDetails1(strURICNCode);
            return ViewtblCompanyNameMSSQL;
        }
        private void GetCNCodeDetails1(string strCNCode)
        {
            string SqlSentenceView = "SELECT CName, CAddress FROM tblCompanyName WHERE CNCode='"+strCNCode+"'";

			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()); 
            myconnection.Open();
            mycommand = new SqlCommand(SqlSentenceView, myconnection);
            dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
                ViewtblCompanyName ViewtblCompanyName1 = new ViewtblCompanyName
                {
                    CAddress = dr["CAddress"].ToString(),
                    CName = dr["CName"].ToString(),
                };
                ViewtblCompanyNameMSSQL.Add(ViewtblCompanyName1);
            }
            myconnection.Close();
        }


        [HttpGet]
        [Route("API/SWMGLWebAPI/ListOthers/UserDetails")]
        public IEnumerable<ViewtblDetailsUser> GetUserDetails(string strURIUserName)
        {
            GetUserDetails1(strURIUserName);
            return ViewtblDetailsUserMSSQL;
        }

        private void GetUserDetails1(string strUserName)
        {
            string SqlSentenceView = "SELECT UserCode, GroupCode, CNCode, CompleteName FROM tblUser ";
            SqlSentenceView += "WHERE UserName='" + strUserName + "'";

			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()); 
            myconnection.Open();
            mycommand = new SqlCommand(SqlSentenceView, myconnection);
            dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
                ViewtblDetailsUser ViewtblDetailsUser1 = new ViewtblDetailsUser
                {
                    UserCode = dr["UserCode"].ToString(),
                    GroupCode = dr["GroupCode"].ToString(),
                    CNCode = dr["CNCode"].ToString(),
                    CompleteName = dr["CompleteName"].ToString(),

                };
                ViewtblDetailsUserMSSQL.Add(ViewtblDetailsUser1);
            }
            myconnection.Close();
        }

        [HttpGet]
        [Route("API/SWMGLWebAPI/ListOthers/Descripancy")]
        public IEnumerable<ClsViewDescripancy> GetDescripancy(string strURIWHCode, DateTime BeginDate)
        {
            GetViewDescripancy(strURIWHCode, BeginDate);
            return ClsViewDescripancyMSSQL;
        }
        private void GetViewDescripancy(string strURIWHCode, DateTime BeginDate)
        {
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()); 
            myconnection.Open();
            mycommand = new SqlCommand("usp_DescripancyTotal", myconnection);
            mycommand.CommandType = CommandType.StoredProcedure;

            mycommand.Parameters.Add("@ParamstrURIWHCode", SqlDbType.VarChar).Value = strURIWHCode;
            mycommand.Parameters.Add("@ParamEnterDate", SqlDbType.DateTime).Value = BeginDate;
            //mycommand.Parameters.Add("@ParamEndDate", SqlDbType.DateTime).Value = EndDate;

            mycommand.CommandTimeout = 900;
            dr = mycommand.ExecuteReader();

            while (dr.Read())
            {
                ClsViewDescripancy ClsViewDescripancy1 = new ClsViewDescripancy
                {
                    IB = double.Parse(dr["IB"].ToString()),
                    Piece = double.Parse(dr["Piece"].ToString()),
                    StockDesc = dr["StockDesc"].ToString(),
                    CatDesc = dr["CatDesc"].ToString(),
                    StockCode = dr["StockCode"].ToString(),
                    CSAmt = double.Parse(dr["CSAmt"].ToString()),
                    ActualQty = double.Parse(dr["ActualQty"].ToString()),
                    RecordQty = double.Parse(dr["RecordQty"].ToString()),
                    OverQty = double.Parse(dr["OverQty"].ToString()),
                    ShortQty = double.Parse(dr["ShortQty"].ToString()),
                    RecordAmt = double.Parse(dr["RecordAmt"].ToString()),
                    ActualAmt = double.Parse(dr["ActualAmt"].ToString()),
                    DescripancyAmt = double.Parse(dr["DescripancyAmt"].ToString()),
                };
                ClsViewDescripancyMSSQL.Add(ClsViewDescripancy1);
            }
            myconnection.Close();
        }
    }
}
