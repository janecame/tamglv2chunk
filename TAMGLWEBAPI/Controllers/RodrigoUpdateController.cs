using TAMGLWebAPI.FldrClass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data.Common;
using System.Data;
using System.Net;
using TAMGLWebAPI.FldrModel;

namespace TAMGLWebAPI.Controllers
{

	[ApiController]
	public class RodrigoUpdateController : ControllerBase
	{
		SqlConnection myconnection;
		SqlCommand mycommand;


		[HttpPut]
		[Route("API/GFSWEBAPI/GFSWEBAPIInsertEntry/UpdatetblTitleAcct")]
		public HttpResponseMessage PUtTitleAccount(AcctTitle AcctTitle1)
		{
			string SqlStatement = "Update tblTitleAcct SET AcctNo=@_AcctNo, TitleAcct=@_TitleAcct, FSClass=@_FSClass,FCCode=@_FCCode,SCCode=@_SCCode,NormalBal=@_NormalBal,UsageCode=@_UsageCode Where AcctNo='" + AcctTitle1.AcctNo + "'";
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();

			mycommand = new SqlCommand(SqlStatement, myconnection);
			mycommand.Parameters.Add("_AcctNo", SqlDbType.Char).Value = AcctTitle1.AcctNo;
			mycommand.Parameters.Add("_TitleAcct", SqlDbType.VarChar).Value = AcctTitle1.TitleAcct;
			mycommand.Parameters.Add("_FSClass", SqlDbType.Char).Value = AcctTitle1.FSClass;
			mycommand.Parameters.Add("_FCCode", SqlDbType.Char).Value = AcctTitle1.FCCode;
			mycommand.Parameters.Add("_SCCode", SqlDbType.Char).Value = AcctTitle1.SCCode;
			mycommand.Parameters.Add("_NormalBal", SqlDbType.Char).Value = AcctTitle1.NormalBal;
			mycommand.Parameters.Add("_UsageCode", SqlDbType.Char).Value = AcctTitle1.UsageCode;
			mycommand.ExecuteNonQuery();
			myconnection.Close();
			return new HttpResponseMessage(HttpStatusCode.OK);
		}


