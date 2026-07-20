using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;
using System.Net;
using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;

namespace TAMGLWebAPI.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class DeliveredChargeInvoiceController : ControllerBase
    {
        SqlConnection myconnection;
        SqlCommand mycommand;

        [HttpGet]
        [Route("API/WebAPI/GetDeliveredChargeInvoice")]
        public async Task<ActionResult<IEnumerable<CLsModelDeliveredChargeInvoice>>> GetDeliveredChargeInvoice( DateTime fromDate, DateTime toDate,   string cnCode)
        {   
            var result = new List<CLsModelDeliveredChargeInvoice>();
            var query = "SELECT * FROM ViewDeliveredChargeInvoice  WHERE TDate Between @From AND @To AND  CNCode = @CNCode";

            try
            {
                using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cnCode });
                cmd.Parameters.Add(new SqlParameter("@From", SqlDbType.DateTime) { Value = fromDate });
                cmd.Parameters.Add(new SqlParameter("@To", SqlDbType.DateTime) { Value = toDate });

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    result.Add(new CLsModelDeliveredChargeInvoice
                    {

                        IC = reader["IC"].ToString(),
                        DocNum = reader["DocNum"].ToString(),
                        TDate = DateTime.Parse(reader["TDate"].ToString()),
                        VDate = reader["VDate"] == DBNull.Value
    ? (DateTime?)null
    : Convert.ToDateTime(reader["VDate"]),

                        Name = reader["CustName"].ToString(),
                        Term = int.Parse(reader["Term"].ToString()),
                        CAmount=double.Parse(reader["CAmount"].ToString()),
                        Reference = reader["Reference"].ToString(),
                    });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving Delivered Charge Invoice: {ex.Message}");
            }
        }

        [HttpPut]
        [Route("API/WebAPI/UpdateDeliveredChargerInvoice")]
        public HttpResponseMessage UpdateDeliveredChargerInvoice(MdlUpdateDCI? MdlUpdateDCI1)
        {
            string SqlStatement = "UPDATE tblMain1 SET VDate=@_VDate WHERE IC=@_IC";

            using var myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            using var mycommand = new SqlCommand(SqlStatement, myconnection);

            mycommand.Parameters.Add("_VDate", SqlDbType.Date).Value =
                (object?)MdlUpdateDCI1.VDate ?? DBNull.Value;

            mycommand.Parameters.Add("_IC", SqlDbType.VarChar).Value = MdlUpdateDCI1.IC;

            myconnection.Open();
            mycommand.ExecuteNonQuery();

            return new HttpResponseMessage(HttpStatusCode.OK);
        }


    }
}
