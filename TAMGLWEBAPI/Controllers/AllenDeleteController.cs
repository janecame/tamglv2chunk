using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Net;

namespace HJPCGLWebAPI.Controllers
{
   
    [ApiController]
    public class AllenDeleteController : ControllerBase
    {
        SqlConnection myconnection;
        SqlCommand mycommand;


        /// Credits: Jed

        [HttpDelete]
        [Route("API/WEBAPI/Admin/DeleteModelAdmintblUser")]
        //[Authorize]
        public async Task<HttpResponseMessage> DeleteModelAdmintblUser(ModelAdmintblUsers Mdl1)
        {
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            await myconnection.OpenAsync();
            string SqlStatement = $"DELETE FROM tblUser WHERE UserCode=@_UserCode";
            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.AddWithValue("@_UserCode", Mdl1.UserCode);
            await mycommand.ExecuteNonQueryAsync();
            await myconnection.CloseAsync();
            return new HttpResponseMessage(HttpStatusCode.OK);

        }
        //[HttpDelete]
        //[Route("API/WEBAPI/WEBAPIDelete/DeleteModeltblPermission")]
        //[Authorize]
        //public async Task<HttpResponseMessage> DeleteModeltblPermission(ModeltblPermission Mdl1)
        //{
        //    myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
        //    await myconnection.OpenAsync();
        //    string SqlStatement = $"DELETE FROM tblPermission WHERE Path=@_Path AND GroupCode=@_GroupCode";
        //    mycommand = new SqlCommand(SqlStatement, myconnection);
        //    mycommand.Parameters.AddWithValue("@_Path", Mdl1.Path);
        //    mycommand.Parameters.AddWithValue("@_GroupCode", Mdl1.GroupCode);
        //    await mycommand.ExecuteNonQueryAsync();
        //    await myconnection.CloseAsync();
        //    return new HttpResponseMessage(HttpStatusCode.OK);

        //}
        //[HttpDelete]
        //[Route("API/WEBAPI/WEBAPIDelete/DeleteModeltblGroup")]
        //[Authorize]
        //public async Task<HttpResponseMessage> DeleteModeltblGroup(ModeltblGroup Mdl1)
        //{
        //    myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
        //    await myconnection.OpenAsync();
        //    string SqlStatement = $"DELETE FROM tblGroup WHERE GroupCode=@_GroupCode";
        //    mycommand = new SqlCommand(SqlStatement, myconnection);
        //    mycommand.Parameters.AddWithValue("@_GroupCode", Mdl1.GroupCode);
        //    await mycommand.ExecuteNonQueryAsync();
        //    await myconnection.CloseAsync();
        //    return new HttpResponseMessage(HttpStatusCode.OK);

        //}
    }
}
