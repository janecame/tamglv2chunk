using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace TAMGLWebAPI.Controllers
{
    [ApiController]
    public class MobileExportController : ControllerBase
    {
        SqlConnection myconnection;
        SqlCommand mycommand, mycommand2, mycommand3, mycommand4;
		
		[HttpPost]
        [Route("API/SWMGLWebAPI/Export/ReceivableList1")]
        public async Task<HttpResponseMessage> PostFalseExportReceivableList1Async(ClsModelsPostTotblOR1 ClsModelsPostTotblOR11)
        {
            //string strCollectDate = String.Format("{0:MM/dd/yyyy}", DTURLCollectDate);
            //string strCheckDate = String.Format("{0:MM/dd/yyyy}", DTURLCheckDate);
            //string strUploadDate = String.Format("{0:MM/dd/yyyy}", DTURLUploadDate);

            string SqlStatement = "INSERT INTO tblOR1 (FldGuid, DocNum, Reference, ControlNo, CustName, CollectDate, CheckDate, ";
            SqlStatement += "UploadDate, UploadTime, CheckNo, CAmount, TotalDisct, SMCode, SMDesc, DDesc, Finalized, Remarks, CheckPayment) Values ";
            SqlStatement += "(@_FldGuid, @_DocNum, @_Reference, @_ControlNo, @_CustName, @_CollectDate, @_CheckDate, ";
            SqlStatement += "@_UploadDate, @_UploadTime, @_CheckNo, @_CAmount, @_TotalDisct, @_SMCode, @_SMDesc, @_DDesc, @_Finalized, @_Remarks, @_CheckPayment)";
			DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime();

			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_FldGuid", SqlDbType.VarChar).Value = ClsModelsPostTotblOR11.FldGuid;
            mycommand.Parameters.Add("_DocNum", SqlDbType.VarChar).Value = ClsModelsPostTotblOR11.DocNum;
            mycommand.Parameters.Add("_Reference", SqlDbType.VarChar).Value = ClsModelsPostTotblOR11.Reference;
            mycommand.Parameters.Add("_ControlNo", SqlDbType.VarChar).Value = ClsModelsPostTotblOR11.ControlNo;
            mycommand.Parameters.Add("_CustName", SqlDbType.VarChar).Value = ClsModelsPostTotblOR11.CustName;
            mycommand.Parameters.Add("_CollectDate", SqlDbType.DateTime).Value = ClsModelsPostTotblOR11.CollectDate;
            mycommand.Parameters.Add("_CheckDate", SqlDbType.DateTime).Value = ClsModelsPostTotblOR11.CheckDate;
            //mycommand.Parameters.Add("_UploadDate", SqlDbType.DateTime).Value = DateTime.Today;//new ClsDateandTime().plsLocalZoneDateToday(); //DateTime.Today;
            //mycommand.Parameters.Add("_UploadTime", SqlDbType.VarChar).Value = DateTime.Now.ToShortTimeString(); //new ClsDateandTime().plsLocalZoneTimeNow(); //DateTime.Now.ToShortTimeString();
            mycommand.Parameters.Add("_UploadDate", SqlDbType.DateTime).Value = deDate.ToString("yyyy-MM-dd"); // new ClsDateandTime().plsLocalZoneDateToday(); //DateTime.Today;
            mycommand.Parameters.Add("_UploadTime", SqlDbType.VarChar).Value = deDate.ToString("hh:mm tt"); //DateTime.Now.ToShortTimeString();
            mycommand.Parameters.Add("_CheckNo", SqlDbType.VarChar).Value = ClsModelsPostTotblOR11.CheckNo;
            mycommand.Parameters.Add("_CAmount", SqlDbType.Money).Value = ClsModelsPostTotblOR11.CAmount;
            mycommand.Parameters.Add("_TotalDisct", SqlDbType.Money).Value = ClsModelsPostTotblOR11.TotalDisct;
            mycommand.Parameters.Add("_SMCode", SqlDbType.VarChar).Value = ClsModelsPostTotblOR11.SMCode;
            mycommand.Parameters.Add("_SMDesc", SqlDbType.VarChar).Value = ClsModelsPostTotblOR11.SMDesc;
            mycommand.Parameters.Add("_DDesc", SqlDbType.VarChar).Value = ClsModelsPostTotblOR11.DDesc;
            mycommand.Parameters.Add("_Finalized", SqlDbType.Bit).Value = ClsModelsPostTotblOR11.Finalized;
            mycommand.Parameters.Add("_Remarks", SqlDbType.VarChar).Value = ClsModelsPostTotblOR11.Remarks;
            mycommand.Parameters.Add("_CheckPayment", SqlDbType.Bit).Value = ClsModelsPostTotblOR11.CheckPayment;
            mycommand.ExecuteNonQuery();
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }

        [HttpPost]
        [Route("API/SWMGLWebAPI/Export/ReceivableList3")]
        public HttpResponseMessage PostFalseExportReceivableList3(ClsModelsPostTotblOR3 ClsModelsPostTotblOR31)
        {
            string SqlStatement = "INSERT INTO tblOR2 (FldGuid, Refer, Payment) ";
            SqlStatement += "Values (@_FldGuid, @_Refer, @_Payment)";


			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();

            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_FldGuid", SqlDbType.VarChar).Value = ClsModelsPostTotblOR31.FldGuid;
            mycommand.Parameters.Add("_Refer", SqlDbType.VarChar).Value = ClsModelsPostTotblOR31.Refer;
            mycommand.Parameters.Add("_Payment", SqlDbType.Money).Value = ClsModelsPostTotblOR31.Payment;
            mycommand.ExecuteNonQuery();
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
            }





        [HttpPost]
        [Route("API/SWMGLWebAPI/Export/ReceivableOneTwo")]
        public async Task<HttpResponseMessage> ReceivableOneTwoAsync(ClsModelsPostTotblOR1 OROneTwo)
        {
            string SqlStatement = "INSERT INTO tblOR1 (FldGuid, DocNum, Reference, ControlNo, CustName, CollectDate, CheckDate, ";
            SqlStatement += "UploadDate, UploadTime, CheckNo, CAmount, TotalDisct, SMCode, SMDesc, DDesc, Finalized, Remarks, CheckPayment) Values ";
            SqlStatement += "(@_FldGuid, @_DocNum, @_Reference, @_ControlNo, @_CustName, @_CollectDate, @_CheckDate, ";
            SqlStatement += "@_UploadDate, @_UploadTime, @_CheckNo, @_CAmount, @_TotalDisct, @_SMCode, @_SMDesc, @_DDesc, @_Finalized, @_Remarks, @_CheckPayment)";
            string SqlStatement2 = "INSERT INTO tblOR2 (FldGuid, Refer, Payment) ";
            SqlStatement2 += "Values (@_FldGuid, @_Refer, @_Payment)";

			DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime();
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();

                //new delete command used for unfinalized data from andriod app export
                string statedel1 = $"DELETE FROM tblOR2 WHERE FldGuid = '{OROneTwo.FldGuid}'";
                string statedel2 = $"DELETE FROM tblOR1 WHERE FldGuid = '{OROneTwo.FldGuid}'";
                mycommand3 = new SqlCommand(statedel1, myconnection);
                mycommand3.ExecuteNonQuery();
                mycommand4 = new SqlCommand(statedel2, myconnection);
                mycommand4.ExecuteNonQuery();

                mycommand = new SqlCommand(SqlStatement, myconnection);
                mycommand.Parameters.Add("_FldGuid", SqlDbType.VarChar).Value = OROneTwo.FldGuid;
                mycommand.Parameters.Add("_DocNum", SqlDbType.VarChar).Value = OROneTwo.DocNum;
                mycommand.Parameters.Add("_Reference", SqlDbType.VarChar).Value = OROneTwo.Reference;
                mycommand.Parameters.Add("_ControlNo", SqlDbType.VarChar).Value = OROneTwo.ControlNo;
                mycommand.Parameters.Add("_CustName", SqlDbType.VarChar).Value = OROneTwo.CustName;
                mycommand.Parameters.Add("_CollectDate", SqlDbType.DateTime).Value = OROneTwo.CollectDate;
                mycommand.Parameters.Add("_CheckDate", SqlDbType.DateTime).Value = OROneTwo.CheckDate;
                mycommand.Parameters.Add("_UploadDate", SqlDbType.DateTime).Value = deDate.ToString("yyyy-MM-dd"); // new ClsDateandTime().plsLocalZoneDateToday(); //DateTime.Today;
                mycommand.Parameters.Add("_UploadTime", SqlDbType.VarChar).Value = deDate.ToString("hh:mm tt"); //DateTime.Now.ToShortTimeString();
                mycommand.Parameters.Add("_CheckNo", SqlDbType.VarChar).Value = OROneTwo.CheckNo;
                mycommand.Parameters.Add("_CAmount", SqlDbType.Money).Value = OROneTwo.CAmount;
                mycommand.Parameters.Add("_TotalDisct", SqlDbType.Money).Value = OROneTwo.TotalDisct;
                mycommand.Parameters.Add("_SMCode", SqlDbType.VarChar).Value = OROneTwo.SMCode;
                mycommand.Parameters.Add("_SMDesc", SqlDbType.VarChar).Value = OROneTwo.SMDesc;
                mycommand.Parameters.Add("_DDesc", SqlDbType.VarChar).Value = OROneTwo.DDesc;
                mycommand.Parameters.Add("_Finalized", SqlDbType.Bit).Value = 1;
                mycommand.Parameters.Add("_Remarks", SqlDbType.VarChar).Value = OROneTwo.Remarks;
                mycommand.Parameters.Add("_CheckPayment", SqlDbType.Bit).Value = OROneTwo.CheckPayment;
                mycommand.ExecuteNonQuery();

                if(OROneTwo.OrAll != null)
                {
                    if(OROneTwo.OrAll.Count > 0)
                    {
                        foreach (var ClsModelsPostTotblOR31 in OROneTwo.OrAll)
                        {
                            mycommand2 = new SqlCommand(SqlStatement2, myconnection);
                            mycommand2.Parameters.Add("_FldGuid", SqlDbType.VarChar).Value = ClsModelsPostTotblOR31.FldGuid;
                            mycommand2.Parameters.Add("_Refer", SqlDbType.VarChar).Value = ClsModelsPostTotblOR31.Refer;
                            mycommand2.Parameters.Add("_Payment", SqlDbType.Money).Value = ClsModelsPostTotblOR31.Payment;
                            mycommand2.ExecuteNonQuery();
                        }
                    }
                }
            
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }






        [HttpPost]
        [Route("API/SWMGLWebAPI/VariousGet/Connections")]
        public HttpResponseMessage Connections(ClsModelCompany test)
        {
            return new HttpResponseMessage(HttpStatusCode.OK);
        }


            [HttpPost]
        [Route("API/SWMGLWebAPI/Export/tblSO1")]
        public async Task<HttpResponseMessage> PostTotblSO1Async(ClsModelsPostTotblSO1 ClsModelsPostTotblSO11)
        {
            string SqlStatement = "INSERT INTO tblSO1 (FldGuid, DocNum, OrderDate, PONum, ControlNo, CustName, UploadDate, UploadTime, TotalAmt, ";
            SqlStatement += "NoItemOrdered, SMCode, SMDesc, Finalized, OrderTime, Remarks) Values ";
            SqlStatement += "(@_FldGuid, @_DocNum, @_OrderDate, @_PONum, @_ControlNo, @_CustName, @_UploadDate, @_UploadTime, @_TotalAmt, ";
            SqlStatement += "@_NoItemOrdered, @_SMCode, @_SMDesc, @_Finalized, @_OrderTime, @_Remarks)";

			DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime();

			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();

            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_FldGuid", SqlDbType.VarChar).Value = ClsModelsPostTotblSO11.FldGuid;
            mycommand.Parameters.Add("_DocNum", SqlDbType.VarChar).Value = ClsModelsPostTotblSO11.DocNum;
            mycommand.Parameters.Add("_OrderDate", SqlDbType.DateTime).Value = ClsModelsPostTotblSO11.OrderDate;
            mycommand.Parameters.Add("_PONum", SqlDbType.VarChar).Value = ClsModelsPostTotblSO11.PONum;
            mycommand.Parameters.Add("_ControlNo", SqlDbType.VarChar).Value = ClsModelsPostTotblSO11.ControlNo;
            mycommand.Parameters.Add("_CustName", SqlDbType.VarChar).Value = ClsModelsPostTotblSO11.CustName;
            mycommand.Parameters.Add("_UploadDate", SqlDbType.DateTime).Value = deDate.ToString("yyyy-MM-dd"); // new ClsDateandTime().plsLocalZoneDateToday(); //DateTime.Today;
            mycommand.Parameters.Add("_UploadTime", SqlDbType.VarChar).Value = deDate.ToString("hh:mm tt"); //DateTime.Now.ToShortTimeString();
            mycommand.Parameters.Add("_TotalAmt", SqlDbType.Money).Value = ClsModelsPostTotblSO11.TotalAmt;
            mycommand.Parameters.Add("_NoItemOrdered", SqlDbType.Int).Value = ClsModelsPostTotblSO11.NoItemOrdered;
            mycommand.Parameters.Add("_SMCode", SqlDbType.VarChar).Value = ClsModelsPostTotblSO11.SMCode;
            mycommand.Parameters.Add("_SMDesc", SqlDbType.VarChar).Value = ClsModelsPostTotblSO11.SMDesc;
            mycommand.Parameters.Add("_Finalized", SqlDbType.Bit).Value = ClsModelsPostTotblSO11.Finalized;
            mycommand.Parameters.Add("_OrderTime", SqlDbType.VarChar).Value = ClsModelsPostTotblSO11.OrderTime;
            mycommand.Parameters.Add("_Remarks", SqlDbType.VarChar).Value = ClsModelsPostTotblSO11.Remarks;
            mycommand.ExecuteNonQuery();
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }

        [HttpPost]
        [Route("API/SWMGLWebAPI/Export/tblSO2")]
        public HttpResponseMessage PostTotblSO2(ClsModelsPostTotblSO2 ClsModelsPostTotblSO21)
        {
            string SqlStatement = "INSERT INTO tblSO2 (FldGuid, StockNumber, StockDesc, QtyCS, QtyIB, QtyPC, SellingPrice, D1, D2, D3, DPeso, Total) ";
            SqlStatement += "Values ";
            SqlStatement += "(@_FldGuid, @_StockNumber, @_StockDesc, @_QtyCS, @_QtyIB, @_QtyPC, @_SellingPrice, @_D1, @_D2, @_D3, @_DPeso, @_Total)";
            
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();

            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_FldGuid", SqlDbType.VarChar).Value = ClsModelsPostTotblSO21.FldGuid;
            mycommand.Parameters.Add("_StockNumber", SqlDbType.VarChar).Value = ClsModelsPostTotblSO21.StockNumber;
            mycommand.Parameters.Add("_StockDesc", SqlDbType.VarChar).Value = ClsModelsPostTotblSO21.StockDesc;
            mycommand.Parameters.Add("_QtyCS", SqlDbType.Int).Value = ClsModelsPostTotblSO21.QtyCS;
            mycommand.Parameters.Add("_QtyIB", SqlDbType.Int).Value = ClsModelsPostTotblSO21.QtyIB;
            mycommand.Parameters.Add("_QtyPC", SqlDbType.Int).Value = ClsModelsPostTotblSO21.QtyPC;
            mycommand.Parameters.Add("_SellingPrice", SqlDbType.Money).Value = ClsModelsPostTotblSO21.SellingPrice;
            mycommand.Parameters.Add("_D1", SqlDbType.Money).Value = ClsModelsPostTotblSO21.D1;
            mycommand.Parameters.Add("_D2", SqlDbType.Money).Value = ClsModelsPostTotblSO21.D2;
            mycommand.Parameters.Add("_D3", SqlDbType.Money).Value = ClsModelsPostTotblSO21.D3;
            mycommand.Parameters.Add("_DPeso", SqlDbType.Money).Value = ClsModelsPostTotblSO21.DPeso;
            mycommand.Parameters.Add("_Total", SqlDbType.Money).Value = ClsModelsPostTotblSO21.Total;
            mycommand.ExecuteNonQuery();
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }

        [HttpPost]
        [Route("API/SWMGLWebAPI/Export/tblSOonetwo")]  //NEWNEWNEW
        public async Task<string> tblSOonetwoAsync(ClsModelsPostTotblSO1 SoOneTwo)
        {
			try
			{

				
				string SqlStatementso2 = "INSERT INTO tblSO2 (FldGuid, StockNumber, StockDesc, QtyCS, QtyIB, QtyPC, SellingPrice, D1, D2, D3, DPeso, Total, TotalCost) ";
				SqlStatementso2 += "Values ";
				SqlStatementso2 += "(@_FldGuid, @_StockNumber, @_StockDesc, @_QtyCS, @_QtyIB, @_QtyPC, @_SellingPrice, @_D1, @_D2, @_D3, @_DPeso, @_Total, @_TotalCost)";

				string SqlStatement = "INSERT INTO tblSO1 (FldGuid, DocNum, OrderDate, PONum, ControlNo, CustName, UploadDate, UploadTime, TotalAmt, ";
				SqlStatement += "NoItemOrdered, SMCode, SMDesc, Finalized, OrderTime, Remarks) Values ";
				SqlStatement += "(@_FldGuid, @_DocNum, @_OrderDate, @_PONum, @_ControlNo, @_CustName, @_UploadDate, @_UploadTime, @_TotalAmt, ";
				SqlStatement += "@_NoItemOrdered, @_SMCode, @_SMDesc, @_Finalized, @_OrderTime, @_Remarks)";


				//new delete command used for unfinalized data from andriod app export
				string statedel1 = $"DELETE FROM tblSO2 WHERE FldGuid = '{SoOneTwo.FldGuid}'";
				string statedel2 = $"DELETE FROM tblSO1 WHERE FldGuid = '{SoOneTwo.FldGuid}'";

				DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime();

				myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
				myconnection.Open();

				mycommand3 = new SqlCommand(statedel1, myconnection);
				mycommand3.ExecuteNonQuery();
				mycommand4 = new SqlCommand(statedel2, myconnection);
				mycommand4.ExecuteNonQuery();

				mycommand = new SqlCommand(SqlStatement, myconnection);
				mycommand.Parameters.Add("_FldGuid", SqlDbType.VarChar).Value = SoOneTwo.FldGuid;
				mycommand.Parameters.Add("_DocNum", SqlDbType.VarChar).Value = SoOneTwo.DocNum;
				mycommand.Parameters.Add("_OrderDate", SqlDbType.DateTime).Value = SoOneTwo.OrderDate;
				mycommand.Parameters.Add("_PONum", SqlDbType.VarChar).Value = SoOneTwo.PONum;
				mycommand.Parameters.Add("_ControlNo", SqlDbType.VarChar).Value = SoOneTwo.ControlNo;
				mycommand.Parameters.Add("_CustName", SqlDbType.VarChar).Value = SoOneTwo.CustName;
                mycommand.Parameters.Add("_UploadDate", SqlDbType.DateTime).Value = deDate.ToString("yyyy-MM-dd"); //new ClsDateandTime().plsLocalZoneDateToday(); //DateTime.Today;
				mycommand.Parameters.Add("_UploadTime", SqlDbType.VarChar).Value = deDate.ToString("hh:mm tt"); //DateTime.Now.ToShortTimeString();
				mycommand.Parameters.Add("_TotalAmt", SqlDbType.Money).Value = SoOneTwo.TotalAmt;
				mycommand.Parameters.Add("_NoItemOrdered", SqlDbType.Int).Value = SoOneTwo.NoItemOrdered;
				mycommand.Parameters.Add("_SMCode", SqlDbType.VarChar).Value = SoOneTwo.SMCode;
				mycommand.Parameters.Add("_SMDesc", SqlDbType.VarChar).Value = SoOneTwo.SMDesc;
				mycommand.Parameters.Add("_Finalized", SqlDbType.Bit).Value = 1;
				mycommand.Parameters.Add("_OrderTime", SqlDbType.VarChar).Value = SoOneTwo.OrderTime;
				mycommand.Parameters.Add("_Remarks", SqlDbType.VarChar).Value = SoOneTwo.Remarks;
				mycommand.ExecuteNonQuery();

				if (SoOneTwo.SoTwoAll != null)
				{
					if (SoOneTwo.SoTwoAll.Count > 0)
					{
						foreach (var ClsModelsPostTotblSO21 in SoOneTwo.SoTwoAll)
						{
							mycommand2 = new SqlCommand(SqlStatementso2, myconnection);
							mycommand2.Parameters.Add("_FldGuid", SqlDbType.VarChar).Value = ClsModelsPostTotblSO21.FldGuid;
							mycommand2.Parameters.Add("_StockNumber", SqlDbType.VarChar).Value = ClsModelsPostTotblSO21.StockNumber;
							mycommand2.Parameters.Add("_StockDesc", SqlDbType.VarChar).Value = ClsModelsPostTotblSO21.StockDesc;
							mycommand2.Parameters.Add("_QtyCS", SqlDbType.Int).Value = ClsModelsPostTotblSO21.QtyCS;
							mycommand2.Parameters.Add("_QtyIB", SqlDbType.Int).Value = ClsModelsPostTotblSO21.QtyIB;
							mycommand2.Parameters.Add("_QtyPC", SqlDbType.Int).Value = ClsModelsPostTotblSO21.QtyPC;
							mycommand2.Parameters.Add("_SellingPrice", SqlDbType.Money).Value = ClsModelsPostTotblSO21.SellingPrice;
							mycommand2.Parameters.Add("_D1", SqlDbType.Money).Value = ClsModelsPostTotblSO21.D1;
							mycommand2.Parameters.Add("_D2", SqlDbType.Money).Value = ClsModelsPostTotblSO21.D2;
							mycommand2.Parameters.Add("_D3", SqlDbType.Money).Value = ClsModelsPostTotblSO21.D3;
							mycommand2.Parameters.Add("_DPeso", SqlDbType.Money).Value = ClsModelsPostTotblSO21.DPeso;
							mycommand2.Parameters.Add("_Total", SqlDbType.Money).Value = ClsModelsPostTotblSO21.Total;
							mycommand2.Parameters.Add("_TotalCost", SqlDbType.Money).Value = ClsModelsPostTotblSO21.TotalCost;
							mycommand2.ExecuteNonQuery();

						}
					}
				}

				myconnection.Close();
                return "OK";
			}
			catch (Exception ex)
			{
                return ex.Message;
			}
            
        }



        [HttpPost]
        [Route("API/SWMGLWebAPI/Export/tblCS1")]
        public async Task<HttpResponseMessage> PostTotblCS1Async(ClsModelsPostTotblCS1 ClsModelsPostTotblCS11)
        {
			DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime();

			string SqlStatement = "INSERT INTO tblCS1 (FldGuid, DocNum, OrderDate, Reference, ControlNo, CustName, UploadDate, UploadTime, TotalAmt, ";
            SqlStatement += "NoItemOrdered, SMCode, SMDesc, Finalized, OrderTime, WHCode, Remarks) Values ";
            SqlStatement += "(@_FldGuid, @_DocNum, @_OrderDate, @_Reference, @_ControlNo, @_CustName, @_UploadDate, @_UploadTime, @_TotalAmt, ";
            SqlStatement += "@_NoItemOrdered, @_SMCode, @_SMDesc, @_Finalized, @_OrderTime, @_WHCode, @_Remarks)";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_FldGuid", SqlDbType.VarChar).Value = ClsModelsPostTotblCS11.FldGuid;
            mycommand.Parameters.Add("_DocNum", SqlDbType.VarChar).Value = ClsModelsPostTotblCS11.DocNum;
            mycommand.Parameters.Add("_OrderDate", SqlDbType.DateTime).Value = ClsModelsPostTotblCS11.OrderDate;
            mycommand.Parameters.Add("_Reference", SqlDbType.VarChar).Value = ClsModelsPostTotblCS11.Reference;
            mycommand.Parameters.Add("_ControlNo", SqlDbType.VarChar).Value = ClsModelsPostTotblCS11.ControlNo;
            mycommand.Parameters.Add("_CustName", SqlDbType.VarChar).Value = ClsModelsPostTotblCS11.CustName;
            mycommand.Parameters.Add("_UploadDate", SqlDbType.DateTime).Value = deDate.ToString("yyyy-MM-dd"); // new ClsDateandTime().plsLocalZoneDateToday(); //DateTime.Today;
            mycommand.Parameters.Add("_UploadTime", SqlDbType.VarChar).Value = deDate.ToString("hh:mm tt"); //DateTime.Now.ToShortTimeString();
            mycommand.Parameters.Add("_TotalAmt", SqlDbType.Money).Value = ClsModelsPostTotblCS11.TotalAmt;
            mycommand.Parameters.Add("_NoItemOrdered", SqlDbType.Int).Value = ClsModelsPostTotblCS11.NoItemOrdered;
            mycommand.Parameters.Add("_SMCode", SqlDbType.VarChar).Value = ClsModelsPostTotblCS11.SMCode;
            mycommand.Parameters.Add("_SMDesc", SqlDbType.VarChar).Value = ClsModelsPostTotblCS11.SMDesc;
            mycommand.Parameters.Add("_Finalized", SqlDbType.Bit).Value = ClsModelsPostTotblCS11.Finalized;
            mycommand.Parameters.Add("_OrderTime", SqlDbType.VarChar).Value = ClsModelsPostTotblCS11.OrderTime;
            mycommand.Parameters.Add("_WHCode", SqlDbType.VarChar).Value = ClsModelsPostTotblCS11.WHCode;
            mycommand.Parameters.Add("_Remarks", SqlDbType.VarChar).Value = ClsModelsPostTotblCS11.Remarks;
            mycommand.ExecuteNonQuery();
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }

        [HttpPost]
        [Route("API/SWMGLWebAPI/Export/tblCS2")]
        public HttpResponseMessage PostTotblCS2(ClsModelsPostTotblCS2 ClsModelsPostTotblCS2A)
        {
            string SqlStatement = "INSERT INTO tblCS2 (FldGuid, StockNumber, StockDesc, QtyCS, QtyIB, QtyPC, SellingPrice, D1, D2, D3, DPeso, Total) ";
            SqlStatement += "Values ";
            SqlStatement += "(@_FldGuid, @_StockNumber, @_StockDesc, @_QtyCS, @_QtyIB, @_QtyPC, @_SellingPrice, @_D1, @_D2, @_D3, @_DPeso, @_Total)";
            
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_FldGuid", SqlDbType.VarChar).Value = ClsModelsPostTotblCS2A.FldGuid;
            mycommand.Parameters.Add("_StockNumber", SqlDbType.VarChar).Value = ClsModelsPostTotblCS2A.StockNumber;
            mycommand.Parameters.Add("_StockDesc", SqlDbType.VarChar).Value = ClsModelsPostTotblCS2A.StockDesc;
            mycommand.Parameters.Add("_QtyCS", SqlDbType.Int).Value = ClsModelsPostTotblCS2A.QtyCS;
            mycommand.Parameters.Add("_QtyIB", SqlDbType.Int).Value = ClsModelsPostTotblCS2A.QtyIB;
            mycommand.Parameters.Add("_QtyPC", SqlDbType.Int).Value = ClsModelsPostTotblCS2A.QtyPC;
            mycommand.Parameters.Add("_SellingPrice", SqlDbType.Money).Value = ClsModelsPostTotblCS2A.SellingPrice;
            mycommand.Parameters.Add("_D1", SqlDbType.Money).Value = ClsModelsPostTotblCS2A.D1;
            mycommand.Parameters.Add("_D2", SqlDbType.Money).Value = ClsModelsPostTotblCS2A.D2;
            mycommand.Parameters.Add("_D3", SqlDbType.Money).Value = ClsModelsPostTotblCS2A.D3;
            mycommand.Parameters.Add("_DPeso", SqlDbType.Money).Value = ClsModelsPostTotblCS2A.DPeso;
            mycommand.Parameters.Add("_Total", SqlDbType.Money).Value = ClsModelsPostTotblCS2A.Total;
            mycommand.ExecuteNonQuery();
            myconnection.Close();

            return new HttpResponseMessage(HttpStatusCode.OK);
        }






        [HttpPost]
        [Route("API/SWMGLWebAPI/Export/tblCSonetwo")]
        public async Task<HttpResponseMessage> tblCSonetwoAsync(ClsModelsPostTotblCS1 CsOneTwo)
        {
            string SqlStatement = "INSERT INTO tblCS1 (FldGuid, DocNum, OrderDate, Reference, ControlNo, CustName, UploadDate, UploadTime, TotalAmt, ";
            SqlStatement += "NoItemOrdered, SMCode, SMDesc, Finalized, OrderTime, WHCode, Remarks) Values ";
            SqlStatement += "(@_FldGuid, @_DocNum, @_OrderDate, @_Reference, @_ControlNo, @_CustName, @_UploadDate, @_UploadTime, @_TotalAmt, ";
            SqlStatement += "@_NoItemOrdered, @_SMCode, @_SMDesc, @_Finalized, @_OrderTime, @_WHCode, @_Remarks)";

            string SqlStatement2 = "INSERT INTO tblCS2 (FldGuid, StockNumber, StockDesc, QtyCS, QtyIB, QtyPC, SellingPrice, D1, D2, D3, DPeso, Total, TotalCost) ";
            SqlStatement2 += "Values (@_FldGuid, @_StockNumber, @_StockDesc, @_QtyCS, @_QtyIB, @_QtyPC, @_SellingPrice, @_D1, @_D2, @_D3, @_DPeso, @_Total, @_TotalCost)";

            DateTime deDate = await new ClsFrancisVarious().GetAzureLocalTime();

            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();

            string statedel1 = $"DELETE FROM tblCS2 WHERE FldGuid = '{CsOneTwo.FldGuid}'";
            string statedel2 = $"DELETE FROM tblCS1 WHERE FldGuid = '{CsOneTwo.FldGuid}'";
            mycommand3 = new SqlCommand(statedel1, myconnection);
            mycommand3.ExecuteNonQuery();
            mycommand4 = new SqlCommand(statedel2, myconnection);
            mycommand4.ExecuteNonQuery();

            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_FldGuid", SqlDbType.VarChar).Value = CsOneTwo.FldGuid;
            mycommand.Parameters.Add("_DocNum", SqlDbType.VarChar).Value = CsOneTwo.DocNum;
            mycommand.Parameters.Add("_OrderDate", SqlDbType.DateTime).Value = CsOneTwo.OrderDate;
            mycommand.Parameters.Add("_Reference", SqlDbType.VarChar).Value = CsOneTwo.Reference;
            mycommand.Parameters.Add("_ControlNo", SqlDbType.VarChar).Value = CsOneTwo.ControlNo;
            mycommand.Parameters.Add("_CustName", SqlDbType.VarChar).Value = CsOneTwo.CustName;
            mycommand.Parameters.Add("_UploadDate", SqlDbType.DateTime).Value = deDate.ToString("yyyy-MM-dd"); // new ClsDateandTime().plsLocalZoneDateToday(); //DateTime.Today;
            mycommand.Parameters.Add("_UploadTime", SqlDbType.VarChar).Value = deDate.ToString("hh:mm tt"); //DateTime.Now.ToShortTimeString();
            mycommand.Parameters.Add("_TotalAmt", SqlDbType.Money).Value = CsOneTwo.TotalAmt;
            mycommand.Parameters.Add("_NoItemOrdered", SqlDbType.Int).Value = CsOneTwo.NoItemOrdered;
            mycommand.Parameters.Add("_SMCode", SqlDbType.VarChar).Value = CsOneTwo.SMCode;
            mycommand.Parameters.Add("_SMDesc", SqlDbType.VarChar).Value = CsOneTwo.SMDesc;
            mycommand.Parameters.Add("_Finalized", SqlDbType.Bit).Value = 1;
            mycommand.Parameters.Add("_OrderTime", SqlDbType.VarChar).Value = CsOneTwo.OrderTime;
            mycommand.Parameters.Add("_WHCode", SqlDbType.VarChar).Value = CsOneTwo.WHCode;
            mycommand.Parameters.Add("_Remarks", SqlDbType.VarChar).Value = CsOneTwo.Remarks;
            mycommand.ExecuteNonQuery();

            if (CsOneTwo.CsTwoAll != null)
            {
                if (CsOneTwo.CsTwoAll.Count > 0)
                {
                    foreach (var ClsModelsPostTotblCS2A in CsOneTwo.CsTwoAll)
                    {
                        mycommand2 = new SqlCommand(SqlStatement2, myconnection);
                        mycommand2.Parameters.Add("_FldGuid", SqlDbType.VarChar).Value = ClsModelsPostTotblCS2A.FldGuid;
                        mycommand2.Parameters.Add("_StockNumber", SqlDbType.VarChar).Value = ClsModelsPostTotblCS2A.StockNumber;
                        mycommand2.Parameters.Add("_StockDesc", SqlDbType.VarChar).Value = ClsModelsPostTotblCS2A.StockDesc;
                        mycommand2.Parameters.Add("_QtyCS", SqlDbType.Int).Value = ClsModelsPostTotblCS2A.QtyCS;
                        mycommand2.Parameters.Add("_QtyIB", SqlDbType.Int).Value = ClsModelsPostTotblCS2A.QtyIB;
                        mycommand2.Parameters.Add("_QtyPC", SqlDbType.Int).Value = ClsModelsPostTotblCS2A.QtyPC;
                        mycommand2.Parameters.Add("_SellingPrice", SqlDbType.Money).Value = ClsModelsPostTotblCS2A.SellingPrice;
                        mycommand2.Parameters.Add("_D1", SqlDbType.Money).Value = ClsModelsPostTotblCS2A.D1;
                        mycommand2.Parameters.Add("_D2", SqlDbType.Money).Value = ClsModelsPostTotblCS2A.D2;
                        mycommand2.Parameters.Add("_D3", SqlDbType.Money).Value = ClsModelsPostTotblCS2A.D3;
                        mycommand2.Parameters.Add("_DPeso", SqlDbType.Money).Value = ClsModelsPostTotblCS2A.DPeso;
                        mycommand2.Parameters.Add("_Total", SqlDbType.Money).Value = ClsModelsPostTotblCS2A.Total;
                        mycommand2.Parameters.Add("_TotalCost", SqlDbType.Money).Value = ClsModelsPostTotblCS2A.TotalCost;
                        mycommand2.ExecuteNonQuery();

                    }
                }
            }

            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }




        [HttpGet]
        [Route("API/SWMGLWebAPI/Export/tblTO1")]
        public HttpResponseMessage PostTotblTO1(string strURLFldGuid, string strURLDocNum, DateTime DTURLOrderDate, string strURLPONum,
             string strURLControlNo, string strURLCustName, DateTime DTURLUploadDate, Double douURLTotalAmt, int intURLNoItemOrdered,
             string strURLSMCode, string strURLSMDesc, bool boolURLFinalized)
        {

            string SqlStatement = "INSERT INTO tblTO1 (FldGuid, DocNum, OrderDate, PONum, ControlNo, CustName, UploadDate, TotalAmt, ";
            SqlStatement += "NoItemOrdered, SMCode, SMDesc, Finalized) Values ";
            SqlStatement += "(@_FldGuid, @_DocNum, @_OrderDate, @_PONum, @_ControlNo, @_CustName, @_UploadDate, @_TotalAmt, ";
            SqlStatement += "@_NoItemOrdered, @_SMCode, @_SMDesc, @_Finalized)";


            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();

            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_FldGuid", SqlDbType.VarChar).Value = strURLFldGuid;
            mycommand.Parameters.Add("_DocNum", SqlDbType.VarChar).Value = strURLDocNum;
            mycommand.Parameters.Add("_OrderDate", SqlDbType.DateTime).Value = DTURLOrderDate;
            mycommand.Parameters.Add("_PONum", SqlDbType.VarChar).Value = strURLPONum;
            mycommand.Parameters.Add("_ControlNo", SqlDbType.VarChar).Value = strURLControlNo;
            mycommand.Parameters.Add("_CustName", SqlDbType.VarChar).Value = strURLCustName;
            mycommand.Parameters.Add("_UploadDate", SqlDbType.DateTime).Value = DTURLUploadDate;
            mycommand.Parameters.Add("_TotalAmt", SqlDbType.Money).Value = douURLTotalAmt;
            mycommand.Parameters.Add("_NoItemOrdered", SqlDbType.Int).Value = intURLNoItemOrdered;
            mycommand.Parameters.Add("_SMCode", SqlDbType.VarChar).Value = strURLSMCode;
            mycommand.Parameters.Add("_SMDesc", SqlDbType.VarChar).Value = strURLSMDesc;
            mycommand.Parameters.Add("_Finalized", SqlDbType.Bit).Value = boolURLFinalized;
            mycommand.ExecuteNonQuery();
            myconnection.Close();
            return new HttpResponseMessage(HttpStatusCode.OK);
        }
        [HttpGet]
        [Route("API/SWMGLWebAPI/Export/tblTO2")]
        public HttpResponseMessage PostTotblTO2(string strURLFldGuid, string strURLStockNumber, string strURLStockDesc,
            int intURLQtyCS, int intURLQtyIB, int intURLQtyPC, double douURLSellingPrice,
            double douURID1, double douURID2, double douURID3, double doubleURIDPeso, double doubleURITotal)
        {

            string SqlStatement = "INSERT INTO tblTO2 (FldGuid, StockNumber, StockDesc, QtyCS, QtyIB, QtyPC, SellingPrice, D1, D2, D3, DPeso, Total) ";
            SqlStatement += "Values ";
            SqlStatement += "(@_FldGuid, @_StockNumber, @_StockDesc, @_QtyCS, @_QtyIB, @_QtyPC, @_SellingPrice, @_D1, @_D2, @_D3, @_DPeso, @_Total)";


            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();

            mycommand = new SqlCommand(SqlStatement, myconnection);
            mycommand.Parameters.Add("_FldGuid", SqlDbType.VarChar).Value = strURLFldGuid;
            mycommand.Parameters.Add("_StockNumber", SqlDbType.VarChar).Value = strURLStockNumber;
            mycommand.Parameters.Add("_StockDesc", SqlDbType.VarChar).Value = strURLStockDesc;
            mycommand.Parameters.Add("_QtyCS", SqlDbType.Int).Value = intURLQtyCS;
            mycommand.Parameters.Add("_QtyIB", SqlDbType.Int).Value = intURLQtyIB;
            mycommand.Parameters.Add("_QtyPC", SqlDbType.Int).Value = intURLQtyPC;
            mycommand.Parameters.Add("_SellingPrice", SqlDbType.Money).Value = douURLSellingPrice;
            mycommand.Parameters.Add("_D1", SqlDbType.Money).Value = douURID1;
            mycommand.Parameters.Add("_D2", SqlDbType.Money).Value = douURID2;
            mycommand.Parameters.Add("_D3", SqlDbType.Money).Value = douURID3;
            mycommand.Parameters.Add("_DPeso", SqlDbType.Money).Value = doubleURIDPeso;
            mycommand.Parameters.Add("_Total", SqlDbType.Money).Value = doubleURITotal;
            mycommand.ExecuteNonQuery();
            myconnection.Close();

            return new HttpResponseMessage(HttpStatusCode.OK);
        }


    }
}

