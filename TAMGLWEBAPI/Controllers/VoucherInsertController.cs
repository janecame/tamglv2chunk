using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics;

namespace TAMGLWebAPI.Controllers
{
    [ApiController]
    public class VoucherInsert : Controller
    {
        SqlTransaction mytransaction;

        SqlConnection myconnection;
        SqlCommand mycommand, mycommanddgv3;
        SqlDataReader dr;
        ClsFrancisVarious ClsFrancisVarious1 = new ClsFrancisVarious();
        //string strStatus = "A";

        [HttpPost]
        [Route("API/WEBAPI/InsertModeltblMain1")]
        public async Task<string> InsertModeltblMain1(ClsModelTblMain1 ClsModelTblMain11)
        {
            const int maxRetryCount = 5;
            int retryCount = 0;

            while (retryCount <= maxRetryCount)
            {
                myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
                await myconnection.OpenAsync();
                mytransaction = myconnection.BeginTransaction(IsolationLevel.Serializable);
                try
                {
                    //mycommand = new SqlCommand($"SELECT Count(*) FROM tblmain1 WHERE Reference ='{ClsModelTblMain11.Reference}' AND Voucher = '{ClsModelTblMain11.Voucher}' ", myconnection, mytransaction);
                    //int count = (int)mycommand.ExecuteScalar();

                    //if(count >= 1)
                    //{
                    //    return "Duplicate Referrence";
                    //}

                    string sqlquery1 = "INSERT INTO tblMain1 (IC, DocNum, Voucher, UserCode, TDate, VDate, Reference," +
                        " ControlNo, Remarks, Term, CheckNo, CAmount, ASMCode, CollectCode, DE, CreditSales," +
                        " CheckPayment, SONumber, CNCode, PONumber,MopCode)" +
                        " Values (@_IC, @_DocNum, @_Voucher, @_UserCode, @_TDate, @_VDate, @_Reference, @_ControlNo, @_Remarks, @_Term," +
                        " @_CheckNo, @_CAmount, @_ASMCode, @_CollectCode, @_DE, @_CreditSales, @_CheckPayment, @_SONumber," +
                        " @_CNCode, @_PONumber, @_MopCode)";

                    string sqlquery2 = "INSERT INTO tblMain2 (IC, StockNumber,  PIn, POut, UP, Cost, VAT, ActDisct, PDisct," +
                        " WHCode, UM, RowNum, OrderQty, D1, D2, D3)" +
                       " Values (@_IC, @_StockNumber, @_PIn, @_POut, @_UP, @_Cost, @_VAT, @_ActDisct, @_PDisct, @_WHCode, @_UM, @_RowNum," +
                       " @_OrderQty, @_D1, @_D2, @_D3)";

                    string sqlquery3 = "INSERT INTO tblMain3 (IC, Refer, Debit, Credit, PA, Reconciled, SIT, ActRemarks, STCode, RowNum)" +
                        " Values (@_IC, @_Refer, @_Debit, @_Credit, @_PA, @_Reconciled, @_SIT, @_ActRemarks, @_STCode, @_RowNum)";

                    string sqlquery4 = "INSERT INTO tblMainSignatories (IC, PSID, CSID, ASID) VALUES (@IC, @PSID, @CSID, @ASID)";

                    //string sqlquery4 = "INSERT INTO tblCIDR (IC, DRNum, CNCode) VALUES (@_IC, @_DRNum, @_CNCode)";

                    DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime();
                    var autonum = await new ClsAutoNum().GetVoucherAutoNum(ClsModelTblMain11.Voucher, ClsModelTblMain11.CNCode);
                    mycommand = new SqlCommand(sqlquery1, myconnection, mytransaction);
                    mycommand.Parameters.Add("_IC", SqlDbType.VarChar).Value = $"{ClsModelTblMain11.Voucher}{autonum}{ClsModelTblMain11.CNCode}";
                    mycommand.Parameters.Add("_DocNum", SqlDbType.VarChar).Value = autonum;
                    mycommand.Parameters.Add("_Voucher", SqlDbType.VarChar).Value = ClsModelTblMain11.Voucher;
                    mycommand.Parameters.Add("_UserCode", SqlDbType.VarChar).Value = ClsModelTblMain11.UserCode;
                    mycommand.Parameters.Add("_TDate", SqlDbType.Date).Value = ClsModelTblMain11.TDate;
                    mycommand.Parameters.Add("_VDate", SqlDbType.Date).Value = ClsModelTblMain11.VDate;
                    mycommand.Parameters.Add("_Reference", SqlDbType.VarChar).Value = ClsModelTblMain11.Reference;
                    mycommand.Parameters.Add("_ControlNo", SqlDbType.VarChar).Value = ClsModelTblMain11.ControlNo;
                    mycommand.Parameters.Add("_Remarks", SqlDbType.VarChar).Value = ClsModelTblMain11.Remarks;
                    mycommand.Parameters.Add("_Term", SqlDbType.Int).Value = ClsModelTblMain11.Term;
                    mycommand.Parameters.Add("_CheckNo", SqlDbType.VarChar).Value = ClsModelTblMain11.CheckNo;
                    mycommand.Parameters.Add("_CAmount", SqlDbType.Money).Value = ClsModelTblMain11.CAmount;
                    mycommand.Parameters.Add("_ASMCode", SqlDbType.VarChar).Value = ClsModelTblMain11.ASMCode;
                    mycommand.Parameters.Add("_CollectCode", SqlDbType.VarChar).Value = ClsModelTblMain11.CollectCode;
                    mycommand.Parameters.Add("_DE", SqlDbType.DateTime).Value = deDate.ToString("yyyy-MM-dd HH:mm");
                    mycommand.Parameters.Add("_CreditSales", SqlDbType.Bit).Value = ClsModelTblMain11.CreditSales;
                    mycommand.Parameters.Add("_CheckPayment", SqlDbType.Bit).Value = ClsModelTblMain11.CheckPayment;
                    mycommand.Parameters.Add("_SONumber", SqlDbType.VarChar).Value = ClsModelTblMain11.SONumber;
                    mycommand.Parameters.Add("_CNCode", SqlDbType.VarChar).Value = ClsModelTblMain11.CNCode;
                    mycommand.Parameters.Add("_PONumber", SqlDbType.VarChar).Value = ClsModelTblMain11.PONumber;
                    mycommand.Parameters.Add("_MopCode", SqlDbType.VarChar).Value = ClsModelTblMain11.MopCode ?? "000";
/*                    mycommand.Parameters.Add("_PSID", SqlDbType.VarChar).Value = ClsModelTblMain11.PSID ?? "000";
                    mycommand.Parameters.Add("_CSID", SqlDbType.VarChar).Value = ClsModelTblMain11.CSID ?? "000";
                    mycommand.Parameters.Add("_ASID", SqlDbType.VarChar).Value = ClsModelTblMain11.ASID ?? "000";*/

                    await mycommand.ExecuteNonQueryAsync();

                    if (ClsModelTblMain11.ModelTblMain2 != null && ClsModelTblMain11.ModelTblMain2.Count > 0)
                    {
                        int i2 = 0;
                        foreach (var varlist in ClsModelTblMain11.ModelTblMain2)
                        {
                            mycommand = new SqlCommand(sqlquery2, myconnection, mytransaction);
                            mycommand.Parameters.Add("_IC", SqlDbType.VarChar).Value = $"{ClsModelTblMain11.Voucher}{autonum}{ClsModelTblMain11.CNCode}";
                            mycommand.Parameters.Add("_StockNumber", SqlDbType.VarChar).Value = varlist.StockNumber;
                            mycommand.Parameters.Add("_PIn", SqlDbType.Int).Value = varlist.PIn;
                            mycommand.Parameters.Add("_POut", SqlDbType.Int).Value = varlist.POut;
                            mycommand.Parameters.Add("_UP", SqlDbType.Money).Value = varlist.UP;
                            mycommand.Parameters.Add("_Cost", SqlDbType.Money).Value = varlist.Cost;
                            mycommand.Parameters.Add("_VAT", SqlDbType.Money).Value = varlist.VAT;
                            mycommand.Parameters.Add("_ActDisct", SqlDbType.Money).Value = varlist.ActDisct;
                            mycommand.Parameters.Add("_PDisct", SqlDbType.Money).Value = varlist.PDisct;
                            mycommand.Parameters.Add("_WHCode", SqlDbType.VarChar).Value = varlist.WHCode;
                            mycommand.Parameters.Add("_UM", SqlDbType.VarChar).Value = varlist.UM;
                            mycommand.Parameters.Add("_RowNum", SqlDbType.Int).Value = i2++;
                            mycommand.Parameters.Add("_OrderQty", SqlDbType.Int).Value = varlist.OrderQty;
                            mycommand.Parameters.Add("_D1", SqlDbType.Money).Value = varlist.D1;
                            mycommand.Parameters.Add("_D2", SqlDbType.Money).Value = varlist.D2;
                            mycommand.Parameters.Add("_D3", SqlDbType.Money).Value = varlist.D3;
                            await mycommand.ExecuteNonQueryAsync();
                        }
                        if (ClsModelTblMain11.Voucher == "TS")
                        {
                            foreach (var varlist in ClsModelTblMain11.ModelTblMain2)
                            {
                                mycommand = new SqlCommand(sqlquery2, myconnection, mytransaction);
                                mycommand.Parameters.Add("_IC", SqlDbType.VarChar).Value = $"{ClsModelTblMain11.Voucher}{autonum}{ClsModelTblMain11.CNCode}";
                                mycommand.Parameters.Add("_StockNumber", SqlDbType.VarChar).Value = varlist.StockNumber;
                                mycommand.Parameters.Add("_PIn", SqlDbType.Money).Value = varlist.POut;
                                mycommand.Parameters.Add("_POut", SqlDbType.Money).Value = 0;
                                mycommand.Parameters.Add("_UP", SqlDbType.Money).Value = varlist.UP;
                                mycommand.Parameters.Add("_Cost", SqlDbType.Money).Value = varlist.Cost * -1;
                                mycommand.Parameters.Add("_VAT", SqlDbType.Money).Value = varlist.VAT;
                                mycommand.Parameters.Add("_ActDisct", SqlDbType.Money).Value = varlist.ActDisct;
                                mycommand.Parameters.Add("_PDisct", SqlDbType.Money).Value = varlist.PDisct;
                                mycommand.Parameters.Add("_WHCode", SqlDbType.VarChar).Value = varlist.DestWHCode;
                                mycommand.Parameters.Add("_UM", SqlDbType.VarChar).Value = varlist.UM;
                                mycommand.Parameters.Add("_RowNum", SqlDbType.Int).Value = i2++;
                                mycommand.Parameters.Add("_OrderQty", SqlDbType.Int).Value = varlist.OrderQty;
                                mycommand.Parameters.Add("_D1", SqlDbType.Money).Value = varlist.D1;
                                mycommand.Parameters.Add("_D2", SqlDbType.Money).Value = varlist.D2;
                                mycommand.Parameters.Add("_D3", SqlDbType.Money).Value = varlist.D3;
                                await mycommand.ExecuteNonQueryAsync();
                            }
                        }

                        if (ClsModelTblMain11.Voucher == "PD")
                        {
                            foreach (var varlistPD in ClsModelTblMain11.ModelTblMain2)
                            {
                                int varin = int.Parse(varlistPD.PIn.ToString());
                                double varTCost = double.Parse(varlistPD.Cost.ToString());
                                double varTVAT = double.Parse(varlistPD.VAT.ToString());
                                ClsFrancisVarious1.ClsGetProductBasicDetails(varlistPD.StockNumber);
                                string varib = ClsFrancisVarious1.plvarib;
                                string varpiece = ClsFrancisVarious1.plvarpiece;
                                string varUM = varlistPD.UM;
                                ClsFrancisVarious1.ClsPDUCost(varUM, varTCost, varTVAT, varin, int.Parse(varib), int.Parse(varpiece));
                                string varlc = ClsFrancisVarious1.plsUCost;
                                string varvc = ClsFrancisVarious1.plsUVAT;
                                string sqlstatementupdate = "UPDATE tblStocks set UCost=@_UCost, VATAmt=@_VATAmt  WHERE StockNumber ='" + varlistPD.StockNumber + "'";
                                mycommanddgv3 = new SqlCommand(sqlstatementupdate, myconnection, mytransaction);
                                mycommanddgv3.Parameters.Add("_UCost", SqlDbType.Money).Value = varlc;
                                mycommanddgv3.Parameters.Add("_VATAmt", SqlDbType.Money).Value = varvc;
                                await mycommanddgv3.ExecuteNonQueryAsync();
                            }
                        }
                       
                    }

                    if (ClsModelTblMain11.ModeltblSignatories != null
    && ClsModelTblMain11.ModeltblSignatories.Count > 0)
                    {
                        foreach (var s in ClsModelTblMain11.ModeltblSignatories)
                        {
                            mycommand = new SqlCommand(sqlquery4, myconnection, mytransaction);

                            mycommand.Parameters.Add("@IC", SqlDbType.VarChar).Value =
                                $"{ClsModelTblMain11.Voucher}{autonum}{ClsModelTblMain11.CNCode}";

                            mycommand.Parameters.Add("@PSID", SqlDbType.VarChar).Value = s.PSID;
                            mycommand.Parameters.Add("@CSID", SqlDbType.VarChar).Value = s.CSID;
                            mycommand.Parameters.Add("@ASID", SqlDbType.VarChar).Value = s.ASID;

                            await mycommand.ExecuteNonQueryAsync();
                        }
                    }
                    //if (ClsModelTblMain11.Voucher?.Trim().ToUpper() == "CI")
                    //{
                    //    ClsModelTblMain11.ModeltblCIDR ??= new List<ModeltblCIDR>();

                    //    if (ClsModelTblMain11.ModeltblCIDR.Count == 0)
                    //    {
                    //        ClsModelTblMain11.ModeltblCIDR.Add(new ModeltblCIDR());
                    //    }

                    //    foreach (var varlistCIDR in ClsModelTblMain11.ModeltblCIDR)
                    //    {
                    //        var cidrautonum = await new ClsAutoNum().GetCIDRAutoNum(ClsModelTblMain11.CNCode);

                    //        mycommand = new SqlCommand(sqlquery4, myconnection, mytransaction);
                    //        mycommand.Parameters.Add("_IC", SqlDbType.VarChar).Value =
                    //            $"{ClsModelTblMain11.Voucher}{autonum}{ClsModelTblMain11.CNCode}";
                    //        mycommand.Parameters.Add("_DRNum", SqlDbType.VarChar).Value = cidrautonum;
                    //        mycommand.Parameters.Add("_CNCode", SqlDbType.VarChar).Value = ClsModelTblMain11.CNCode;

                    //        await mycommand.ExecuteNonQueryAsync();
                    //    }
                    //}



                    if (ClsModelTblMain11.ModelTblMain3 != null && ClsModelTblMain11.ModelTblMain3.Count > 0)
                    {
                        int i = 0;
                        foreach (var varlist2 in ClsModelTblMain11.ModelTblMain3)
                        {
                            mycommand = new SqlCommand(sqlquery3, myconnection, mytransaction);
                            mycommand.Parameters.Add("_IC", SqlDbType.VarChar).Value = $"{ClsModelTblMain11.Voucher}{autonum}{ClsModelTblMain11.CNCode}";
                            mycommand.Parameters.Add("_Refer", SqlDbType.VarChar).Value = varlist2.Refer;
                            mycommand.Parameters.Add("_Debit", SqlDbType.Money).Value = varlist2.Debit;
                            mycommand.Parameters.Add("_Credit", SqlDbType.Money).Value = varlist2.Credit;
                            mycommand.Parameters.Add("_PA", SqlDbType.VarChar).Value = varlist2.PA;
                            mycommand.Parameters.Add("_Reconciled", SqlDbType.Bit).Value = varlist2.Reconciled;
                            mycommand.Parameters.Add("_SIT", SqlDbType.Bit).Value = varlist2.SIT;
                            mycommand.Parameters.Add("_RowNum", SqlDbType.Int).Value = i++;
                            mycommand.Parameters.Add("_ActRemarks", SqlDbType.VarChar).Value = varlist2.ActRemarks;
                            mycommand.Parameters.Add("_STCode", SqlDbType.VarChar).Value = varlist2.STCode;
                            await mycommand.ExecuteNonQueryAsync();
                        }
                        if (ClsModelTblMain11.Voucher == "MD")
                        {
                            if (ClsModelTblMain11.ModelMDPK != null && ClsModelTblMain11.ModelMDPK.Count > 0)
                            {
                                foreach (var varlist2 in ClsModelTblMain11.ModelMDPK)
                                {

                                    string strIC = varlist2.ExistIC;
                                    int strRowNum = varlist2.ExistRowNum ?? 0;

                                    string sqlstatementMD = "UPDATE tblMain3 SET MDNumber=@_MDNumber WHERE IC ='" + strIC + "' AND RowNum='" + strRowNum + "'";
                                    mycommand = new SqlCommand(sqlstatementMD, myconnection, mytransaction);
                                    mycommand.Parameters.Add("_MDNumber", SqlDbType.VarChar).Value = ClsModelTblMain11.Voucher + autonum + ClsModelTblMain11.CNCode;
                                    mycommand.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                    await mytransaction.CommitAsync();
                    return "OK";
                }
                catch (SqlException ex)
                {
                    mytransaction.Rollback();
                    if (ex.Number == 2627)//code primary key
                    {
                        if (retryCount >= maxRetryCount)
                        {
                            return $"Duplicate Primary Key value {ex.Message.Split('(')[1].Split(')')[0]}. Please try again!";
                            ;

                        }
                        //await Task.Delay(500);
                        retryCount++;
                        //return "2627";
                    }
                    else if (ex.Number == 2628)//truncated
                    {
                        //return ex.Message;
                        return $"! Truncated value {ex.Message.Split('\'')[5]}";
                    }
                    else
                    {
                        return $"! Contact Your Administrator! {ex.Message}";
                    }
                }
                catch (Exception ex)
                {
                    mytransaction.Rollback();
                    return "! Contact Your Administrator!";
                }
                finally
                {
                    await myconnection.CloseAsync();
                }
            }
            return "! Contact Your Administrator!";
        }


        //Jhed PO
        [HttpPost]
        [Route("API/WEBAPI/Voucher/InsertPO1")]
        public async Task<IActionResult> PostVoucherAPV(ModeltblPO1 ModeltblMain11)
        {
            const int MaxRetryCount = 5;
            int RetryCount = 0;
            while (RetryCount <= MaxRetryCount)
            {
                myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
                await myconnection.OpenAsync();
                mytransaction = myconnection.BeginTransaction(IsolationLevel.Serializable);
                try
                {
                    string varDocnum = await new ClsAutoNum().JhedPOAutoNum(ModeltblMain11.Voucher, ModeltblMain11.CNCode);

                    string SqlStatement = "INSERT INTO tblPO1 (IC, DocNum, Voucher, UserCode, TDate, Reference, ControlNo, Remarks, Term, PercentDisct, DE, CNCode, Void, Serve)" +
                                            "Values (@_IC, @_DocNum, @_Voucher, @_UserCode, @_TDate, @_Reference, @_ControlNo, @_Remarks, @_Term, @_PercentDisct, @_DE, @_CNCode, @_Void, @_Serve)";

                    string sqlquery3 = "INSERT INTO tblPOSignatories (IC, PSID, ASID, RVID, RCID) VALUES (@IC, @PSID, @ASID, @RVID, @RCID)";

                    DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime();

                    mycommand = new SqlCommand(SqlStatement, myconnection, mytransaction);
                    mycommand.Parameters.Add("_IC", SqlDbType.VarChar).Value = ModeltblMain11.Voucher + varDocnum + ModeltblMain11.CNCode;
                    mycommand.Parameters.Add("_Voucher", SqlDbType.VarChar).Value = ModeltblMain11.Voucher;
                    mycommand.Parameters.Add("_DocNum", SqlDbType.VarChar).Value = varDocnum;
                    mycommand.Parameters.Add("_UserCode", SqlDbType.VarChar).Value = ModeltblMain11.UserCode;
                    mycommand.Parameters.Add("_TDate", SqlDbType.DateTime).Value = ModeltblMain11.TDate;
                    mycommand.Parameters.Add("_Reference", SqlDbType.VarChar).Value = ModeltblMain11.Reference;
                    mycommand.Parameters.Add("_ControlNo", SqlDbType.VarChar).Value = ModeltblMain11.ControlNo;
                    mycommand.Parameters.Add("_Remarks", SqlDbType.VarChar).Value = ModeltblMain11.Remarks;
                    mycommand.Parameters.Add("_Term", SqlDbType.Int).Value = ModeltblMain11.Term;
                    mycommand.Parameters.Add("_DE", SqlDbType.DateTime).Value = deDate.ToString("yyyy-MM-dd HH:mm");
                    mycommand.Parameters.Add("_CNCode", SqlDbType.VarChar).Value = ModeltblMain11.CNCode;
                    mycommand.Parameters.Add("_Void", SqlDbType.Bit).Value = 0;
                    mycommand.Parameters.Add("_PercentDisct", SqlDbType.Money).Value = ModeltblMain11.PercentDisct;
                    mycommand.Parameters.Add("_Serve", SqlDbType.Bit).Value = 0;
                    await mycommand.ExecuteNonQueryAsync();

                    if (ModeltblMain11.SubModeltblPO2 != null)
                    {
                        if (ModeltblMain11.SubModeltblPO2.Count > 0)
                        {
                            int intRowNum = 1;
                            string sqlstatement2 = "INSERT INTO tblPO2 (IC, StockNumber, PIn, UP, Cost, VAT, ActDisct, PDisct, UM, RowNum,Aqty, Rqty, CancelItem, D1, D2, D3, LineRemarks)" +
                             " Values (@_IC, @_StockNumber, @_PIn, @_UP, @_Cost, @_VAT, @_ActDisct, @_PDisct, @_UM, @_RowNum,@_Aqty, @_Rqty, @_CancelItem, @_D1, @_D2, @_D3, @_LineRemarks)";
                            foreach (var vartblMain2 in ModeltblMain11.SubModeltblPO2)
                            {
                                mycommand = new SqlCommand(sqlstatement2, myconnection, mytransaction);
                                mycommand.Parameters.Add("_IC", SqlDbType.VarChar).Value = ModeltblMain11.Voucher + varDocnum + ModeltblMain11.CNCode;
                                mycommand.Parameters.Add("_StockNumber", SqlDbType.VarChar).Value = vartblMain2.StockNumber;
                                mycommand.Parameters.Add("_PIn", SqlDbType.Money).Value = vartblMain2.PIn;
                                mycommand.Parameters.Add("_UP", SqlDbType.Decimal).Value = vartblMain2.UP;
                                mycommand.Parameters.Add("_Cost", SqlDbType.Decimal).Value = vartblMain2.Cost;
                                mycommand.Parameters.Add("_VAT", SqlDbType.Decimal).Value = vartblMain2.VAT;
                                mycommand.Parameters.Add("_ActDisct", SqlDbType.Decimal).Value = vartblMain2.ActDisct;
                                mycommand.Parameters.Add("_PDisct", SqlDbType.Decimal).Value = vartblMain2.PDisct;
                                mycommand.Parameters.Add("_UM", SqlDbType.VarChar).Value = vartblMain2.UM;
                                mycommand.Parameters.Add("_RowNum", SqlDbType.Int).Value = intRowNum++;
                                mycommand.Parameters.Add("_Aqty", SqlDbType.Money).Value = vartblMain2.PIn;
                                mycommand.Parameters.Add("_Rqty", SqlDbType.Money).Value = vartblMain2.PIn;
                                mycommand.Parameters.Add("_CancelItem", SqlDbType.Bit).Value = 0;
                                mycommand.Parameters.Add("_D1", SqlDbType.Decimal).Value = vartblMain2.D1;
                                mycommand.Parameters.Add("_D2", SqlDbType.Decimal).Value = vartblMain2.D2;
                                mycommand.Parameters.Add("_D3", SqlDbType.Decimal).Value = vartblMain2.D3;
                                //mycommand.Parameters.Add("_BatchNo", SqlDbType.VarChar).Value = vartblMain2.BatchNo;
                                mycommand.Parameters.Add("_LineRemarks", SqlDbType.VarChar).Value = vartblMain2.LineRemarks;

                                await mycommand.ExecuteNonQueryAsync();
                            }

                        }
                    }

                    if (ModeltblMain11.ModelSignatories != null
 && ModeltblMain11.ModelSignatories.Count > 0)
                    {
                        foreach (var s in ModeltblMain11.ModelSignatories)
                        {
                            mycommand = new SqlCommand(sqlquery3, myconnection, mytransaction);

                            mycommand.Parameters.Add("@IC", SqlDbType.VarChar).Value =
                                $"{ModeltblMain11.Voucher}{varDocnum}{ModeltblMain11.CNCode}";

                            mycommand.Parameters.Add("@PSID", SqlDbType.VarChar).Value = s.PSID;
                            //mycommand.Parameters.Add("@CSID", SqlDbType.VarChar).Value = s.CSID;
                            mycommand.Parameters.Add("@ASID", SqlDbType.VarChar).Value = s.ASID;
                            mycommand.Parameters.Add("@RCID", SqlDbType.VarChar).Value = s.RCID;
                            mycommand.Parameters.Add("@RVID", SqlDbType.VarChar).Value = s.RVID;


                            await mycommand.ExecuteNonQueryAsync();
                        }
                    }

                    await mytransaction.CommitAsync();
                    var response = new SaveResponse
                    {
                        Response = "Ok",
                        DocNum = varDocnum
                    };
                    return Ok(response);
                }
                catch (SqlException ex)
                {
                    mytransaction.Rollback();
                    if (ex.Number == 2627)//code primary key
                    {
                        if (RetryCount >= MaxRetryCount)
                        {
                            var response1 = new SaveResponse
                            {
                                Response = $"! Duplicate Primary Key value {ex.Message.Split('(')[1].Split(')')[0]}. Please try again!",
                                DocNum = "NA"
                            };
                            return Ok(response1);
                        }
                        //await Task.Delay(500);
                        RetryCount++;
                        //return "2627";
                    }
                    else if (ex.Number == 2628)//truncated
                    {
                        //return ex.Message;
                        var response2 = new SaveResponse
                        {
                            Response = $"! Truncated value {ex.Message.Split('\'')[5]}",
                            DocNum = "NA"
                        };
                        return Ok(response2);

                    }
                    else
                    {
                        var response3 = new SaveResponse
                        {
                            Response = $"! Contact Your Administrator! {ex.Message}",
                            DocNum = "NA"
                        };
                        return Ok(response3);
                    }
                }
                catch (Exception ex)
                {
                    // Rollback transaction if an error occurs
                    mytransaction.Rollback();
                    // Log or handle the exception 
                    var response4 = new SaveResponse
                    {
                        Response = $"error {ex.Message}",
                        DocNum = "NA"
                    };
                    return Ok(response4);
                }
                finally
                {
                    await myconnection.CloseAsync();
                }
            }
            var response5 = new SaveResponse
            {
                Response = "! Contact Your Administrator!",
                DocNum = "NA"
            };
            return Ok(response5);
        }

        /// SO Voucher Insert 

        //[HttpPost]
        //[Route("API/WEBAPI/Voucher/InsertMain6")]
        //public async Task<string> InsertModeltblMain6(ClsModelTblMain6 ClsModelTblMain11)
        //{

        //    int intConvertedQtyOrderPC = 0;
        //    int intAvailableBalance = 0;
        //    int intToServeQty = 0;

        //    double dblRecievableActual = Convert.ToDouble(await new ClsGetSOTransaction().ClsGetReceiveBalAsync(ClsModelTblMain11.ControlNo, ClsModelTblMain11.CNCode, (DateTime)ClsModelTblMain11.TDate));
        //    double dblRecievableSO = Convert.ToDouble(await new ClsGetSOTransaction().ClsGetReceiveSOAsync(ClsModelTblMain11.ControlNo, ClsModelTblMain11.CNCode));
        //    double pridouReceiveBal = dblRecievableActual + dblRecievableSO;

        //    double douvarCreditLimit = Convert.ToDouble(await new ClsGetSOTransaction().ClsGetCreditLimitAsync(ClsModelTblMain11.ControlNo));

        //    if (douvarCreditLimit < (pridouReceiveBal + ClsModelTblMain11.SOAmt))
        //    { strStatus = "S"; }

        //    int intCreditStatus = await new ClsGetSOTransaction().ClsGetOverdueAsync(ClsModelTblMain11.ControlNo, (DateTime)ClsModelTblMain11.TDate, ClsModelTblMain11.CNCode);
        //    if (intCreditStatus != 0)
        //    { strStatus = "S"; }
        //    //Console.WriteLine($"Actual: {dblRecievableActual}, SO: {dblRecievableSO}, Balance: {pridouReceiveBal}, Limit: {douvarCreditLimit}");

        //    const int maxRetryCount = 5;
        //    int retryCount = 0;

        //    while (retryCount <= maxRetryCount)
        //    {
        //        myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
        //        await myconnection.OpenAsync();
        //        mytransaction = myconnection.BeginTransaction(IsolationLevel.Serializable);
        //        try
        //        {
        //            var stockDetails = new Dictionary<string, StockforSO>();
        //            using (var cmd = new SqlCommand("SELECT StockNumber, IB, Piece FROM tblStocks", myconnection, mytransaction))
        //            {
        //                using (var reader = await cmd.ExecuteReaderAsync())
        //                {

        //                    while (await reader.ReadAsync())
        //                    {

        //                        stockDetails[reader["StockNumber"].ToString()] = new StockforSO
        //                        {
        //                            StockNumber = reader["StockNumber"].ToString(),
        //                            IB = Convert.ToInt32(reader["IB"].ToString()),
        //                            Piece = Convert.ToInt32(reader["Piece"].ToString())
        //                        };
        //                    }
        //                }
        //            }



        //            string sqlquery1 = "INSERT INTO tblMain6 (IC, DocNum, Voucher, UserCode, TDate, Reference," +
        //                " ControlNo, Remarks, Term,  ASMCode, CNCode, PONum,  DestCode, SPLevel, Status, ActDays, ReceiveAmt, SOAmt, " +
        //                " DE, Serve, CancelledTran, Post, Void, WHCode)" +
        //                " Values (@_IC, @_DocNum, @_Voucher, @_UserCode, @_TDate, @_Reference, @_ControlNo, @_Remarks, @_Term," +
        //                "@_ASMCode, @_CNCode, @_PONum,  @_DestCode, @_SPLevel, @_Status, @_ActDays, @_ReceiveAmt, @_SOAmt, @_DE, @_Serve, " +
        //                " @_CancelledTran, @_Post, @_Void, @_WHCode )";

        //            string sqlquery2 = "INSERT INTO tblMain7 (IC, StockNumber, POut, UP, Cost, VAT, ActDisct, PDisct,  UM, RowNum, OrderQty, D1, D2, D3) " +
        //                               "VALUES (@_IC, @_StockNumber, @_POut, @_UP, @_Cost, @_VAT, @_ActDisct, @_PDisct, @_UM, @_RowNum, @_OrderQty, @_D1, @_D2, @_D3)";


        //            DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime();
        //            var autonum = await new ClsAutoNum().GetVoucherMain6AutoNum(ClsModelTblMain11.Voucher, ClsModelTblMain11.CNCode);
        //            mycommand = new SqlCommand(sqlquery1, myconnection, mytransaction);
        //            mycommand.Parameters.Add("_IC", SqlDbType.VarChar).Value = ClsModelTblMain11.Voucher + autonum + ClsModelTblMain11.CNCode;
        //            mycommand.Parameters.Add("_DocNum", SqlDbType.VarChar).Value = autonum;
        //            mycommand.Parameters.Add("_Voucher", SqlDbType.VarChar).Value = ClsModelTblMain11.Voucher;
        //            mycommand.Parameters.Add("_UserCode", SqlDbType.VarChar).Value = ClsModelTblMain11.UserCode;
        //            mycommand.Parameters.Add("_TDate", SqlDbType.DateTime).Value = ClsModelTblMain11.TDate;
        //            mycommand.Parameters.Add("_Reference", SqlDbType.VarChar).Value = ClsModelTblMain11.Reference;
        //            mycommand.Parameters.Add("_ControlNo", SqlDbType.VarChar).Value = ClsModelTblMain11.ControlNo;
        //            mycommand.Parameters.Add("_Remarks", SqlDbType.VarChar).Value = ClsModelTblMain11.Remarks;
        //            mycommand.Parameters.Add("_Term", SqlDbType.Int).Value = ClsModelTblMain11.Term;
        //            mycommand.Parameters.Add("_ASMCode", SqlDbType.VarChar).Value = ClsModelTblMain11.ASMCode;
        //            mycommand.Parameters.Add("_CNCode", SqlDbType.VarChar).Value = ClsModelTblMain11.CNCode;
        //            mycommand.Parameters.Add("_PONum", SqlDbType.VarChar).Value = ClsModelTblMain11.PONum;
        //            //mycommand.Parameters.Add("_PLNum", SqlDbType.VarChar).Value = ClsModelTblMain11.PLNum;
        //            mycommand.Parameters.Add("_DestCode", SqlDbType.VarChar).Value = ClsModelTblMain11.DestCode;
        //            mycommand.Parameters.Add("_SPLevel", SqlDbType.VarChar).Value = ClsModelTblMain11.SPLevel;
        //            mycommand.Parameters.Add("_Status", SqlDbType.VarChar).Value = strStatus;
        //            mycommand.Parameters.Add("_ActDays", SqlDbType.Int).Value = ClsModelTblMain11.ActDays ?? (object)DBNull.Value;
        //            mycommand.Parameters.Add("_ReceiveAmt", SqlDbType.Money).Value = ClsModelTblMain11.ReceiveAmt ?? (object)DBNull.Value;
        //            mycommand.Parameters.Add("_SOAmt", SqlDbType.Money).Value = ClsModelTblMain11.SOAmt ?? (object)DBNull.Value;
        //            mycommand.Parameters.Add("_DE", SqlDbType.DateTime).Value = deDate.ToString("yyyy-MM-dd HH:mm");
        //            mycommand.Parameters.Add("_Serve", SqlDbType.Bit).Value = ClsModelTblMain11.Serve ?? false;
        //            mycommand.Parameters.Add("_CancelledTran", SqlDbType.Bit).Value = ClsModelTblMain11.CancelledTran ?? false;
        //            mycommand.Parameters.Add("_Post", SqlDbType.Bit).Value = ClsModelTblMain11.Post ?? false;
        //            mycommand.Parameters.Add("_Void", SqlDbType.Bit).Value = ClsModelTblMain11.Void ?? false;
        //            mycommand.Parameters.Add("_WHCode", SqlDbType.VarChar).Value = ClsModelTblMain11.WHCode;
        //            await mycommand.ExecuteNonQueryAsync();

        //            if (ClsModelTblMain11.SubModelTblMain7 != null && ClsModelTblMain11.SubModelTblMain7.Count > 0)
        //            {
        //                int i2 = 0;
        //                foreach (var varlist in ClsModelTblMain11.SubModelTblMain7)
        //                {

        //                    var stock = stockDetails.TryGetValue(varlist.StockNumber, out var s) ? s : null;
        //                    intConvertedQtyOrderPC = Convert.ToInt32(new ClsFrancisVarious().ClsConvertToPieceQty(varlist.UM, varlist.POut, stock.IB, stock.Piece));
        //                    intAvailableBalance = Convert.ToInt32(await new ClsFrancisVarious().ClsGetAvailSaleBalAsync(varlist.StockNumber, ClsModelTblMain11.WHCode, ClsModelTblMain11.CNCode));

        //                    var converter = new ClsFrancisVarious();
        //                    converter.ClsGetConvertedPieceBal((intAvailableBalance), stock.IB, stock.Piece);
        //                    int AppliedConvertCSBalance = Convert.ToInt32(converter.plvarcsbal);
        //                    int AppliedConvertIBBalance = Convert.ToInt32(converter.plvaribbal);
        //                    int AppliedConvertPCBAlance = Convert.ToInt32(converter.plvarpiecebal);

        //                    if (intConvertedQtyOrderPC <= (intAvailableBalance))
        //                    {
        //                        intToServeQty = varlist.POut;
        //                    }
        //                    else if (intConvertedQtyOrderPC > intAvailableBalance)
        //                    {
        //                        if (varlist.UM == "CS")
        //                        {
        //                            intToServeQty = AppliedConvertCSBalance;
        //                        }
        //                        else if (varlist.UM == "IB")
        //                        {
        //                            intToServeQty = AppliedConvertIBBalance;
        //                        }
        //                        else if (varlist.UM == "PC")
        //                        {
        //                            intToServeQty = AppliedConvertPCBAlance;
        //                        }
        //                    }

        //                    else if (intAvailableBalance <= 0)
        //                    {
        //                        intToServeQty = 0;
        //                    }


        //                    mycommand = new SqlCommand(sqlquery2, myconnection, mytransaction);
        //                    mycommand.Parameters.Add("_IC", SqlDbType.VarChar).Value = ClsModelTblMain11.Voucher + autonum + ClsModelTblMain11.CNCode;
        //                    mycommand.Parameters.Add("_StockNumber", SqlDbType.VarChar).Value = varlist.StockNumber ?? (object)DBNull.Value;
        //                    mycommand.Parameters.Add("_POut", SqlDbType.Int).Value = intToServeQty;
        //                    mycommand.Parameters.Add("_UP", SqlDbType.Money).Value = varlist.UP ?? (object)DBNull.Value;
        //                    mycommand.Parameters.Add("_Cost", SqlDbType.Money).Value = varlist.Cost ?? (object)DBNull.Value;
        //                    mycommand.Parameters.Add("_VAT", SqlDbType.Money).Value = varlist.VAT ?? (object)DBNull.Value;
        //                    mycommand.Parameters.Add("_ActDisct", SqlDbType.Money).Value = varlist.ActDisct ?? (object)DBNull.Value;
        //                    mycommand.Parameters.Add("_PDisct", SqlDbType.Money).Value = varlist.PDisct ?? (object)DBNull.Value;
        //                    mycommand.Parameters.Add("_UM", SqlDbType.VarChar).Value = varlist.UM ?? (object)DBNull.Value;
        //                    mycommand.Parameters.Add("_RowNum", SqlDbType.Int).Value = i2++;
        //                    mycommand.Parameters.Add("_OrderQty", SqlDbType.Int).Value = varlist.OrderQty ?? (object)DBNull.Value;
        //                    mycommand.Parameters.Add("_D1", SqlDbType.Money).Value = varlist.D1 ?? (object)DBNull.Value;
        //                    mycommand.Parameters.Add("_D2", SqlDbType.Money).Value = varlist.D2 ?? (object)DBNull.Value;
        //                    mycommand.Parameters.Add("_D3", SqlDbType.Money).Value = varlist.D3 ?? (object)DBNull.Value;

        //                    await mycommand.ExecuteNonQueryAsync();

        //                }
        //            }

        //            await mytransaction.CommitAsync();
        //            return "OK";
        //        }
        //        catch (SqlException ex)
        //        {
        //            mytransaction.Rollback();
        //            if (ex.Number == 2627)//code primary key
        //            {
        //                if (retryCount >= maxRetryCount)
        //                {
        //                    return $"Duplicate Primary Key value {ex.Message.Split('(')[1].Split(')')[0]}. Please try again!";
        //                }
        //                //await Task.Delay(500);
        //                retryCount++;
        //                //return "2627";
        //            }
        //            else if (ex.Number == 2628)//truncated
        //            {
        //                //return ex.Message;
        //                return $"! Truncated value {ex.Message.Split('\'')[5]}";
        //            }
        //            else
        //            {
        //                return $"! Contact Your Administrator! {ex.Message}";
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            mytransaction.Rollback();
        //            return "! Contact Your Administrator!";
        //            //return new HttpResponseMessage(HttpStatusCode.OK);
        //        }
        //        finally
        //        {
        //            await myconnection.CloseAsync();
        //        }
        //    }
        //    return "! Contact Your Administrator!";

        //}



        [HttpPost]
        [Route("API/WEBAPI/Voucher/InsertMain4")]
        public async Task<IActionResult> PostVoucherMain4(ClsModelTblMain4 ModeltblMain41)
        {
            const int MaxRetryCount = 5;
            int RetryCount = 0;
            while (RetryCount <= MaxRetryCount)
            {
                myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
                await myconnection.OpenAsync();
                mytransaction = myconnection.BeginTransaction(IsolationLevel.Serializable);
                try
                {
                    DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime();
                    string varDocnum = await new ClsAutoNum().GetVoucherMain4AutoNum(ModeltblMain41.Voucher, ModeltblMain41.CNCode);

                    string SqlStatement = "INSERT INTO tblMain4 (IC, DocNum, Voucher, UserCode, TDate, Reference,  Remarks, WHCode,  DE, CNCode, Void)" +
                                            "Values (@_IC, @_DocNum, @_Voucher, @_UserCode, @_TDate, @_Reference, @_Remarks, @_WHCode, @_DE, @_CNCode, @_Void)";

                    mycommand = new SqlCommand(SqlStatement, myconnection, mytransaction);
                    mycommand.Parameters.Add("_IC", SqlDbType.VarChar).Value = ModeltblMain41.Voucher + varDocnum + ModeltblMain41.CNCode;
                    mycommand.Parameters.Add("_Voucher", SqlDbType.VarChar).Value = ModeltblMain41.Voucher;
                    mycommand.Parameters.Add("_DocNum", SqlDbType.VarChar).Value = varDocnum;
                    mycommand.Parameters.Add("_UserCode", SqlDbType.VarChar).Value = ModeltblMain41.UserCode;
                    mycommand.Parameters.Add("_TDate", SqlDbType.DateTime).Value = ModeltblMain41.TDate;
                    mycommand.Parameters.Add("_Reference", SqlDbType.VarChar).Value = ModeltblMain41.Reference;
                    mycommand.Parameters.Add("_Remarks", SqlDbType.VarChar).Value = ModeltblMain41.Remarks;
                    mycommand.Parameters.Add("_WHCode", SqlDbType.VarChar).Value = ModeltblMain41.WHCode;
                    mycommand.Parameters.Add("_DE", SqlDbType.DateTime).Value = deDate.ToString("yyyy-MM-dd HH:mm");
                    mycommand.Parameters.Add("_CNCode", SqlDbType.VarChar).Value = ModeltblMain41.CNCode;
                    mycommand.Parameters.Add("_Void", SqlDbType.Bit).Value = 0;


                    await mycommand.ExecuteNonQueryAsync();

                    if (ModeltblMain41.SubModeltblMain5 != null)
                    {
                        if (ModeltblMain41.SubModeltblMain5.Count > 0)
                        {
                            int intRowNum = 1;
                            string sqlstatement2 = "INSERT INTO tblMain5 (IC, StockNumber, AQty,  UM, RowNum)" +
                             " Values (@_IC, @_StockNumber, @_AQty, @_UM, @_RowNum )";
                            foreach (var vartblMain5 in ModeltblMain41.SubModeltblMain5)
                            {
                                mycommand = new SqlCommand(sqlstatement2, myconnection, mytransaction);
                                mycommand.Parameters.Add("_IC", SqlDbType.VarChar).Value = ModeltblMain41.Voucher + varDocnum + ModeltblMain41.CNCode;
                                mycommand.Parameters.Add("_StockNumber", SqlDbType.VarChar).Value = vartblMain5.StockNumber;
                                mycommand.Parameters.Add("_AQty", SqlDbType.Money).Value = vartblMain5.AQty;
                                mycommand.Parameters.Add("_UM", SqlDbType.VarChar).Value = vartblMain5.UM;
                                mycommand.Parameters.Add("_RowNum", SqlDbType.Int).Value = intRowNum++;



                                await mycommand.ExecuteNonQueryAsync();
                            }

                        }
                    }

                    await mytransaction.CommitAsync();
                    var response = new SaveResponse
                    {
                        Response = "Ok",
                        DocNum = varDocnum
                    };
                    return Ok(response);
                }
                catch (SqlException ex)
                {
                    mytransaction.Rollback();
                    if (ex.Number == 2627)//code primary key
                    {
                        if (RetryCount >= MaxRetryCount)
                        {
                            var response1 = new SaveResponse
                            {
                                Response = $"! Duplicate Primary Key value {ex.Message.Split('(')[1].Split(')')[0]}. Please try again!",
                                DocNum = "NA"
                            };
                            return Ok(response1);
                        }
                        //await Task.Delay(500);
                        RetryCount++;
                        //return "2627";
                    }
                    else if (ex.Number == 2628)//truncated
                    {
                        //return ex.Message;
                        var response2 = new SaveResponse
                        {
                            Response = $"! Truncated value {ex.Message.Split('\'')[5]}",
                            DocNum = "NA"
                        };
                        return Ok(response2);

                    }
                    else
                    {
                        var response3 = new SaveResponse
                        {
                            Response = $"! Contact Your Administrator! {ex.Message}",
                            DocNum = "NA"
                        };
                        return Ok(response3);
                    }
                }
                catch (Exception ex)
                {
                    // Rollback transaction if an error occurs
                    mytransaction.Rollback();
                    // Log or handle the exception 
                    var response4 = new SaveResponse
                    {
                        Response = $"error {ex.Message}",
                        DocNum = "NA"
                    };
                    return Ok(response4);
                }
                finally
                {
                    await myconnection.CloseAsync();
                }
            }
            var response5 = new SaveResponse
            {
                Response = "! Contact Your Administrator!",
                DocNum = "NA"
            };
            return Ok(response5);
        }


        /// for Booking inserting new tblMain7

        //[HttpPost]
        //[Route("API/WebAPI/MGTCGL/InsertNewTblMain7")]
        //public async Task<string> InsertNewTblMain7(ClsModeltblMain7 ModelGettblMain71)
        //{
        //    const int maxRetryCount = 5;
        //    int retryCount = 0;

        //    while (retryCount <= maxRetryCount)
        //    {
        //        myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
        //        await myconnection.OpenAsync();
        //        mytransaction = myconnection.BeginTransaction(IsolationLevel.Serializable);

        //        try
        //        {
        //            int i2 = 0;
        //            string sqlquery = "INSERT INTO tblMain7 (IC, StockNumber, POut, UP, Cost, VAT, ActDisct, PDisct, UM, RowNum, OrderQty, D1, D2, D3) " +
        //                              "VALUES (@_IC, @_StockNumber, @_POut, @_UP, @_Cost, @_VAT, @_ActDisct, @_PDisct, @_UM, @_RowNum, @_OrderQty, @_D1, @_D2, @_D3)";

        //            mycommand = new SqlCommand(sqlquery, myconnection, mytransaction);
        //            mycommand.Parameters.Add("_IC", SqlDbType.VarChar).Value = ModelGettblMain71.IC;
        //            mycommand.Parameters.Add("_StockNumber", SqlDbType.VarChar).Value = ModelGettblMain71.StockNumber ?? (object)DBNull.Value;
        //            mycommand.Parameters.Add("_POut", SqlDbType.Int).Value = ModelGettblMain71.POut ?? (object)DBNull.Value;
        //            mycommand.Parameters.Add("_UP", SqlDbType.Money).Value = ModelGettblMain71.UP ?? (object)DBNull.Value;
        //            mycommand.Parameters.Add("_Cost", SqlDbType.Money).Value = ModelGettblMain71.Cost ?? (object)DBNull.Value;
        //            mycommand.Parameters.Add("_VAT", SqlDbType.Money).Value = ModelGettblMain71.VAT ?? (object)DBNull.Value;
        //            mycommand.Parameters.Add("_ActDisct", SqlDbType.Money).Value = ModelGettblMain71.ActDisct ?? (object)DBNull.Value;
        //            mycommand.Parameters.Add("_PDisct", SqlDbType.Money).Value = ModelGettblMain71.PDisct ?? (object)DBNull.Value;
        //            mycommand.Parameters.Add("_UM", SqlDbType.VarChar).Value = ModelGettblMain71.UM ?? (object)DBNull.Value;
        //            mycommand.Parameters.Add("_RowNum", SqlDbType.Int).Value = i2++; // Assuming row numbers start from 0
        //            mycommand.Parameters.Add("_OrderQty", SqlDbType.Int).Value = ModelGettblMain71.OrderQty ?? (object)DBNull.Value;
        //            mycommand.Parameters.Add("_D1", SqlDbType.Money).Value = ModelGettblMain71.D1 ?? (object)DBNull.Value;
        //            mycommand.Parameters.Add("_D2", SqlDbType.Money).Value = ModelGettblMain71.D2 ?? (object)DBNull.Value;
        //            mycommand.Parameters.Add("_D3", SqlDbType.Money).Value = ModelGettblMain71.D3 ?? (object)DBNull.Value;

        //            await mycommand.ExecuteNonQueryAsync();

        //            await mytransaction.CommitAsync();
        //            return "OK";
        //        }
        //        catch (SqlException ex)
        //        {
        //            await mytransaction.RollbackAsync();

        //            if (ex.Number == 2627) // Duplicate primary key
        //            {
        //                if (retryCount >= maxRetryCount)
        //                {
        //                    return $"Duplicate Primary Key value {ex.Message.Split('(')[1].Split(')')[0]}. Please try again!";
        //                }
        //                retryCount++;
        //            }
        //            else if (ex.Number == 2628) // Data truncation
        //            {
        //                return $"! Truncated value {ex.Message.Split('\'')[5]}";
        //            }
        //            else
        //            {
        //                return $"! Contact Your Administrator! {ex.Message}";
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            await mytransaction.RollbackAsync();
        //            return "! Contact Your Administrator!";
        //        }
        //        finally
        //        {
        //            await myconnection.CloseAsync();
        //        }
        //    }
        //    return "! Contact Your Administrator!";
        //}




     

		[HttpPost]
		[Route("API/WEBAPI/Voucher/InsertMain6")]
		public async Task<string> InsertModeltblMain6(ClsModelTblMain6 model)
		{
			string strStatus = "A";

			// Precompute balances outside transaction
			double actual = Convert.ToDouble(await new ClsGetSOTransaction()
				.ClsGetReceiveBalAsync(model.ControlNo, model.CNCode, (DateTime)model.TDate));
			double so = Convert.ToDouble(await new ClsGetSOTransaction()
				.ClsGetReceiveSOAsync(model.ControlNo, model.CNCode));
			double receiveBal = actual + so;

			double creditLimit = Convert.ToDouble(await new ClsGetSOTransaction()
				.ClsGetCreditLimitAsync(model.ControlNo));

			if (creditLimit < (receiveBal + model.SOAmt)) strStatus = "S";

			int creditStatus = await new ClsGetSOTransaction()
				.ClsGetOverdueAsync(model.ControlNo, (DateTime)model.TDate, model.CNCode);
			if (creditStatus != 0) strStatus = "S";

			// Load stock details outside transaction
			var stockDetails = new Dictionary<string, StockforSO>();
			using (var conn = new SqlConnection(new ClsGetConnection().PlsConnect()))
			{
				await conn.OpenAsync();
				using (var cmd = new SqlCommand("SELECT StockNumber, IB, Piece FROM tblStocks", conn))
				using (var reader = await cmd.ExecuteReaderAsync())
				{
					while (await reader.ReadAsync())
					{
						stockDetails[reader["StockNumber"].ToString()] = new StockforSO
						{
							StockNumber = reader["StockNumber"].ToString(),
							IB = Convert.ToInt32(reader["IB"]),
							Piece = Convert.ToInt32(reader["Piece"])
						};
					}
				}
			}

			const int maxRetryCount = 5;
			int retryCount = 0;

			while (retryCount <= maxRetryCount)
			{
				try
				{
					using (var conn = new SqlConnection(new ClsGetConnection().PlsConnect()))
					{
						await conn.OpenAsync();
						using (var tran = conn.BeginTransaction(IsolationLevel.ReadCommitted))
						{
							DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime();
							var autonum = await new ClsAutoNum().GetVoucherMain6AutoNum(model.Voucher, model.CNCode);

							// Insert tblMain6
							await new ClsGetSOTransaction().InsertMain6Async(model, autonum, strStatus, deDate, conn, tran);

							// Insert tblMain7
							if (model.SubModelTblMain7 != null && model.SubModelTblMain7.Count > 0)
							{
								int i2 = 0;
								foreach (var varlist in model.SubModelTblMain7)
								{
									var stock = stockDetails.TryGetValue(varlist.StockNumber, out var s) ? s : null;
									int convertedQty = Convert.ToInt32(new ClsFrancisVarious()
										.ClsConvertToPieceQty(varlist.UM, varlist.POut, stock.IB, stock.Piece));

									int availableBal = Convert.ToInt32(await new ClsFrancisVarious()
										.ClsGetAvailSaleBalAsync(varlist.StockNumber, model.WHCode, model.CNCode));

									var converter = new ClsFrancisVarious();
									converter.ClsGetConvertedPieceBal(availableBal, stock.IB, stock.Piece);

									int toServeQty = 0;
									if (convertedQty <= availableBal) toServeQty = varlist.POut;
									else if (convertedQty > availableBal)
									{
										if (varlist.UM == "CS") toServeQty = Convert.ToInt32(converter.plvarcsbal);
										else if (varlist.UM == "IB") toServeQty = Convert.ToInt32(converter.plvaribbal);
										else if (varlist.UM == "PC") toServeQty = Convert.ToInt32(converter.plvarpiecebal);
									}

									using (var cmd = new SqlCommand(@"INSERT INTO tblMain7 
                                    (IC, StockNumber, POut, UP, Cost, VAT, ActDisct, PDisct, UM, RowNum, OrderQty, D1, D2, D3)
                                    VALUES (@_IC, @_StockNumber, @_POut, @_UP, @_Cost, @_VAT, @_ActDisct, @_PDisct, @_UM, @_RowNum, @_OrderQty, @_D1, @_D2, @_D3)",
										conn, tran))
									{
										cmd.Parameters.Add("_IC", SqlDbType.VarChar).Value = model.Voucher + autonum + model.CNCode;
										cmd.Parameters.Add("_StockNumber", SqlDbType.VarChar).Value = varlist.StockNumber ?? (object)DBNull.Value;
										cmd.Parameters.Add("_POut", SqlDbType.Int).Value = toServeQty;
										cmd.Parameters.Add("_UP", SqlDbType.Money).Value = varlist.UP ?? (object)DBNull.Value;
										cmd.Parameters.Add("_Cost", SqlDbType.Money).Value = varlist.Cost ?? (object)DBNull.Value;
										cmd.Parameters.Add("_VAT", SqlDbType.Money).Value = varlist.VAT ?? (object)DBNull.Value;
										cmd.Parameters.Add("_ActDisct", SqlDbType.Money).Value = varlist.ActDisct ?? (object)DBNull.Value;
										cmd.Parameters.Add("_PDisct", SqlDbType.Money).Value = varlist.PDisct ?? (object)DBNull.Value;
										cmd.Parameters.Add("_UM", SqlDbType.VarChar).Value = varlist.UM ?? (object)DBNull.Value;
										cmd.Parameters.Add("_RowNum", SqlDbType.Int).Value = i2++;
										cmd.Parameters.Add("_OrderQty", SqlDbType.Int).Value = varlist.OrderQty ?? (object)DBNull.Value;
										cmd.Parameters.Add("_D1", SqlDbType.Money).Value = varlist.D1 ?? (object)DBNull.Value;
										cmd.Parameters.Add("_D2", SqlDbType.Money).Value = varlist.D2 ?? (object)DBNull.Value;
										cmd.Parameters.Add("_D3", SqlDbType.Money).Value = varlist.D3 ?? (object)DBNull.Value;

										await cmd.ExecuteNonQueryAsync();
									}
								}
							}

							await tran.CommitAsync();
							return "OK"; // break out after success
						}
					}
				}
				catch (SqlException ex)
				{
					retryCount++;
					if (ex.Number == -2) // timeout
					{
						await Task.Delay(200 * retryCount); // backoff
						continue;
					}
					else if (ex.Number == 2627)
					{
						if (retryCount >= maxRetryCount)
							return $"Duplicate Primary Key value {ex.Message.Split('(')[1].Split(')')[0]}. Please try again!";
					}
					else if (ex.Number == 2628)
					{
						return $"! Truncated value {ex.Message.Split('\'')[5]}";
					}
					else
					{
						return $"! Contact Your Administrator! {ex.Message}";
					}
				}
				catch (Exception ex)
				{
					return $"! Contact Your Administrator! {ex.Message}";
				}
			}

			return "! Contact Your Administrator!";
		}
	}
}