		[HttpPost]
		[Route("API/WEBAPI/Departments/UpdateDepartment1")]
		public string UpdateDepartment([FromBody] Department1 department)
		{
			if (department == null || string.IsNullOrEmpty(department.D1Code))
			{
				return "Invalid department data.";
			}

			try
			{
				string sqlStatement = "UPDATE tblDept1 SET D1Desc = @D1Desc WHERE D1Code = @D1Code";
				using (SqlConnection connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				{
					connection.Open();
					using (SqlCommand command = new SqlCommand(sqlStatement, connection))
					{
						command.Parameters.AddWithValue("@D1Code", department.D1Code);
						command.Parameters.AddWithValue("@D1Desc", department.D1Desc);

						int rowsAffected = command.ExecuteNonQuery();
						if (rowsAffected > 0)
						{
							return "Success";
						}
						else
						{
							return "Department not found.";
						}
					}
				}
			}
			catch (SqlException ex)
			{
				// Log exception here if necessary
				return "Internal server error: " + ex.Message;
			}
			catch (Exception ex)
			{
				// Log exception here if necessary
				return "Error: " + ex.Message;
			}
		}


		[HttpPut]
		[Route("API/WEBAPI/UpdateCustomer")]
		public string UpdateCustomer([FromBody] ClsModelCustomerInfo1 customer)
		{
			if (customer == null || string.IsNullOrEmpty(customer.controlNo))
			{
				return "Invalid customer data.";
			}

			try
			{
				string sqlStatement = @"
		            UPDATE tblCustomer
		            SET 
		                CustName = @CustName,
		                ContactNo = @ContactNo,
		                Address = @Address,
		                ChannelCode = @ChannelCode,
		                GACode = @GACode,
		              
		      
		                Term = @Term,
		                CreditLimit = @CreditLimit,
		                ContactPerson = @ContactPerson,
		                TIN = @TIN,
		                SPCode = @SPCode
		            WHERE ControlNo = @ControlNo;
		        ";

				using (SqlConnection connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				{
					connection.Open();
					using (SqlCommand command = new SqlCommand(sqlStatement, connection))
					{
						// Add parameters with corresponding values
						command.Parameters.AddWithValue("@ControlNo", customer.controlNo);
						command.Parameters.AddWithValue("@CustName", customer.name);
						command.Parameters.AddWithValue("@ContactNo", customer.contactNo);
						command.Parameters.AddWithValue("@Address", customer.address);
						command.Parameters.AddWithValue("@ChannelCode", customer.channelCode);
						command.Parameters.AddWithValue("@GACode", customer.gaCode);
						
			
						command.Parameters.AddWithValue("@Term", customer.term);
						command.Parameters.AddWithValue("@CreditLimit", customer.creditLimit);
						command.Parameters.AddWithValue("@ContactPerson", customer.contactPerson);
						command.Parameters.AddWithValue("@TIN", customer.tin);
						command.Parameters.AddWithValue("@SPCode", customer.spCode);

						int rowsAffected = command.ExecuteNonQuery();
						if (rowsAffected > 0)
						{
							return "Customer information has been successfully updated.";
						}
						else
						{
							return "An error occurred while updating customer information";
						}
					}
				}
			}
			catch (SqlException ex)
			{
				// Log exception here if necessary
				return "Internal server error: " + ex.Message;
			}
			catch (Exception ex)
			{
				// Log exception here if necessary
				return "Error: " + ex.Message;
			}
		}

        // Update Supplier
        [HttpPut]
        [Route("API/WEBAPI/UpdateSupplier")]
        public string UpdateSupplier([FromBody] ClsModelSupplierInfo supplier)
        {
            if (supplier == null || string.IsNullOrEmpty(supplier.controlNo))
            {
                return "Invalid customer data.";
            }

            try
            {
                string sqlStatement = @"
		            UPDATE tblCustomer
		            SET 
		                CustName = @CustName,
		                ContactNo = @ContactNo,
		                Address = @Address,
		                Term = @Term,
		                ContactPerson = @ContactPerson,
		                TIN = @TIN
		               
		            WHERE ControlNo = @ControlNo;
		        ";

                using (SqlConnection connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(sqlStatement, connection))
                    {
                        // Add parameters with corresponding values
                        command.Parameters.AddWithValue("@ControlNo", supplier.controlNo);
                        command.Parameters.AddWithValue("@CustName", supplier.name);
                        command.Parameters.AddWithValue("@ContactNo", supplier.contactNo);
                        command.Parameters.AddWithValue("@Address", supplier.address);
                        //command.Parameters.AddWithValue("@ChannelCode", customer.channelCode);
                        //command.Parameters.AddWithValue("@GACode", customer.gaCode);
                        //command.Parameters.AddWithValue("@SMCode", customer.smCode);
                        //command.Parameters.AddWithValue("@CollectCode", customer.collectCode);
                        command.Parameters.AddWithValue("@Term", supplier.term);
                        //command.Parameters.AddWithValue("@CreditLimit", customer.creditLimit);
                        command.Parameters.AddWithValue("@ContactPerson", supplier.contactPerson);
                        command.Parameters.AddWithValue("@TIN", supplier.tin);
                        //command.Parameters.AddWithValue("@SPCode", customer.spCode);

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            return "Customer information has been successfully updated.";
                        }
                        else
                        {
                            return "An error occurred while updating customer information";
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                // Log exception here if necessary
                return "Internal server error: " + ex.Message;
            }
            catch (Exception ex)
            {
                // Log exception here if necessary
                return "Error: " + ex.Message;
            }
        }



        [HttpPost]
		[Route("API/WEBAPI/AccountTitle/UpdatePostingAccount")]
		public string UpdatePostingAccount([FromBody] PostingAccountUpdate model)
		{

			try
			{
				string sqlStatement = "UPDATE tblPA SET PA = @_PA, AcctNo = @_AcctNo, D1Code = @_D1Code, D2Code = @_D2Code WHERE PA = @_CurrentPa";
				using (SqlConnection connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				{
					connection.Open();
					using (SqlCommand command = new SqlCommand(sqlStatement, connection))
					{
						command.Parameters.Add("_CurrentPa", SqlDbType.VarChar).Value = model.currentPa;
						command.Parameters.Add("_PA", SqlDbType.VarChar).Value = model.accountNo + model.departmentCode + model.department2Code;
						command.Parameters.Add("_AcctNo", SqlDbType.VarChar).Value = model.accountNo;
						command.Parameters.Add("_D1Code", SqlDbType.VarChar).Value = model.departmentCode;
						command.Parameters.Add("_D2Code", SqlDbType.VarChar).Value = model.department2Code;

						int rowsAffected = command.ExecuteNonQuery();

						if (rowsAffected > 0)
						{
							return "Success";
						}
						else
						{
							return "Record not found.";
						}
					}
				}
			}
			catch (SqlException ex)
			{
				// Log exception here if necessary
				return "Internal server error: " + ex.Message;
			}
			catch (Exception ex)
			{
				// Log exception here if necessary
				return "Error: " + ex.Message;
			}


		}


		[HttpPut]
		[Route("API/WEBAPI/UpdateProduct")]
		public string UpdateProduct([FromBody] ModelProductInfo ModelProductInfo1)
		{
			if (ModelProductInfo1 == null || string.IsNullOrEmpty(ModelProductInfo1.StockNumber))
			{
				return "Invalid product data.";
			}
			try
			{
				string sqlStatement = @"UPDATE tblStocks SET StockCode=@_StockCode, StockDesc=@_StockDesc,
                  CatCode=@_CatCode, SupplierCode=@_SupplierCode, UCost=@_UCost, ReorderPoint=@_ReorderPoint,
                  MaintainingBal=@_MaintainingBal, VATAmt=@_VATAmt, IB=@_IB, Piece = @_Piece,
				  UMCS = @_UMCS, UMIB=@_UMIB, UMPC=@_UMPC, SPPC1 = @_SPPC1, SPPI1=@_SPPI1, SPPP1=@_SPPP1, 
				SPPC2 = @_SPPC2, SPPI2=@_SPPI2, SPPP2=@_SPPP2, SPPC3 = @_SPPC3, SPPI3=@_SPPI3, SPPP3=@_SPPP3,
				SPPC4 = @_SPPC4, SPPI4=@_SPPI4, SPPP4=@_SPPP4, SPPC5 = @_SPPC5, SPPI5=@_SPPI5, SPPP5=@_SPPP5
                    WHERE StockNumber=@_StockNumber";
				using (SqlConnection connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				{
					connection.Open();
					using (SqlCommand command = new SqlCommand(sqlStatement, connection))
					{
						command.Parameters.AddWithValue("@_StockNumber", ModelProductInfo1.StockNumber);
						command.Parameters.AddWithValue("@_StockCode", ModelProductInfo1.StockCode);
						command.Parameters.AddWithValue("@_StockDesc", ModelProductInfo1.StockDesc);
						command.Parameters.AddWithValue("@_CatCode", ModelProductInfo1.CatCode ?? (object)DBNull.Value);
						command.Parameters.AddWithValue("@_SupplierCode", ModelProductInfo1.SupplierCode ?? (object)DBNull.Value);
						command.Parameters.AddWithValue("@_UCost", ModelProductInfo1.UCost);
						command.Parameters.AddWithValue("@_ReorderPoint", ModelProductInfo1.ReorderPoint ?? (object)DBNull.Value);
						command.Parameters.AddWithValue("@_MaintainingBal", ModelProductInfo1.MaintainingBal ?? (object)DBNull.Value);
						command.Parameters.AddWithValue("@_VATAmt", ModelProductInfo1.VATAmt ?? (object)DBNull.Value);
						command.Parameters.AddWithValue("@_IB", ModelProductInfo1.IB);
						command.Parameters.AddWithValue("@_Piece", ModelProductInfo1.Piece);
						command.Parameters.AddWithValue("@_UMCS", ModelProductInfo1.UMCS ?? (object)DBNull.Value);
						command.Parameters.AddWithValue("@_UMIB", ModelProductInfo1.UMIB ?? (object)DBNull.Value);
						command.Parameters.AddWithValue("@_UMPC", ModelProductInfo1.UMPC ?? (object)DBNull.Value);
						command.Parameters.AddWithValue("@_SPPC1", ModelProductInfo1.SPPC1);
						command.Parameters.AddWithValue("@_SPPI1", ModelProductInfo1.SPPI1);
						command.Parameters.AddWithValue("@_SPPP1", ModelProductInfo1.SPPP1);
						command.Parameters.AddWithValue("@_SPPC2", ModelProductInfo1.SPPC2);
						command.Parameters.AddWithValue("@_SPPI2", ModelProductInfo1.SPPI2);
						command.Parameters.AddWithValue("@_SPPP2", ModelProductInfo1.SPPP2);
						command.Parameters.AddWithValue("@_SPPC3", ModelProductInfo1.SPPC3);
						command.Parameters.AddWithValue("@_SPPI3", ModelProductInfo1.SPPI3);
						command.Parameters.AddWithValue("@_SPPP3", ModelProductInfo1.SPPP3);
						command.Parameters.AddWithValue("@_SPPC4", ModelProductInfo1.SPPC4);
						command.Parameters.AddWithValue("@_SPPI4", ModelProductInfo1.SPPI4);
						command.Parameters.AddWithValue("@_SPPP4", ModelProductInfo1.SPPP4);
						command.Parameters.AddWithValue("@_SPPC5", ModelProductInfo1.SPPC5);
						command.Parameters.AddWithValue("@_SPPI5", ModelProductInfo1.SPPI5);
						command.Parameters.AddWithValue("@_SPPP5", ModelProductInfo1.SPPP5);
						int rowsAffected = command.ExecuteNonQuery();
						if (rowsAffected > 0)
						{
							return "Product information has been successfully updated.";
						}
						else
						{
							return "An error occurred while updating product information";
						}
					}
				}
			}
			catch (SqlException ex)
			{
				// Log exception here if necessary
				return "Internal server error: " + ex.Message;
			}
			catch (Exception ex)
			{
				// Log exception here if necessary
				return "Error: " + ex.Message;
			}
		}
	}
}
