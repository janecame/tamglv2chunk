using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Net;

namespace HJPCGLWebAPI.Controllers
{

    [ApiController]
    public class AlleUpdateController : ControllerBase
    {
        SqlConnection myconnection;
        SqlCommand mycommand;

        [HttpPut]
        [Route("API/WebAPI/Entry/UpdateUserStatus")]
        public HttpResponseMessage UpdateUserStatus(ModelUserStatus ModelUserStatus1)
        {
            using (SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                myconnection.Open();

                string SqlStatement = @"
            UPDATE tblUser
            SET Active = CASE WHEN Active = 1 THEN 0 ELSE 1 END
            WHERE UserCode = @_UserCode";

                using (SqlCommand mycommand = new SqlCommand(SqlStatement, myconnection))
                {
                    // This must match the parameter in the SQL above
                    mycommand.Parameters.AddWithValue("@_UserCode", ModelUserStatus1.UserCode);

                    mycommand.ExecuteNonQuery();
                }
            }

            return new HttpResponseMessage(HttpStatusCode.OK);
        }

        [HttpPut]
        [Route("API/WebAPI/Entry/UpdateMOp")]
        public HttpResponseMessage UpdateChannel(ModeltblMOP ModeltblMOP11)
        {
            string SqlStatement = "UPDATE tblMOP SET MopDesc=@_MopDesc WHERE MopCode='" + ModeltblMOP11.MopCode + "'";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_MopDesc", SqlDbType.VarChar).Value = ModeltblMOP11.MopDesc;
            mycommand.ExecuteNonQuery();
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }

        [HttpPut]
        [Route("API/WebAPI/Entry/UpdateActiveProduct")]
        public HttpResponseMessage UpdateActiveProduct(ModeltblSalesman ModeltblSalesman1)
        {
            string SqlStatement = "UPDATE tblSalesman SET Active=@_Active WHERE SMCode='" + ModeltblSalesman1.SMCode + "'";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_Active", SqlDbType.Bit).Value = ModeltblSalesman1.Active;
            mycommand.ExecuteNonQuery();
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }




        [HttpPut]
        [Route("API/WebAPI/Entry/UodateActiveSalesman")]
        public HttpResponseMessage UpdateActiveSalesman(MdlActiveProduct MdlActiveProduct1)
        {
            string SqlStatement = "UPDATE tblStocks SET Active=@_Active WHERE StockNumber='" + MdlActiveProduct1.Stocknumber + "'";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_Active", SqlDbType.Bit).Value = MdlActiveProduct1.Active;
            mycommand.ExecuteNonQuery();
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }

        [HttpPut]
        [Route("API/WebAPI/UpdatePendingtblCS1")]
        public HttpResponseMessage UpdatePendingtblCS1(string? strURIFldGuid)
        {
            string SqlStatement = "UPDATE tblCS1 SET Pending=@_Pending WHERE FldGuid='" + strURIFldGuid + "'";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_Pending", SqlDbType.Bit).Value = 0;
            mycommand.ExecuteNonQuery();
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }


        [HttpPut]
        [Route("API/WebAPI/UpdatePendingtblSO1")]
        public HttpResponseMessage UpdatePendingtblSO1(string? strURIFldGuid)
        {
            string SqlStatement = "UPDATE tblSO1 SET Pending=@_Pending WHERE FldGuid='" + strURIFldGuid + "'";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_Pending", SqlDbType.Bit).Value = 0;
            mycommand.ExecuteNonQuery();
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }



        [HttpPut]
        [Route("API/WebAPI/Entry/UpdatePO2")]
        public HttpResponseMessage UpdatePO2([FromBody] ModelUpdatePO2 model)
        {
            string sql = @"
        UPDATE tblPO2
        SET Aqty = @_Aqty,
            Rqty = @_Rqty,
            CancelItem = @_CancelItem
        WHERE IC = @_IC AND RowNum = @_RowNum";

            using (SqlConnection conn = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@_Aqty", model.Aqty);
                cmd.Parameters.AddWithValue("@_Rqty", model.Rqty);
                cmd.Parameters.AddWithValue("@_CancelItem", model.CancelItem);
                cmd.Parameters.AddWithValue("@_IC", model.IC);
                cmd.Parameters.AddWithValue("@_RowNum", model.RowNum);

                conn.Open();
                cmd.ExecuteNonQuery();
            }

            return new HttpResponseMessage(HttpStatusCode.OK);
        }

