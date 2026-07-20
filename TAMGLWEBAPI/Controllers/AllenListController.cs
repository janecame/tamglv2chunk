using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;
using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;

namespace TAMGLWebAPI.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    public class AllenListController : ControllerBase
    {
        SqlCommand mycommand;
        SqlConnection myconnection;
        SqlDataReader myreader;

        [HttpGet]
        [Route("API/Entry/GettblCustomer")]
        public IEnumerable<ModeltblCustomer> GettblDepartment()
        {
            List<ModeltblCustomer> ModeltblCustomer = new List<ModeltblCustomer>();
            string sqlStatement = $"SELECT * FROM tblCustomer WHERE NType='C' ORDER BY ControlNo";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(sqlStatement, myconnection);
            myreader = mycommand.ExecuteReader();
            while (myreader.Read())
            {
                ModeltblCustomer ModeltblEntryBarangay1 = new ModeltblCustomer
                {
                    ControlNo = myreader["ControlNo"].ToString(),
                    CustCode = myreader["CustCode"].ToString(),
                    CustName = myreader["CustName"].ToString(),
                    ContactNo = myreader["ContactNo"].ToString(),
                    Address = myreader["Address"].ToString(),
                    Term = int.Parse(myreader["Term"].ToString()),
                    NType = myreader["NType"].ToString(),
                    ContactPerson = myreader["ContactPerson"].ToString(),
                    TIN = myreader["TIN"].ToString(),
                    Active = bool.Parse(myreader["Active"].ToString()),
                    CNCode = myreader["CNCode"].ToString(),
                };
                ModeltblCustomer.Add(ModeltblEntryBarangay1);
            }
            myconnection.Close();
            return ModeltblCustomer;
        }


        [HttpGet]
        [Route("API/WEBAPI/GetMdlViewAR1Aging")]
        public async Task<IEnumerable<MdlViewARAging>> GetMdlViewARAging(string varCNCode, string varCtrlNo)
        {
            List<MdlViewARAging> MSSQL = new List<MdlViewARAging>();

            string sqlStatement = $"SELECT * FROM ViewIndAccount WHERE ControlNo ='{varCtrlNo}' AND CNCode='{varCNCode}'";
            using (SqlConnection myconnection = new(new ClsGetConnection().PlsConnect()))
            {
                await myconnection.OpenAsync();
                using (SqlCommand mycommand = new(sqlStatement, myconnection))
                {
                    using (SqlDataReader dr = await mycommand.ExecuteReaderAsync())
                    {
                        while (await dr.ReadAsync())
                        {
                            var varlist = new MdlViewARAging
                            {
                                Refer = dr["Refer"].ToString(),
                                MinTDate = DateTime.Parse(dr["MinDate"].ToString()),
                                Balance = double.Parse(dr["Bal"].ToString()),
                                CustName = dr["CustName"].ToString(),
                                ControlNo = dr["ControlNo"].ToString(),
                            };

                            MSSQL.Add(varlist);
                        }
                    }
                }
            }
            return MSSQL;
        }

        [HttpGet]
        [Route("API/Entry/GettblCollector")]
        public IEnumerable<ModeltblCollector> GettblCollector()
        {
            List<ModeltblCollector> ModeltblCustomer = new List<ModeltblCollector>();
            string sqlStatement = $"SELECT * FROM tblCollector WHERE Active =  1 ORDER BY CollectCode";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(sqlStatement, myconnection);
            myreader = mycommand.ExecuteReader();
            while (myreader.Read())
            {
                ModeltblCollector ModeltblCollector1 = new ModeltblCollector
                {
                    CollectCode = myreader["CollectCode"].ToString(),
                    CollectName = myreader["CollectName"].ToString(),
              
                };
                ModeltblCustomer.Add(ModeltblCollector1);
            }
            myconnection.Close();
            return ModeltblCustomer;
        }

        [HttpGet]
        [Route("API/MDlCustomerCollectorList")]
        public async Task<ActionResult<IEnumerable<MDlCustomerCollectorList>>> GetListCustomerCollector(string controlNo)
        {
            var result = new List<MDlCustomerCollectorList>();
            var query = "SELECT * FROM ViewCustomerCollector" +
                " WHERE ControlNo = @ControlNo  ORDER BY CollectName";

            try
            {
                using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@ControlNo", SqlDbType.VarChar) { Value = controlNo });


                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    result.Add(new MDlCustomerCollectorList
                    {
                        ControlNo = reader["ControlNo"].ToString(),
                        CollectCode = reader["CollectCode"].ToString(),
                        CollectName = reader["CollectName"].ToString(),

                    });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving customer list: {ex.Message}");
            }
        }


        [HttpGet]
        [Route("API/GetListSignatories")]
        public async Task<ActionResult<IEnumerable<ModelSignatories>>> GetListSignatories(string stype, string cnCode)
        {
            var result = new List<ModelSignatories>();
            var query = "SELECT SID, SName, Stype, CNCode, Position FROM tblSignatories" +
                " WHERE (Stype = 'D' OR Stype = @SType) AND CNCode = @CNCode ORDER BY SName";

            try
            {
                using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@SType", SqlDbType.VarChar) { Value = stype });
                cmd.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cnCode });

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    //string strSMCode = new ClsGetSomething().GetDefaultSalesman(reader["ControlNo"].ToString());
                    result.Add(new ModelSignatories
                    {
                        SID = reader["SID"].ToString(),
                        SName = reader["SName"].ToString(),
                        SType = reader["SType"].ToString(),
                        Position = reader["Position"] != DBNull.Value ? reader["Position"].ToString() : ""
                   
                        //CollectCode = reader["CollectCode"].ToString(),
                     
                    });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error retrieving customer list: {ex.Message}");
            }
        }

        /// Signatories List
        /// 
       
    }
}
