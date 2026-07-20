using TAMGLWebAPI.FldrClass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TAMGLWebAPI.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class MobileVariousGetController : ControllerBase
    {
        ClsGetConnection ClsGetConnection1 = new ClsGetConnection();
        SqlConnection myconnection;
        //SqlCommand mycommand;

        [HttpGet]
        [Route("API/SWMGLWebAPI/VariousGet/GetVersionNo")]
        public string GetVersion()
        {
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();

            string strVersion = string.Format("SELECT VersionNoMobileApp FROM tblVersionApp");
            SqlCommand com = new SqlCommand(strVersion, myconnection);
            int intVersion = int.Parse(com.ExecuteScalar().ToString());
            myconnection.Close();
            return intVersion.ToString();
        }

        //[HttpGet]
        //[Route("API/SWMGLWebAPI/VariousGet/GetDBConnection")]
        //public string GetConnection()
        //{
        //    return new ClsGetSomethingVarious().DBConnect();
        //}

        [HttpGet]
        [Route("API/SWMGLWebAPI/VariousGet/AppKey")]
        public string AppKeyExist(string strURIAppKey)
        {
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
            string CheckNoTransact = string.Format("SELECT Count(*) FROM tblFieldNo WHERE Field1 = '" + strURIAppKey + "'");
            SqlCommand com = new SqlCommand(CheckNoTransact, myconnection);
            int CountData = int.Parse(com.ExecuteScalar().ToString());
            myconnection.Close();

            if (CountData > 0)
            {
                return "1"; //User Exists
            }
            else
            {
                return "2";//user doesnt exist
            }
        }
    }
}
