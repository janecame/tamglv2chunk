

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
	public class RodrigoDeleteController : ControllerBase
	{
		SqlConnection myconnection;
		SqlCommand mycommand;


		[HttpDelete]
        [Route("API/COA/Departments/DeleteDepartment1/{d1Code}")]
        public string DeleteDepartment1(string d1Code)
        {
            if (string.IsNullOrEmpty(d1Code))
            {
                return "Invalid department code.";
            }
            Console.WriteLine(d1Code);
            try
            {
                string sqlStatement = "DELETE FROM tblDept1 WHERE D1Code = @D1Code";
                using (SqlConnection connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(sqlStatement, connection))
                    {
                        command.Parameters.AddWithValue("@D1Code", d1Code);

                        int rowsAffected = command.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            return "Success1";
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
                // Check if the error is due to a foreign key constraint violation
                if (ex.Number == 547)
                {
                    return "Error Constraint";
                }
                // Log exception here if necessary
                return "Internal server error: " + ex.Message;
            }
            catch (Exception ex)
            {
                // Log exception here if necessary
                return "Error: " + ex.Message;
            }
        }




	[HttpDelete]
    [Route("API/COA/Departments/DeleteDepartment2/{d2Code}")]
    public string DeleteDepartment2(string d2Code)
    {
        if (string.IsNullOrEmpty(d2Code))
        {
            return "Invalid department code.";
        }

        try
        {
            string sqlStatement = "DELETE FROM tblDept2 WHERE D2Code = @D2Code";
            using (SqlConnection connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(sqlStatement, connection))
                {
                    command.Parameters.AddWithValue("@D2Code", d2Code);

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
            if (ex.Number == 547)
            {
                return "Error Constraint";
            }
            // Log exception here if necessary
            return "Internal server error: " + ex.Message;
        }
        catch (Exception ex)
        {
            // Log exception here if necessary
            return "Error: " + ex.Message;
        }
    }

	[HttpDelete]
    [Route("API/COA/PostingAccount/DeletePostingAccount/{pa}")]
    public string DeletePostingAccount(string pa)
    {
        if (string.IsNullOrEmpty(pa))
        {
            return "Invalid PostingAccount code.";
        }

        try
        {
            string sqlStatement = "DELETE FROM tblpa WHERE PA = @PA";
            using (SqlConnection connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(sqlStatement, connection))
                {
                    command.Parameters.AddWithValue("@PA", pa);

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


    [HttpDelete]
    [Route("API/WEBAPI/CustomerEntry/DeleteCustomer/{controlNo}")]
    public string DeleteCustomer(string controlNo)
    {
        if (string.IsNullOrEmpty(controlNo))
        {
            return "Invalid control no.";
        }

        try
        {
            string sqlStatement = "DELETE FROM tblCustomer WHERE ControlNo= @ControlNo";
            using (SqlConnection connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(sqlStatement, connection))
                {
                    command.Parameters.AddWithValue("@ControlNo", controlNo);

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

    /*-------------------------------------------*/

	}
}



		
