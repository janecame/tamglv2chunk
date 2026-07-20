using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.ComponentModel.Design;
using System.Data;
using System.Data.Common;
using System.Net;
using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;

namespace TAMGLWebAPI.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class CustomerSalesController : ControllerBase
    {

        SqlConnection myconnection;
        SqlCommand mycommand;

        [HttpPost]
        [Route("API/WebAPI/InsertCustomerSalesman")]
        public async Task<IActionResult> InsertCustomerSalesmen([FromBody] List<ClsModelCustomerSalesman> models)
        {
            string sqlInsert = @"INSERT INTO tblCustomerSalesman (ControlNo, RowNum, SMCode) VALUES (@ControlNo, @RowNum, @SMCode)";
            string sqlMaxRow = @"SELECT ISNULL(MAX(RowNum), -1) FROM tblCustomerSalesman WHERE ControlNo = @ControlNo";

            try
            {
                using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
                await connection.OpenAsync();

                foreach (var model in models)
                {   
                    // Get current max RowNum for this ControlNo
                    using var cmdMax = new SqlCommand(sqlMaxRow, connection);
                    cmdMax.Parameters.Add("@ControlNo", SqlDbType.VarChar).Value = model.ControlNo;
                    int maxRowNum = (int)await cmdMax.ExecuteScalarAsync();

                    int rowNum = maxRowNum + 1; // start after existing rows

                    using var command = new SqlCommand(sqlInsert, connection);
                    command.Parameters.Add("@ControlNo", SqlDbType.VarChar).Value = model.ControlNo;
                    command.Parameters.Add("@RowNum", SqlDbType.Int).Value = rowNum;
                    command.Parameters.Add("@SMCode", SqlDbType.VarChar).Value = model.SMCode;

                    await command.ExecuteNonQueryAsync();
                }

                return Ok(new { message = "Customer salesmen inserted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Database insert failed.",
                    details = ex.Message
                });
            }
        }

        [HttpDelete]
        [Route("API/WEBAPI/Admin/DeleteCustomerSalesMan")]
        //[Authorize]
        public async Task<HttpResponseMessage> DeleteModelCustomerSalesman(ClsModelCustomerSalesman Mdl1)
        {
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            await myconnection.OpenAsync();
            string SqlStatement = $"DELETE FROM tblCustomerSalesman WHERE ControlNo=@ControlNo AND SMCode = @SMCode";
            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.AddWithValue("@ControlNo", Mdl1.ControlNo);
            mycommand.Parameters.AddWithValue("@SMCode", Mdl1.SMCode);
            await mycommand.ExecuteNonQueryAsync();
            await myconnection.CloseAsync();
            return new HttpResponseMessage(HttpStatusCode.OK);

        }


        [HttpGet]
        [Route("API/WebAPI/GetCustomerSalesmen")]
        public async Task<ActionResult<IEnumerable<ClsModelCustomerSalesman>>> GetCustomerSalesman(string controlNo)
        {
            var result = new List<ClsModelCustomerSalesman>();
            var query = "SELECT * FROM tblCustomerSalesman WHERE ControlNo = @ControlNo";

            try
            {
                using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@ControlNo", SqlDbType.VarChar) { Value = controlNo });

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    result.Add(new ClsModelCustomerSalesman
                    {
                     
                        ControlNo = reader["ControlNo"].ToString(),
                        RowNum = int.Parse(reader["RowNum"].ToString()),
                        SMCode = reader["SMCode"].ToString(),
                    });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving salesman list: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("API/WebAPI/GetCustomerCollector")]
        public async Task<ActionResult<IEnumerable<ClsModelCustomerCollector>>> GetCustomerCollector(string controlNo)
        {
            var result = new List<ClsModelCustomerCollector>();
            var query = "SELECT * FROM tblCustomerCollector WHERE ControlNo = @ControlNo";

            try
            {
                using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@ControlNo", SqlDbType.VarChar) { Value = controlNo });

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    result.Add(new ClsModelCustomerCollector
                    {

                        ControlNo = reader["ControlNo"].ToString(),
                        RowNum = int.Parse(reader["RowNum"].ToString()),
                        CollectCode = reader["CollectCode"].ToString(),
                    });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving salesman list: {ex.Message}");
            }
        }


        [HttpPost]
        [Route("API/WebAPI/InsertCustomerCollectors")]
        public async Task<IActionResult> InsertCustomerCollectors([FromBody] List<ClsModelCustomerCollector> models)
        {
            string sqlInsert = @"INSERT INTO tblCustomerCollector (ControlNo, RowNum, CollectCode) VALUES (@ControlNo, @RowNum, @CollectCode)";
            string sqlMaxRow = @"SELECT ISNULL(MAX(RowNum), -1) FROM tblCustomerCollector WHERE ControlNo = @ControlNo";

            try
            {
                using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
                await connection.OpenAsync();

                foreach (var model in models)
                {
                    // Get current max RowNum for this ControlNo
                    using var cmdMax = new SqlCommand(sqlMaxRow, connection);
                    cmdMax.Parameters.Add("@ControlNo", SqlDbType.VarChar).Value = model.ControlNo;
                    int maxRowNum = (int)await cmdMax.ExecuteScalarAsync();

                    int rowNum = maxRowNum + 1; // start after existing rows

                    using var command = new SqlCommand(sqlInsert, connection);
                    command.Parameters.Add("@ControlNo", SqlDbType.VarChar).Value = model.ControlNo;
                    command.Parameters.Add("@RowNum", SqlDbType.Int).Value = rowNum;
                    command.Parameters.Add("@CollectCode", SqlDbType.VarChar).Value = model.CollectCode;

                    await command.ExecuteNonQueryAsync();
                }

                return Ok(new { message = "Customer Collector inserted successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = "Database insert failed.",
                    details = ex.Message
                });
            }
        }


        [HttpDelete]
        [Route("API/WEBAPI/Admin/DeleteCustomerCollector")]
        //[Authorize]
        public async Task<HttpResponseMessage> DeleteCustomerCollector(ClsModelCustomerCollector Mdl1)
        {
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            await myconnection.OpenAsync();
            string SqlStatement = $"DELETE FROM tblCustomerCollector WHERE ControlNo=@ControlNo AND CollectCode = @CollectCode";
            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.AddWithValue("@ControlNo", Mdl1.ControlNo);
            mycommand.Parameters.AddWithValue("@CollectCode", Mdl1.CollectCode);
            await mycommand.ExecuteNonQueryAsync();
            await myconnection.CloseAsync();
            return new HttpResponseMessage(HttpStatusCode.OK);

        }


    }
}
