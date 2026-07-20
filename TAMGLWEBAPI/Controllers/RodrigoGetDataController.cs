using System.Data;
using System.Data.SqlClient;
using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace TAMGLWebAPI.Controllers
{
	
	[ApiController]
    //[Route("API/WEBAPI")]
	public class RodrigoGetDataController : ControllerBase
	{
        [HttpGet]
        [Route("API/WEBAPI/GetCustomerInfo/{id}")]
        public ActionResult<ClsModelGetCustomerInfo> GetCustomerInfo(string id)
        {
            using (var conn = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                conn.Open();

                ClsModelGetCustomerInfo customer = null;

                // 1️⃣ Get customer main info
                using (var customerCmd = new SqlCommand(@"
            SELECT *
            FROM tblCustomer
            WHERE ControlNo = @ControlNo", conn))
                {
                    customerCmd.Parameters.Add("@ControlNo", SqlDbType.VarChar).Value = id;

                    using (var dr = customerCmd.ExecuteReader())
                    {
                        if (!dr.Read())
                            return NotFound("Customer not found.");

                        customer = new ClsModelGetCustomerInfo
                        {
                            name = dr["CustName"] as string,
                            contactNo = dr["ContactNo"] as string,
                            address = dr["Address"] as string,
                            channelCode = dr["ChannelCode"] as string,
                            gaCode = dr["GACode"] as string,
                            term = dr["Term"]?.ToString(),
                            creditLimit = dr["CreditLimit"] as decimal?,
                            contactPerson = dr["ContactPerson"] as string,
                            tin = dr["TIN"] as string,
                            spCode = dr["SPCode"] as string,
                            //collectCode = dr["CollectCode"] as string,
                            custCode = dr["CustCode"] as string,
                            controlNo = dr["ControlNo"] as string,
                            cnCode = dr["CNCode"] as string,
                            nType = dr["NType"] as string
                        };
                    }
                }

                // 2️⃣ Get salesman list
                // 2️⃣ Get salesman list
                customer.SubModelCustomerSalesMan ??= new List<ClsModelGetCustomerSalesman>();

                using (var salesmanCmd = new SqlCommand(@"
    SELECT RowNum, SMCode
    FROM tblCustomerSalesman
    WHERE ControlNo = @ControlNo
    ORDER BY RowNum", conn))
                {
                    salesmanCmd.Parameters.Add("@ControlNo", SqlDbType.VarChar).Value = id;

                    using (var drSm = salesmanCmd.ExecuteReader())
                    {
                        while (drSm.Read())
                        {
                            customer.SubModelCustomerSalesMan.Add(new ClsModelGetCustomerSalesman
                            {
                                RowNum = drSm["RowNum"] != DBNull.Value
                                    ? Convert.ToInt32(drSm["RowNum"])
                                    : 0,
                                SMCode = drSm["SMCode"] as string
                            });
                        }
                    }
                }

                customer.SubModelCustomerCollector = new List<ClsModelGetCustomerCollector>();

                using (var salesmanCmd = new SqlCommand(@"
    SELECT RowNum, CollectCode
    FROM tblCustomerCollector
    WHERE ControlNo = @ControlNo
    ORDER BY RowNum", conn))
                {
                    salesmanCmd.Parameters.Add("@ControlNo", SqlDbType.VarChar).Value = id;

                    using (var drSm = salesmanCmd.ExecuteReader())
                    {
                        while (drSm.Read())
                        {
                            customer.SubModelCustomerCollector.Add(new ClsModelGetCustomerCollector
                            {
                                RowNum = drSm["RowNum"] != DBNull.Value
                                    ? Convert.ToInt32(drSm["RowNum"])
                                    : 0,
                                CollectCode = drSm["CollectCode"] as string
                            });
                        }
                    }
                }


                return Ok(customer);
            }
        }




        [HttpGet]
		[Route("API/WEBAPI/GetProductInfo/{id}")]
		public ActionResult<ModelProductInfo> GetProductInfo(string id)
		{
		    string sqlQuery = @"SELECT *
		                        FROM tblStocks 
		                        WHERE StockNumber = @productNo";

		    using (var myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
		    {
		        myconnection.Open();
		        using (var mycommand = new SqlCommand(sqlQuery, myconnection))
		        {
		            mycommand.Parameters.Add(new SqlParameter("@productNo", SqlDbType.VarChar) { Value = id });

		            using (var dr = mycommand.ExecuteReader())
		            {
		                if (dr.Read())
		                {
		                    // Map the data to the ClsModelCustomerInfo object
		                    var productInfo = new ModelProductInfo
		                    {
								StockNumber = dr["StockNumber"].ToString(),
								StockCode = dr["StockCode"].ToString(),
								StockDesc = dr["StockDesc"].ToString(),
								CatCode = dr["CatCode"].ToString(),
								SupplierCode = dr["SupplierCode"].ToString(),
								UCost = double.Parse(dr["UCost"].ToString()),
								ReorderPoint = int.Parse(dr["ReorderPoint"].ToString()),
								MaintainingBal = int.Parse(dr["MaintainingBal"].ToString()),
								VATAmt = double.Parse(dr["VATAmt"].ToString()),
								IB = int.Parse(dr["IB"].ToString()),
								Piece = int.Parse(dr["Piece"].ToString()),
								UMCS = dr["UMCS"].ToString(),
								UMIB = dr["UMIB"].ToString(),
								UMPC = dr["UMPC"].ToString(),
								SPPC1 = double.Parse(dr["SPPC1"].ToString()),
								SPPI1 = double.Parse(dr["SPPI1"].ToString()),
								SPPP1 = double.Parse(dr["SPPP1"].ToString()),
							};

		                    return Ok(productInfo); // Return the object as JSON
		                }
		                else
		                {
		                    return NotFound("Product not found.");
		                }
		            }
		        }
		    }
		}


		/*---------------------------------------------*/
	}

}
