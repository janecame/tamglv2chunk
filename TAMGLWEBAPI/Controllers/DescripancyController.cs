using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace MGPTGLWebAPI.Controllers
{
   
    [ApiController]
    public class DescripancyController : ControllerBase
    {
		ClsFrancisVarious ClsFrancisVarious1 = new ClsFrancisVarious();

		[HttpGet]
        [Route("API/Inventory/DescripancyRpt")]
        // [Authorize] // Uncomment when ready for role-based security
        public async Task<ActionResult<IEnumerable<ModelDescripancy>>> DescripancyRpt(
            [FromQuery] string asofdate, [FromQuery] string strWHCode,
            [FromQuery] string strCNCode, [FromQuery] string strSpCode)
        {
            var myList = new List<ModelDescripancy>();
            var connectionString = new ClsGetConnection().PlsConnect();

            try
            {
                await using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync();

                await using var command = new SqlCommand("usp_AVRPost", connection)
                {
                    CommandType = CommandType.StoredProcedure,
                    CommandTimeout = 900
                };

                command.Parameters.Add("@Paramenddate2", SqlDbType.DateTime).Value = asofdate;
                command.Parameters.Add("@ParamSPO2", SqlDbType.VarChar).Value = strSpCode;
                command.Parameters.Add("@ParamWHCode2", SqlDbType.VarChar).Value = strWHCode;
                command.Parameters.Add("@ParamCNCode2", SqlDbType.VarChar).Value = strCNCode;

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
					int intIB = int.Parse(reader["IB"].ToString());
					int intPC = int.Parse(reader["Piece"].ToString());

					int intConvertedRecordQty = int.Parse(reader["RecordQty"].ToString());
					ClsFrancisVarious1.ClsGetConvertedPieceBal(intConvertedRecordQty, intIB, intPC);
                    int intRecordQtyCS = Convert.ToInt32(ClsFrancisVarious1.plvarcsbal);
                    int intRecordQtyIB = Convert.ToInt32(ClsFrancisVarious1.plvaribbal);
                    int intRecordQtyPC = Convert.ToInt32(ClsFrancisVarious1.plvarpiecebal);

					int intConvertedActualQty = int.Parse(reader["ActualQty"].ToString());
					ClsFrancisVarious1.ClsGetConvertedPieceBal(intConvertedActualQty, intIB, intPC);
					int intActualQtyCS = Convert.ToInt32(ClsFrancisVarious1.plvarcsbal);
					int intActualQtyIB = Convert.ToInt32(ClsFrancisVarious1.plvaribbal);
					int intActualQtyPC = Convert.ToInt32(ClsFrancisVarious1.plvarpiecebal);

					int intConvertedDesQty = int.Parse(reader["DescripancyQty"].ToString());
					ClsFrancisVarious1.ClsGetConvertedPieceBal(intConvertedDesQty, intIB, intPC);
					int intDesQtyCS = Convert.ToInt32(ClsFrancisVarious1.plvarcsbal);
					int intDesQtyIB = Convert.ToInt32(ClsFrancisVarious1.plvaribbal);
					int intDesQtyPC = Convert.ToInt32(ClsFrancisVarious1.plvarpiecebal);

					var model = new ModelDescripancy
                    {
						StockNumber = reader["StockNumber"].ToString(),
						StockDesc = reader["StockDesc"].ToString(),
						MaxSPAmt = Convert.ToDouble(reader["MaxSPAmt"]),

						RecordQtyCS = intRecordQtyCS,
						RecordQtyIB = intRecordQtyIB,
						RecordQtyPC = intRecordQtyPC,
						RecordAmt = Convert.ToDouble(reader["RecordAmt"]),

						ActualQtyCS = intActualQtyCS,
						ActualQtyIB = intActualQtyIB,
						ActualQtyPC = intActualQtyPC,
						ActualAmt = Convert.ToDouble(reader["ActualAmt"]),

						DesQtyCS = intDesQtyCS,
						DesQtyIB = intDesQtyIB,
						DesQtyPC = intDesQtyPC,
						DescripancyAmt = Convert.ToDouble(reader["DescripancyAmt"]),

						CatDesc = reader["CatDesc"] as string,

                    };
                    myList.Add(model);
                }
                return Ok(myList);
            }
            catch (Exception ex)
            {
                // Ideally log exception here
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