        [HttpPut]
        [Route("API/WebAPI/Payables/UpdateNegativeRefer")]
        public IActionResult UpdateNegativePayables([FromBody] ModelMerge model)
        {
            var results = new List<(string IC, int RowNum)>();

            using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                connection.Open();

                // 1. Read all matching rows first
                string selectQuery = @"
            SELECT tblMain3.IC, tblMain3.RowNum 
            FROM tblMain3
            INNER JOIN tblMain1 ON tblMain1.IC = tblMain3.IC
            WHERE tblMain3.PA = '30000000000'
              AND tblMain3.Refer = @negaRefer
              AND tblMain1.Void = 0";

                using (var cmd = new SqlCommand(selectQuery, connection))
                {
                    cmd.Parameters.Add("@negaRefer", SqlDbType.VarChar).Value = model.NegaRefer;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            results.Add((
                                reader["IC"].ToString(),
                                Convert.ToInt32(reader["RowNum"])
                            ));
                        }
                    }
                }

                // 2. Update each item AFTER reading
                string updateQuery = @"
            UPDATE tblMain3 
            SET Refer = @newRefer 
            WHERE IC = @ic AND RowNum = @rownum";

                foreach (var item in results)
                {
                    using (var updateCmd = new SqlCommand(updateQuery, connection))
                    {
                        updateCmd.Parameters.Add("@newRefer", SqlDbType.VarChar).Value = model.PosiRefer;
                        updateCmd.Parameters.Add("@ic", SqlDbType.VarChar).Value = item.IC;
                        updateCmd.Parameters.Add("@rownum", SqlDbType.Int).Value = item.RowNum;

                        updateCmd.ExecuteNonQuery();
                    }
                }
            }

            return Ok(new { message = "Success" });
        }


        [HttpPut]
        [Route("API/WebAPI/Receivables/UpdateNegativeRefer")]
        public IActionResult UpdateNegativeReceivables([FromBody] ModelMerge model)
        {
            var results = new List<(string IC, int RowNum)>();

            using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                connection.Open();

                // 1. Read all matching rows first
                string selectQuery = @"
            SELECT tblMain3.IC, tblMain3.RowNum 
            FROM tblMain3
            INNER JOIN tblMain1 ON tblMain1.IC = tblMain3.IC
            WHERE tblMain3.PA = '13000000000'
              AND tblMain3.Refer = @negaRefer
              AND tblMain1.Void = 0";

                using (var cmd = new SqlCommand(selectQuery, connection))
                {
                    cmd.Parameters.Add("@negaRefer", SqlDbType.VarChar).Value = model.NegaRefer;

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            results.Add((
                                reader["IC"].ToString(),
                                Convert.ToInt32(reader["RowNum"])
                            ));
                        }
                    }
                }

                // 2. Update each item AFTER reading
                string updateQuery = @"
            UPDATE tblMain3 
            SET Refer = @newRefer 
            WHERE IC = @ic AND RowNum = @rownum";

                foreach (var item in results)
                {
                    using (var updateCmd = new SqlCommand(updateQuery, connection))
                    {
                        updateCmd.Parameters.Add("@newRefer", SqlDbType.VarChar).Value = model.PosiRefer;
                        updateCmd.Parameters.Add("@ic", SqlDbType.VarChar).Value = item.IC;
                        updateCmd.Parameters.Add("@rownum", SqlDbType.Int).Value = item.RowNum;

                        updateCmd.ExecuteNonQuery();
                    }
                }
            }

            return Ok(new { message = "Success" });
        }


        [HttpPut]
        [Route("API/WebAPI/UpdateCancelITemtblPO2")]
        public HttpResponseMessage UpdateCancelITemtblPO2(string? strIC, int? intRowNum, bool Cancel)
        {
            string SqlStatement = "UPDATE tblPO2 SET CancelItem=@_CancelItem WHERE IC='" + strIC + "' AND RowNum='"+ intRowNum + "'";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_CancelItem", SqlDbType.Bit).Value = Cancel;
            mycommand.ExecuteNonQuery();
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }

}
