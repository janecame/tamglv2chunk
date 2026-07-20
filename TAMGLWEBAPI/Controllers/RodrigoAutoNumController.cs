using TAMGLWebAPI.FldrClass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace TAMGLWebAPI.Controllers
{
	
	[ApiController]
	public class RodrigoAutoNumController : ControllerBase
	{

		[HttpGet]
		[Route("API/WebAPI/GetCustomerAutoNum/{cnCode}/{NType}")]
		public async Task<IActionResult> GetCustomerAutoNum(string cnCode, string NType)
		{
		    try
		    {
		        string autoNum = new ClsRodrigoAutoNum().GetCustomerAutoNum(cnCode, NType);
		        if (autoNum != null)
		        {
		            return Ok(autoNum); // Return a 200 OK response with the result
		        }
		        else
		        {
		            return NotFound("Auto number could not be generated."); // Return 404 if result is null
		        }
		    }
		    catch (Exception ex)
		    {
		        // Log the exception
		        Console.WriteLine($"Error: {ex.Message}");
		        return StatusCode(500, "An error occurred while processing your request."); // Return a 500 error
		    }
		}


		//[HttpGet]
		//[Route("API/WebAPI/GetProductAutoNum")]
		//public async Task<IActionResult> GetProductAutoNum()
		//{
		//    try
		//    {
		//        string autoNum = new ClsAutoNum().AutoNumber();
		//        if (autoNum != null)
		//        {
		//            return Ok(autoNum); // Return a 200 OK response with the result
		//        }
		//        else
		//        {
		//            return NotFound("product auto number could not be generated."); // Return 404 if result is null
		//        }
		//    }
		//    catch (Exception ex)
		//    {
		//        // Log the exception
		//        Console.WriteLine($"Error: {ex.Message}");
		//        return StatusCode(500, "An error occurred while processing your request."); // Return a 500 error
		//    }
		//}

       

    }
}
