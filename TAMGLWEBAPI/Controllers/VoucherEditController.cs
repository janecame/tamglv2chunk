using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;

namespace TAMGLWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VoucherEditController : ControllerBase
    {

        [HttpPost]
        [Route("UpdatetblPO2")]
        public async Task<IActionResult> UpdatetblPO2([FromBody] List<ModelGetViewPO2> models)
        {
            if (models == null || models.Count == 0)
            {
                return BadRequest(new { message = "Invalid payload" });
            }

            try
            {
                using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    await connection.OpenAsync();

                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            int intRowNum = 1;
                            if (models.Count > 0)
                            {
                                // Fetch the next available RowNum directly from tblPO2
                                string sqlLastRow = "SELECT ISNULL(MAX(RowNum), 0) + 1 FROM tblPO2 WHERE IC = @IC";
                                using (var cmdRow = new SqlCommand(sqlLastRow, connection, transaction))
                                {
                                    cmdRow.Parameters.Add("@IC", SqlDbType.VarChar).Value = models[0].IC;
                                    var lastRowObj = await cmdRow.ExecuteScalarAsync();
                                    intRowNum = lastRowObj != null ? Convert.ToInt32(lastRowObj) : 1;
                                }
                            }

                            foreach (var model in models)
                            {
                                // Insert into tblPO2
                                string sqlInsert = @"INSERT INTO tblPO2 
                     (IC, StockNumber, PIn, UP, Cost, VAT, ActDisct, PDisct, UM, RowNum, Aqty, Rqty, CancelItem, D1, D2, D3) 
                     VALUES (@IC, @StockNumber, @PIn, @UP, @Cost, @VAT, @ActDisct, @PDisct, @UM, @RowNum, @Aqty, @Rqty, @CancelItem, @D1, @D2, @D3)";

                                using (var cmdInsert = new SqlCommand(sqlInsert, connection, transaction))
                                {
                                    cmdInsert.Parameters.Add("@IC", SqlDbType.VarChar).Value = model.IC;
                                    cmdInsert.Parameters.Add("@StockNumber", SqlDbType.VarChar).Value = model.StockNumber;
                                    cmdInsert.Parameters.Add("@PIn", SqlDbType.Int).Value = model.PIn;
                                    cmdInsert.Parameters.Add("@UP", SqlDbType.Money).Value = model.UP;
                                    cmdInsert.Parameters.Add("@Cost", SqlDbType.Money).Value = model.Cost;
                                    cmdInsert.Parameters.Add("@VAT", SqlDbType.Money).Value = model.VAT;
                                    cmdInsert.Parameters.Add("@ActDisct", SqlDbType.Money).Value = model.ActDisct;
                                    cmdInsert.Parameters.Add("@PDisct", SqlDbType.Money).Value = model.PDisct;
                                    cmdInsert.Parameters.Add("@UM", SqlDbType.VarChar).Value = model.UM;
                                    cmdInsert.Parameters.Add("@RowNum", SqlDbType.Int).Value = intRowNum++;
                                    cmdInsert.Parameters.Add("@Aqty", SqlDbType.Money).Value = model.Aqty;
                                    cmdInsert.Parameters.Add("@Rqty", SqlDbType.Money).Value = model.Rqty;
                                    cmdInsert.Parameters.Add("@CancelItem", SqlDbType.Bit).Value = model.CancelItem;
                                    cmdInsert.Parameters.Add("@D1", SqlDbType.Money).Value = model.D1;
                                    cmdInsert.Parameters.Add("@D2", SqlDbType.Money).Value = model.D2;
                                    cmdInsert.Parameters.Add("@D3", SqlDbType.Money).Value = model.D3;

                                    await cmdInsert.ExecuteNonQueryAsync();
                                }
                            }

                            // Commit if all succeed
                            transaction.Commit();
                            return Ok("OK");
                        }
                        catch (Exception ex)
                        {
                            // Rollback if any fails
                            transaction.Rollback();
                            return StatusCode(StatusCodes.Status500InternalServerError,
                                new { message = "Transaction failed", error = ex.Message });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Unexpected error", error = ex.Message });
            }
        }

        [HttpPut]
        [Route("UpdatePO")]
        public async Task<IActionResult> UpdatePO([FromBody] ModeltblPO1 model)
        {
            if (model == null || string.IsNullOrEmpty(model.IC))
            {
                return BadRequest(new { message = "Invalid payload" });
            }

            try
            {
                using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    await connection.OpenAsync();

                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // 1. Update tblPO1
                            string sqlUpdatePO1 = @"UPDATE tblPO1 
                                SET TDate = @TDate, 
                                    Reference = @Reference, 
                                    ControlNo = @ControlNo, 
                                    Remarks = @Remarks, 
                                    Term = @Term, 
                                    PercentDisct = @PercentDisct 
                                WHERE RTRIM(LTRIM(IC)) = RTRIM(LTRIM(@IC))";

                            using (var cmdPO1 = new SqlCommand(sqlUpdatePO1, connection, transaction))
                            {
                                cmdPO1.Parameters.Add("@TDate", SqlDbType.DateTime).Value = model.TDate ?? (object)DBNull.Value;
                                cmdPO1.Parameters.Add("@Reference", SqlDbType.VarChar).Value = model.Reference ?? (object)DBNull.Value;
                                cmdPO1.Parameters.Add("@ControlNo", SqlDbType.VarChar).Value = model.ControlNo ?? (object)DBNull.Value;
                                cmdPO1.Parameters.Add("@Remarks", SqlDbType.VarChar).Value = model.Remarks ?? (object)DBNull.Value;
                                cmdPO1.Parameters.Add("@Term", SqlDbType.Int).Value = model.Term ?? (object)DBNull.Value;
                                cmdPO1.Parameters.Add("@PercentDisct", SqlDbType.Money).Value = model.PercentDisct ?? 0;
                                cmdPO1.Parameters.Add("@IC", SqlDbType.VarChar).Value = model.IC?.Trim();

                                await cmdPO1.ExecuteNonQueryAsync();
                            }

                            // 2. Update tblPOSignatories
                            if (model.ModelSignatories != null && model.ModelSignatories.Count > 0)
                            {
                                string sqlUpdateSignatories = @"UPDATE tblPOSignatories 
                                    SET PSID = @PSID, 
                                        ASID = @ASID, 
                                        RVID = @RVID, 
                                        RCID = @RCID 
                                    WHERE RTRIM(LTRIM(IC)) = RTRIM(LTRIM(@IC))";

                                var sig = model.ModelSignatories[0];
                                using (var cmdSig = new SqlCommand(sqlUpdateSignatories, connection, transaction))
                                {
                                    cmdSig.Parameters.Add("@PSID", SqlDbType.VarChar).Value = sig.PSID ?? (object)DBNull.Value;
                                    cmdSig.Parameters.Add("@ASID", SqlDbType.VarChar).Value = sig.ASID ?? (object)DBNull.Value;
                                    cmdSig.Parameters.Add("@RVID", SqlDbType.VarChar).Value = sig.RVID ?? (object)DBNull.Value;
                                    cmdSig.Parameters.Add("@RCID", SqlDbType.VarChar).Value = sig.RCID ?? (object)DBNull.Value;
                                    cmdSig.Parameters.Add("@IC", SqlDbType.VarChar).Value = model.IC?.Trim();

                                    await cmdSig.ExecuteNonQueryAsync();
                                }
                            }

                            // 3. Delete existing lines from tblPO2
                            string sqlDeletePO2 = "DELETE FROM tblPO2 WHERE RTRIM(LTRIM(IC)) = RTRIM(LTRIM(@IC))";
                            using (var cmdDelete = new SqlCommand(sqlDeletePO2, connection, transaction))
                            {
                                cmdDelete.Parameters.Add("@IC", SqlDbType.VarChar).Value = model.IC?.Trim();
                                await cmdDelete.ExecuteNonQueryAsync();
                            }

                            // 4. Insert new lines into tblPO2
                            if (model.SubModeltblPO2 != null && model.SubModeltblPO2.Count > 0)
                            {
                                int intRowNum = 1;
                                string sqlInsertPO2 = @"INSERT INTO tblPO2 
                                    (IC, StockNumber, PIn, UP, Cost, VAT, ActDisct, PDisct, UM, RowNum, Aqty, Rqty, CancelItem, D1, D2, D3, LineRemarks) 
                                    VALUES (@IC, @StockNumber, @PIn, @UP, @Cost, @VAT, @ActDisct, @PDisct, @UM, @RowNum, @Aqty, @Rqty, @CancelItem, @D1, @D2, @D3, @LineRemarks)";

                                foreach (var item in model.SubModeltblPO2)
                                {
                                    using (var cmdInsert = new SqlCommand(sqlInsertPO2, connection, transaction))
                                    {
                                        cmdInsert.Parameters.Add("@IC", SqlDbType.VarChar).Value = model.IC;
                                        cmdInsert.Parameters.Add("@StockNumber", SqlDbType.VarChar).Value = item.StockNumber ?? (object)DBNull.Value;
                                        cmdInsert.Parameters.Add("@PIn", SqlDbType.Int).Value = item.PIn ?? 0;
                                        cmdInsert.Parameters.Add("@UP", SqlDbType.Money).Value = item.UP ?? 0;
                                        cmdInsert.Parameters.Add("@Cost", SqlDbType.Money).Value = item.Cost ?? 0;
                                        cmdInsert.Parameters.Add("@VAT", SqlDbType.Money).Value = item.VAT ?? 0;
                                        cmdInsert.Parameters.Add("@ActDisct", SqlDbType.Money).Value = item.ActDisct ?? 0;
                                        cmdInsert.Parameters.Add("@PDisct", SqlDbType.Money).Value = item.PDisct ?? 0;
                                        cmdInsert.Parameters.Add("@UM", SqlDbType.VarChar).Value = item.UM ?? (object)DBNull.Value;
                                        cmdInsert.Parameters.Add("@RowNum", SqlDbType.Int).Value = intRowNum++;
                                        
                                        int itemRqty = item.Rqty ?? (item.PIn ?? 0);
                                        int itemAqty = item.Aqty ?? (item.PIn ?? 0);
                                        
                                        cmdInsert.Parameters.Add("@Aqty", SqlDbType.Money).Value = itemAqty;
                                        cmdInsert.Parameters.Add("@Rqty", SqlDbType.Money).Value = itemRqty;
                                        cmdInsert.Parameters.Add("@CancelItem", SqlDbType.Bit).Value = item.CancelItem ?? false;
                                        cmdInsert.Parameters.Add("@D1", SqlDbType.Money).Value = item.D1 ?? 0;
                                        cmdInsert.Parameters.Add("@D2", SqlDbType.Money).Value = item.D2 ?? 0;
                                        cmdInsert.Parameters.Add("@D3", SqlDbType.Money).Value = item.D3 ?? 0;
                                        cmdInsert.Parameters.Add("@LineRemarks", SqlDbType.VarChar).Value = item.LineRemarks ?? (object)DBNull.Value;

                                        await cmdInsert.ExecuteNonQueryAsync();
                                    }
                                }
                            }

                            string sqlLogUpdate = "INSERT INTO tblUpdateHistory (IC, UserCode) VALUES (@IC, @UserCode)";
                            using (var cmdLogUpdate = new SqlCommand(sqlLogUpdate, connection, transaction))
                            {
                                cmdLogUpdate.Parameters.Add("@IC", SqlDbType.VarChar).Value = model.IC.Trim();
                                cmdLogUpdate.Parameters.Add("@UserCode", SqlDbType.VarChar).Value = model.UserCode?.Trim() ?? "";
                                await cmdLogUpdate.ExecuteNonQueryAsync();
                            }

                            transaction.Commit();
                            return Ok("OK");
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            return StatusCode(StatusCodes.Status500InternalServerError,
                                new { message = "Transaction failed", error = ex.Message });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Unexpected error", error = ex.Message });
            }
        }

        [HttpDelete]
        [Route("DeletePO2Item")]
        public async Task<IActionResult> DeletePO2Item([FromQuery] string strIC, [FromQuery] int intRowNum)
        {
            if (string.IsNullOrEmpty(strIC))
            {
                return BadRequest(new { message = "Invalid IC" });
            }

            try
            {
                using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    await connection.OpenAsync();
                    string sqlDelete = "DELETE FROM tblPO2 WHERE RTRIM(LTRIM(IC)) = RTRIM(LTRIM(@IC)) AND RowNum = @RowNum";
                    using (var cmd = new SqlCommand(sqlDelete, connection))
                    {
                        cmd.Parameters.Add("@IC", SqlDbType.VarChar).Value = strIC.Trim();
                        cmd.Parameters.Add("@RowNum", SqlDbType.Int).Value = intRowNum;

                        int rowsAffected = await cmd.ExecuteNonQueryAsync();
                        if (rowsAffected > 0)
                        {
                            return Ok("OK");
                        }
                        return NotFound("Item not found");
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Delete failed", error = ex.Message });
            }
        }

        [HttpGet]
        [Route("GetModeltblMain1")]
        public async Task<IActionResult> GetModeltblMain1([FromQuery] string strIC)
        {
            if (string.IsNullOrEmpty(strIC))
            {
                return BadRequest(new { message = "Invalid IC" });
            }

            try
            {
                using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    await connection.OpenAsync();
                    
                    string sqlSelect = "";
                    if (strIC.StartsWith("PO"))
                    {
                        sqlSelect = @"SELECT IC, DocNum, Voucher, UserCode, TDate, NULL AS VDate, Reference, 
                                             ControlNo, Term, NULL AS CheckNo, 0.0 AS CAmount, Remarks, NULL AS ASMCode, NULL AS CollectCode, 
                                             NULL AS DE, NULL AS CreditSales, NULL AS CheckPayment, NULL AS SONumber, CNCode, NULL AS PONumber, NULL AS MopCode, NULL AS WHCode, Void 
                                      FROM tblPO1 
                                      WHERE RTRIM(LTRIM(IC)) = RTRIM(LTRIM(@IC))";
                    }
                    else if (strIC.StartsWith("AI"))
                    {
                        sqlSelect = @"SELECT IC, DocNum, Voucher, UserCode, TDate, NULL AS VDate, Reference, 
                                             NULL AS ControlNo, NULL AS Term, NULL AS CheckNo, 0.0 AS CAmount, Remarks, NULL AS ASMCode, NULL AS CollectCode, 
                                             NULL AS DE, NULL AS CreditSales, NULL AS CheckPayment, NULL AS SONumber, CNCode, NULL AS PONumber, NULL AS MopCode, WHCode, Void 
                                      FROM tblMain4 
                                      WHERE RTRIM(LTRIM(IC)) = RTRIM(LTRIM(@IC))";
                    }
                    else
                    {
                        sqlSelect = @"SELECT IC, DocNum, Voucher, UserCode, TDate, VDate, Reference, 
                                             ControlNo, Term, CheckNo, CAmount, Remarks, ASMCode, CollectCode, 
                                             DE, CreditSales, CheckPayment, SONumber, CNCode, PONumber, MopCode, NULL AS WHCode, Void 
                                      FROM tblMain1 
                                      WHERE RTRIM(LTRIM(IC)) = RTRIM(LTRIM(@IC))";
                    }

                    using (var cmd = new SqlCommand(sqlSelect, connection))
                    {
                        cmd.Parameters.Add("@IC", SqlDbType.VarChar).Value = strIC.Trim();
                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                var model = new ClsModelTblMain1
                                {
                                    IC = reader["IC"].ToString()?.Trim(),
                                    DocNum = reader["DocNum"].ToString()?.Trim(),
                                    Voucher = reader["Voucher"].ToString()?.Trim(),
                                    UserCode = reader["UserCode"].ToString()?.Trim(),
                                    TDate = reader["TDate"] != DBNull.Value ? Convert.ToDateTime(reader["TDate"]) : null,
                                    VDate = reader["VDate"] != DBNull.Value ? Convert.ToDateTime(reader["VDate"]) : null,
                                    Reference = reader["Reference"].ToString()?.Trim(),
                                    ControlNo = reader["ControlNo"].ToString()?.Trim(),
                                    Term = reader["Term"] != DBNull.Value ? Convert.ToInt32(reader["Term"]) : null,
                                    CheckNo = reader["CheckNo"].ToString()?.Trim(),
                                    CAmount = reader["CAmount"] != DBNull.Value ? Convert.ToDouble(reader["CAmount"]) : null,
                                    Remarks = reader["Remarks"].ToString()?.Trim(),
                                    ASMCode = reader["ASMCode"].ToString()?.Trim(),
                                    CollectCode = reader["CollectCode"].ToString()?.Trim(),
                                    DE = reader["DE"] != DBNull.Value ? Convert.ToDateTime(reader["DE"]) : null,
                                    CreditSales = reader["CreditSales"] != DBNull.Value ? Convert.ToBoolean(reader["CreditSales"]) : null,
                                    CheckPayment = reader["CheckPayment"] != DBNull.Value ? Convert.ToBoolean(reader["CheckPayment"]) : null,
                                    SONumber = reader["SONumber"].ToString()?.Trim(),
                                    CNCode = reader["CNCode"].ToString()?.Trim(),
                                    PONumber = reader["PONumber"].ToString()?.Trim(),
                                    MopCode = reader["MopCode"].ToString()?.Trim(),
                                    WHCode = reader["WHCode"] != DBNull.Value ? reader["WHCode"].ToString()?.Trim() : null,
                                    Void = reader["Void"] != DBNull.Value ? Convert.ToBoolean(reader["Void"]) : (bool?)null,
                                    ModelTblMain2 = new List<ClsModelTblMain2>(),
                                    ModelTblMain3 = new List<ClsModelTblMain3>()
                                };

                                reader.Close();

                                string sqlSelectItems = "";
                                if (strIC.StartsWith("PO"))
                                {
                                    sqlSelectItems = @"SELECT m2.IC, m2.StockNumber, m2.PIn, 0 AS POut, m2.UP, m2.Cost, m2.VAT, m2.ActDisct, m2.PDisct, 
                                                              '' AS WHCode, m2.UM, m2.RowNum, 0 AS OrderQty, m2.D1, m2.D2, m2.D3,
                                                              s.StockDesc
                                                       FROM tblPO2 m2
                                                       LEFT JOIN tblStocks s ON m2.StockNumber = s.StockNumber
                                                       WHERE RTRIM(LTRIM(m2.IC)) = RTRIM(LTRIM(@IC))
                                                       ORDER BY m2.RowNum";
                                }
                                else if (strIC.StartsWith("AI"))
                                {
                                    sqlSelectItems = @"SELECT m2.IC, m2.StockNumber, m2.AQty AS PIn, 0 AS POut, 0.0 AS UP, 0.0 AS Cost, 0.0 AS VAT, 0.0 AS ActDisct, 0.0 AS PDisct, 
                                                              '' AS WHCode, m2.UM, m2.RowNum, 0 AS OrderQty, 0.0 AS D1, 0.0 AS D2, 0.0 AS D3,
                                                              s.StockDesc
                                                       FROM tblMain5 m2
                                                       LEFT JOIN tblStocks s ON m2.StockNumber = s.StockNumber
                                                       WHERE RTRIM(LTRIM(m2.IC)) = RTRIM(LTRIM(@IC))
                                                       ORDER BY m2.RowNum";
                                }
                                else
                                {
                                    sqlSelectItems = @"SELECT m2.IC, m2.StockNumber, m2.PIn, m2.POut, m2.UP, m2.Cost, m2.VAT, m2.ActDisct, m2.PDisct, 
                                                              m2.WHCode,  m2.UM, m2.RowNum, m2.OrderQty, m2.D1, m2.D2, m2.D3,
                                                              s.StockDesc
                                                       FROM tblMain2 m2
                                                       LEFT JOIN tblStocks s ON m2.StockNumber = s.StockNumber
                                                       WHERE RTRIM(LTRIM(m2.IC)) = RTRIM(LTRIM(@IC))
                                                       ORDER BY m2.RowNum";
                                }

                                using (var cmdItems = new SqlCommand(sqlSelectItems, connection))
                                {
                                    cmdItems.Parameters.Add("@IC", SqlDbType.VarChar).Value = strIC.Trim();
                                    using (var readerItems = await cmdItems.ExecuteReaderAsync())
                                    {
                                        while (await readerItems.ReadAsync())
                                        {
                                            model.ModelTblMain2.Add(new ClsModelTblMain2
                                            {
                                                IC = readerItems["IC"].ToString()?.Trim(),
                                                StockNumber = readerItems["StockNumber"].ToString()?.Trim(),
                                                PIn = readerItems["PIn"] != DBNull.Value ? Convert.ToInt32(readerItems["PIn"]) : (int?)null,
                                                POut = readerItems["POut"] != DBNull.Value ? Convert.ToInt32(readerItems["POut"]) : (int?)null,
                                                UP = readerItems["UP"] != DBNull.Value ? Convert.ToDouble(readerItems["UP"]) : (double?)null,
                                                Cost = readerItems["Cost"] != DBNull.Value ? Convert.ToDouble(readerItems["Cost"]) : (double?)null,
                                                VAT = readerItems["VAT"] != DBNull.Value ? Convert.ToDouble(readerItems["VAT"]) : (double?)null,
                                                ActDisct = readerItems["ActDisct"] != DBNull.Value ? Convert.ToDouble(readerItems["ActDisct"]) : (double?)null,
                                                PDisct = readerItems["PDisct"] != DBNull.Value ? Convert.ToDouble(readerItems["PDisct"]) : (double?)null,
                                                WHCode = readerItems["WHCode"].ToString()?.Trim(),
                                                UM = readerItems["UM"].ToString()?.Trim(),
                                                RowNum = readerItems["RowNum"] != DBNull.Value ? Convert.ToInt32(readerItems["RowNum"]) : (int?)null,
                                                OrderQty = readerItems["OrderQty"] != DBNull.Value ? Convert.ToDouble(readerItems["OrderQty"]) : (double?)null,
                                                D1 = readerItems["D1"] != DBNull.Value ? Convert.ToDouble(readerItems["D1"]) : (double?)null,
                                                D2 = readerItems["D2"] != DBNull.Value ? Convert.ToDouble(readerItems["D2"]) : (double?)null,
                                                D3 = readerItems["D3"] != DBNull.Value ? Convert.ToDouble(readerItems["D3"]) : (double?)null,
                                                StockDesc = readerItems["StockDesc"].ToString()?.Trim()
                                            });
                                        }
                                    }
                                }

                                string sqlSelectAccts = @"SELECT m3.IC, m3.Refer, m3.Debit, m3.Credit, m3.PA, m3.Reconciled, m3.SIT, m3.RowNum, m3.ActRemarks, m3.STCode,
                                                                 COALESCE(a.TitleAcct, 'N/A') AS PAName
                                                          FROM tblMain3 m3
                                                          LEFT JOIN ViewSubAccountTitle a ON m3.PA = a.PA
                                                          WHERE RTRIM(LTRIM(m3.IC)) = RTRIM(LTRIM(@IC))
                                                          ORDER BY m3.RowNum";

                                using (var cmdAccts = new SqlCommand(sqlSelectAccts, connection))
                                {
                                    cmdAccts.Parameters.Add("@IC", SqlDbType.VarChar).Value = strIC.Trim();
                                    using (var readerAccts = await cmdAccts.ExecuteReaderAsync())
                                    {
                                        while (await readerAccts.ReadAsync())
                                        {
                                            model.ModelTblMain3.Add(new ClsModelTblMain3
                                            {
                                                IC = readerAccts["IC"].ToString()?.Trim(),
                                                Refer = readerAccts["Refer"].ToString()?.Trim(),
                                                Debit = readerAccts["Debit"] != DBNull.Value ? Convert.ToDouble(readerAccts["Debit"]) : (double?)null,
                                                Credit = readerAccts["Credit"] != DBNull.Value ? Convert.ToDouble(readerAccts["Credit"]) : (double?)null,
                                                PA = readerAccts["PA"].ToString()?.Trim(),
                                                Reconciled = readerAccts["Reconciled"] != DBNull.Value ? Convert.ToBoolean(readerAccts["Reconciled"]) : (bool?)null,
                                                SIT = readerAccts["SIT"] != DBNull.Value ? Convert.ToBoolean(readerAccts["SIT"]) : (bool?)null,
                                                RowNum = readerAccts["RowNum"] != DBNull.Value ? Convert.ToInt32(readerAccts["RowNum"]) : (int?)null,
                                                ActRemarks = readerAccts["ActRemarks"].ToString()?.Trim(),
                                                STCode = readerAccts["STCode"].ToString()?.Trim(),
                                                PAName = readerAccts["PAName"].ToString()?.Trim()
                                            });
                                        }
                                    }
                                }

                                if (string.IsNullOrEmpty(model.WHCode) && model.ModelTblMain2 != null && model.ModelTblMain2.Count > 0)
                                {
                                    model.WHCode = model.ModelTblMain2[0].WHCode;
                                }

                                return Ok(model);
                            }
                            return NotFound(new { message = "Voucher not found" });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Failed to retrieve voucher", error = ex.Message });
            }
        }

        [HttpPut]
        [Route("UpdateModeltblMain1")]
        public async Task<IActionResult> UpdateModeltblMain1([FromBody] ClsModelTblMain1 model)
        {
            if (model == null || string.IsNullOrEmpty(model.IC))
            {
                return BadRequest(new { message = "Invalid payload" });
            }

            try
            {
                using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    await connection.OpenAsync();

                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            if (model.Voucher == "PO")
                            {
                                string sqlUpdate = @"UPDATE tblPO1 
                                     SET TDate = @TDate, 
                                         Reference = @Reference, 
                                         ControlNo = @ControlNo, 
                                         Remarks = @Remarks, 
                                         Term = @Term 
                                     WHERE RTRIM(LTRIM(IC)) = RTRIM(LTRIM(@IC))";

                                 using (var cmd = new SqlCommand(sqlUpdate, connection, transaction))
                                 {
                                     cmd.Parameters.Add("@TDate", SqlDbType.DateTime).Value = model.TDate ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@Reference", SqlDbType.VarChar).Value = model.Reference ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@ControlNo", SqlDbType.VarChar).Value = model.ControlNo ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@Remarks", SqlDbType.VarChar).Value = model.Remarks ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@Term", SqlDbType.Int).Value = model.Term ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@IC", SqlDbType.VarChar).Value = model.IC?.Trim();

                                     await cmd.ExecuteNonQueryAsync();
                                 }
                            }
                            else if (model.Voucher == "AI")
                            {
                                string sqlUpdate = @"UPDATE tblMain4 
                                     SET TDate = @TDate, 
                                         Reference = @Reference, 
                                         Remarks = @Remarks, 
                                         WHCode = @WHCode 
                                     WHERE RTRIM(LTRIM(IC)) = RTRIM(LTRIM(@IC))";

                                 using (var cmd = new SqlCommand(sqlUpdate, connection, transaction))
                                 {
                                     cmd.Parameters.Add("@TDate", SqlDbType.DateTime).Value = model.TDate ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@Reference", SqlDbType.VarChar).Value = model.Reference ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@Remarks", SqlDbType.VarChar).Value = model.Remarks ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@WHCode", SqlDbType.VarChar).Value = model.WHCode ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@IC", SqlDbType.VarChar).Value = model.IC?.Trim();

                                     await cmd.ExecuteNonQueryAsync();
                                 }
                            }
                            else
                            {
                                string sqlUpdate = @"UPDATE tblMain1 
                                     SET TDate = @TDate, 
                                         VDate = @VDate, 
                                         Reference = @Reference, 
                                         ControlNo = @ControlNo, 
                                         Remarks = @Remarks, 
                                         Term = @Term, 
                                         CheckNo = @CheckNo, 
                                         CAmount = @CAmount, 
                                         ASMCode = @ASMCode, 
                                         CollectCode = @CollectCode, 
                                         CreditSales = @CreditSales, 
                                         CheckPayment = @CheckPayment, 
                                         SONumber = @SONumber, 
                                         PONumber = @PONumber, 
                                         MopCode = @MopCode 
                                     WHERE RTRIM(LTRIM(IC)) = RTRIM(LTRIM(@IC))";

                                 using (var cmd = new SqlCommand(sqlUpdate, connection, transaction))
                                 {
                                     cmd.Parameters.Add("@TDate", SqlDbType.Date).Value = model.TDate ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@VDate", SqlDbType.Date).Value = model.VDate ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@Reference", SqlDbType.VarChar).Value = model.Reference ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@ControlNo", SqlDbType.VarChar).Value = model.ControlNo ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@Remarks", SqlDbType.VarChar).Value = model.Remarks ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@Term", SqlDbType.Int).Value = model.Term ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@CheckNo", SqlDbType.VarChar).Value = model.CheckNo ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@CAmount", SqlDbType.Money).Value = model.CAmount ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@ASMCode", SqlDbType.VarChar).Value = model.ASMCode ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@CollectCode", SqlDbType.VarChar).Value = model.CollectCode ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@CreditSales", SqlDbType.Bit).Value = model.CreditSales ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@CheckPayment", SqlDbType.Bit).Value = model.CheckPayment ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@SONumber", SqlDbType.VarChar).Value = model.SONumber ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@PONumber", SqlDbType.VarChar).Value = model.PONumber ?? (object)DBNull.Value;
                                     cmd.Parameters.Add("@MopCode", SqlDbType.VarChar).Value = model.MopCode ?? "000";
                                     cmd.Parameters.Add("@IC", SqlDbType.VarChar).Value = model.IC?.Trim();

                                     await cmd.ExecuteNonQueryAsync();
                                 }

                                if (!string.IsNullOrEmpty(model.WHCode))
                                {
                                    string sqlUpdateWH = @"UPDATE tblMain2 
                                                           SET WHCode = @WHCode 
                                                           WHERE RTRIM(LTRIM(IC)) = RTRIM(LTRIM(@IC))";
                                    using (var cmdWH = new SqlCommand(sqlUpdateWH, connection, transaction))
                                    {
                                        cmdWH.Parameters.Add("@WHCode", SqlDbType.VarChar).Value = model.WHCode.Trim();
                                        cmdWH.Parameters.Add("@IC", SqlDbType.VarChar).Value = model.IC.Trim();
                                        await cmdWH.ExecuteNonQueryAsync();
                                    }
                                }
                            }

                            string sqlLogUpdate = "INSERT INTO tblUpdateHistory (IC, UserCode) VALUES (@IC, @UserCode)";
                            using (var cmdLogUpdate = new SqlCommand(sqlLogUpdate, connection, transaction))
                            {
                                cmdLogUpdate.Parameters.Add("@IC", SqlDbType.VarChar).Value = model.IC.Trim();
                                cmdLogUpdate.Parameters.Add("@UserCode", SqlDbType.VarChar).Value = model.UserCode?.Trim() ?? "";
                                await cmdLogUpdate.ExecuteNonQueryAsync();
                            }

                            transaction.Commit();
                            return Ok("OK");
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            return StatusCode(StatusCodes.Status500InternalServerError,
                                new { message = "Transaction failed", error = ex.Message });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Unexpected error", error = ex.Message });
            }
        }

        [HttpGet]
        [Route("GetVoucherEditList")]
        public async Task<IActionResult> GetVoucherEditList([FromQuery] string strURICNCode, [FromQuery] string strVoucher = null, [FromQuery] string strSearch = null)
        {
            if (string.IsNullOrEmpty(strURICNCode))
            {
                return BadRequest(new { message = "Invalid CNCode" });
            }

            try
            {
                var list = new List<object>();
                using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    await connection.OpenAsync();
                    
                    string sqlSelect = "";
                    if (strVoucher == "PO")
                    {
                        sqlSelect = @"SELECT  m1.IC, m1.DocNum, m1.TDate, m1.Voucher, m1.Reference, 0.0 AS CAmount, m1.ControlNo, m1.Void,
                                                     COALESCE(c.CustName, 'N/A') AS CustName
                                             FROM tblPO1 m1
                                             LEFT JOIN tblCustomer c ON m1.ControlNo = c.ControlNo AND m1.CNCode = c.CNCode
                                             WHERE m1.CNCode = @CNCode AND m1.Void = 0";
                    }
                    else if (strVoucher == "AI")
                    {
                        sqlSelect = @"SELECT m1.IC, m1.DocNum, m1.TDate, m1.Voucher, m1.Reference, 0.0 AS CAmount, '' AS ControlNo, m1.Void,
                                                     'INTERNAL' AS CustName
                                             FROM tblMain4 m1
                                             WHERE m1.CNCode = @CNCode AND m1.Void = 0";
                    }
                    else
                    {
                        sqlSelect = @"SELECT  m1.IC, m1.DocNum, m1.TDate, m1.Voucher, m1.Reference, m1.CAmount, m1.ControlNo, m1.Void,
                                                     COALESCE(c.CustName, 'N/A') AS CustName
                                             FROM tblMain1 m1
                                             LEFT JOIN tblCustomer c ON m1.ControlNo = c.ControlNo AND m1.CNCode = c.CNCode
                                             WHERE m1.CNCode = @CNCode AND m1.Void = 0";
                    }

                    if (!string.IsNullOrEmpty(strVoucher))
                    {
                        sqlSelect += " AND m1.Voucher = @Voucher";
                    }
                    if (!string.IsNullOrEmpty(strSearch))
                    {
                        sqlSelect += " AND (m1.Reference LIKE @Search OR m1.DocNum LIKE @Search)";
                    }

                    sqlSelect += " ORDER BY m1.TDate DESC, m1.DocNum DESC";

                    using (var cmd = new SqlCommand(sqlSelect, connection))
                    {
                        cmd.Parameters.Add("@CNCode", SqlDbType.VarChar).Value = strURICNCode;
                        if (!string.IsNullOrEmpty(strVoucher))
                        {
                            cmd.Parameters.Add("@Voucher", SqlDbType.VarChar).Value = strVoucher;
                        }
                        if (!string.IsNullOrEmpty(strSearch))
                        {
                            cmd.Parameters.Add("@Search", SqlDbType.VarChar).Value = "%" + strSearch.Trim() + "%";
                        }

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                list.Add(new
                                {
                                    IC = reader["IC"].ToString()?.Trim(),
                                    DocNum = reader["DocNum"].ToString()?.Trim(),
                                    TDate = reader["TDate"] != DBNull.Value ? Convert.ToDateTime(reader["TDate"]) : (DateTime?)null,
                                    Voucher = reader["Voucher"].ToString()?.Trim(),
                                    Reference = reader["Reference"].ToString()?.Trim(),
                                    CAmount = reader["CAmount"] != DBNull.Value ? Convert.ToDouble(reader["CAmount"]) : 0.0,
                                    ControlNo = reader["ControlNo"].ToString()?.Trim(),
                                    CustName = reader["CustName"].ToString()?.Trim(),
                                    Void = reader["Void"] != DBNull.Value ? Convert.ToBoolean(reader["Void"]) : false
                                });
                            }
                        }
                    }
                }
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { message = "Failed to retrieve edit list", error = ex.Message });
            }
        }


        [HttpPost]
        [Route("ValidateVoidPasscode")]
        public async Task<IActionResult> ValidateVoidPasscode([FromBody] ValidatePasscodeRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.PassCode) || string.IsNullOrEmpty(request.CNCode))
                return BadRequest(new { valid = false, message = "Invalid request" });

            try
            {
                using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
                await connection.OpenAsync();

                // Query tblVoidPasscode — table created by the user
                string sql = @"SELECT COUNT(*) FROM tblVoidPasscode 
                               WHERE RTRIM(LTRIM(PassCode)) = RTRIM(LTRIM(@PassCode)) 
                                 AND CNCode = @CNCode 
                                 AND IsActive = 1";

                using var cmd = new SqlCommand(sql, connection);
                cmd.Parameters.Add("@PassCode", SqlDbType.VarChar).Value = request.PassCode.Trim();
                cmd.Parameters.Add("@CNCode",   SqlDbType.VarChar).Value = request.CNCode.Trim();

                int count = (int)await cmd.ExecuteScalarAsync();
                if (count > 0)
                    return Ok(new { valid = true });

                return Ok(new { valid = false, message = "Invalid passcode" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { valid = false, message = ex.Message });
            }
        }

        [HttpPut]
        [Route("VoidVoucher")]
        public async Task<IActionResult> VoidVoucher([FromBody] VoidVoucherRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.IC))
                return BadRequest(new { message = "Invalid IC" });

            try
            {
                using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
                await connection.OpenAsync();

                using var transaction = connection.BeginTransaction();
                try
                {
                    string ic = request.IC.Trim();
                    string sql;

                    if (ic.StartsWith("PO", StringComparison.OrdinalIgnoreCase))
                    {
                        sql = "UPDATE tblPO1   SET Void = 1 WHERE RTRIM(LTRIM(IC)) = RTRIM(LTRIM(@IC))";
                    }
                    else if (ic.StartsWith("AI", StringComparison.OrdinalIgnoreCase))
                    {
                        sql = "UPDATE tblMain4 SET Void = 1 WHERE RTRIM(LTRIM(IC)) = RTRIM(LTRIM(@IC))";
                    }
                    else
                    {
                        sql = "UPDATE tblMain1 SET Void = 1 WHERE RTRIM(LTRIM(IC)) = RTRIM(LTRIM(@IC))";
                    }

                    using var cmd = new SqlCommand(sql, connection, transaction);
                    cmd.Parameters.Add("@IC", SqlDbType.VarChar).Value = ic;

                    int rows = await cmd.ExecuteNonQueryAsync();
                    if (rows > 0)
                    {
                        string sqlLog = "INSERT INTO tblVoidHistory (IC, UserCode) VALUES (@IC, @UserCode)";
                        using var cmdLog = new SqlCommand(sqlLog, connection, transaction);
                        cmdLog.Parameters.Add("@IC", SqlDbType.VarChar).Value = ic;
                        cmdLog.Parameters.Add("@UserCode", SqlDbType.VarChar).Value = request.UserCode?.Trim() ?? "";
                        await cmdLog.ExecuteNonQueryAsync();

                        transaction.Commit();
                        return Ok(new { message = "Voucher voided successfully" });
                    }

                    transaction.Rollback();
                    return NotFound(new { message = "Voucher not found" });
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    return StatusCode(500, new { message = "Failed to void voucher: " + ex.Message });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [HttpGet]
        [Route("GetVoidHistoryReport")]
        public async Task<IActionResult> GetVoidHistoryReport(string cnCode, string voucherType, string? searchText = null)
        {
            var list = new List<ModelVoidHistoryReport>();
            try
            {
                string masterTable = "tblMain1";
                if (voucherType == "PO") masterTable = "tblPO1";
                else if (voucherType == "SO") masterTable = "tblMain6";
                else if (voucherType == "AI") masterTable = "tblMain4";

                using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
                await connection.OpenAsync();

                string sql = $@"
                    SELECT 
                        {masterTable}.IC, 
                        {masterTable}.DocNum, 
                        {masterTable}.Reference, 
                        @Voucher AS Voucher, 
                        {masterTable}.TDate,
                        tblVoidHistory.VoidDate, 
                        tblUser.UserName, 
                        tblUser.CompleteName
                    FROM tblVoidHistory
                    INNER JOIN {masterTable} ON RTRIM(LTRIM(tblVoidHistory.IC)) = RTRIM(LTRIM({masterTable}.IC))
                    INNER JOIN tblUser ON RTRIM(LTRIM(tblVoidHistory.UserCode)) = RTRIM(LTRIM(tblUser.UserCode))
                    WHERE {masterTable}.CNCode = @CNCode
                      AND (@Search IS NULL OR @Search = '' OR {masterTable}.DocNum LIKE '%' + @Search + '%' OR {masterTable}.Reference LIKE '%' + @Search + '%')
                    ORDER BY tblVoidHistory.VoidDate DESC";

                using var cmd = new SqlCommand(sql, connection);
                cmd.Parameters.Add("@CNCode", SqlDbType.VarChar).Value = cnCode.Trim();
                cmd.Parameters.Add("@Voucher", SqlDbType.VarChar).Value = voucherType.Trim();
                cmd.Parameters.Add("@Search", SqlDbType.VarChar).Value = string.IsNullOrEmpty(searchText) ? (object)DBNull.Value : searchText.Trim();

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new ModelVoidHistoryReport
                    {
                        IC = reader["IC"].ToString(),
                        DocNum = reader["DocNum"].ToString(),
                        Reference = reader["Reference"].ToString(),
                        Voucher = reader["Voucher"].ToString(),
                        TDate = reader["TDate"] != DBNull.Value ? Convert.ToDateTime(reader["TDate"]) : (DateTime?)null,
                        VoidDate = reader["VoidDate"] != DBNull.Value ? Convert.ToDateTime(reader["VoidDate"]) : (DateTime?)null,
                        UserName = reader["UserName"].ToString(),
                        CompleteName = reader["CompleteName"].ToString()
                    });
                }

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to load void history", error = ex.Message });
            }
        }

        [HttpGet]
        [Route("GetUpdateHistoryReport")]
        public async Task<IActionResult> GetUpdateHistoryReport(string cnCode, string voucherType, string? searchText = null)
        {
            var list = new List<ModelUpdateHistoryReport>();
            try
            {
                string masterTable = "tblMain1";
                if (voucherType == "PO") masterTable = "tblPO1";
                else if (voucherType == "SO") masterTable = "tblMain6";
                else if (voucherType == "AI") masterTable = "tblMain4";

                using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
                await connection.OpenAsync();

                string sql = $@"
                    SELECT 
                        {masterTable}.IC, 
                        {masterTable}.DocNum, 
                        {masterTable}.Reference, 
                        @Voucher AS Voucher, 
                        {masterTable}.TDate,
                        tblUpdateHistory.UpdateDate, 
                        tblUser.UserName, 
                        tblUser.CompleteName
                    FROM tblUpdateHistory
                    INNER JOIN {masterTable} ON RTRIM(LTRIM(tblUpdateHistory.IC)) = RTRIM(LTRIM({masterTable}.IC))
                    INNER JOIN tblUser ON RTRIM(LTRIM(tblUpdateHistory.UserCode)) = RTRIM(LTRIM(tblUser.UserCode))
                    WHERE {masterTable}.CNCode = @CNCode
                      AND (@Search IS NULL OR @Search = '' OR {masterTable}.DocNum LIKE '%' + @Search + '%' OR {masterTable}.Reference LIKE '%' + @Search + '%')
                    ORDER BY tblUpdateHistory.UpdateDate DESC";

                using var cmd = new SqlCommand(sql, connection);
                cmd.Parameters.Add("@CNCode", SqlDbType.VarChar).Value = cnCode.Trim();
                cmd.Parameters.Add("@Voucher", SqlDbType.VarChar).Value = voucherType.Trim();
                cmd.Parameters.Add("@Search", SqlDbType.VarChar).Value = string.IsNullOrEmpty(searchText) ? (object)DBNull.Value : searchText.Trim();

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new ModelUpdateHistoryReport
                    {
                        IC = reader["IC"].ToString(),
                        DocNum = reader["DocNum"].ToString(),
                        Reference = reader["Reference"].ToString(),
                        Voucher = reader["Voucher"].ToString(),
                        TDate = reader["TDate"] != DBNull.Value ? Convert.ToDateTime(reader["TDate"]) : (DateTime?)null,
                        UpdateDate = reader["UpdateDate"] != DBNull.Value ? Convert.ToDateTime(reader["UpdateDate"]) : (DateTime?)null,
                        UserName = reader["UserName"].ToString(),
                        CompleteName = reader["CompleteName"].ToString()
                    });
                }

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Failed to load update history", error = ex.Message });
            }



        }


        [HttpGet]
        [Route("GetVoucherHistory")]
        public async Task<IActionResult> GetVoucherHistory(
       [FromQuery] string strURICNCode,
       [FromQuery] string strVoucher = null,
       [FromQuery] string strSearch = null)
        {
            if (string.IsNullOrWhiteSpace(strURICNCode))
            {
                return BadRequest(new { message = "Invalid CNCode" });
            }

            try
            {
                var list = new List<object>();

                using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    await connection.OpenAsync();

                    string tableName = strVoucher switch
                    {
                        "PO" => "tblPO1",
                        "AI" => "tblMain4",
                        "SO" => "tblMain6",
                        _ => "tblMain1"
                    };

                    string sqlSelect = $@"
SELECT
    tblUser.CompleteName,
    {tableName}.DocNum,
    {tableName}.Voucher,
    {tableName}.Reference,
    {tableName}.IC
FROM {tableName}
INNER JOIN tblUser
    ON {tableName}.UserCode = tblUser.UserCode
WHERE {tableName}.CNCode = @CNCode
AND {tableName}.Void = 0";

                    if (!string.IsNullOrWhiteSpace(strVoucher))
                    {
                        sqlSelect += $" AND {tableName}.Voucher = @Voucher";
                    }

                    if (!string.IsNullOrWhiteSpace(strSearch))
                    {
                        sqlSelect += $@"
    AND (
        {tableName}.Reference LIKE @Search
        OR {tableName}.DocNum LIKE @Search
        OR tblUser.CompleteName LIKE @Search
    )";
                    }

                    sqlSelect += $" ORDER BY {tableName}.DocNum DESC";

                    using (var cmd = new SqlCommand(sqlSelect, connection))
                    {
                        cmd.Parameters.Add("@CNCode", SqlDbType.VarChar).Value = strURICNCode;

                        if (!string.IsNullOrWhiteSpace(strVoucher))
                        {
                            cmd.Parameters.Add("@Voucher", SqlDbType.VarChar).Value = strVoucher;
                        }

                        if (!string.IsNullOrWhiteSpace(strSearch))
                        {
                            cmd.Parameters.Add("@Search", SqlDbType.VarChar).Value = $"%{strSearch.Trim()}%";
                        }

                        using (var reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                list.Add(new
                                {
                                    CompleteName = reader["CompleteName"].ToString()?.Trim(),
                                    DocNum = reader["DocNum"].ToString()?.Trim(),
                                    Voucher = reader["Voucher"].ToString()?.Trim(),
                                    Reference = reader["Reference"].ToString()?.Trim()
                                });
                            }
                        }
                    }
                }

                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new
                    {
                        message = "Failed to retrieve voucher history.",
                        error = ex.Message
                    });
            }
        }
    }
}
