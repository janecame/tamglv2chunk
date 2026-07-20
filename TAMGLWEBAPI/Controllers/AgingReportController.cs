using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace TAMGLWebAPI.Controllers
{
	[ApiController]
	public class AgingReportController : ControllerBase
	{
        [HttpGet]
        [Route("API/WebAPI/Reports/GetModelAging")]
        //[Authorize]
        public async Task<IEnumerable<ModelAging>> GetModelAging(DateTime endDate, string varCNCode, string varVoucher, string? varControlNo, int? varTerm, string? varSmCode   )
        {
            List<ModelAging> Mdl1 = [];
            using (SqlConnection myconnection = new(new ClsGetConnection().PlsConnect()))   
            {
                await myconnection.OpenAsync();

                string procedure = varVoucher switch
                {
                    "AR" => "usp_agingcurrent",
                    "ARD" => "usp_agingcurrentDelivered",
                    "ARC" => "usp_agingcurrentperCostumer", // new
                    "ART" => "usp_agingcurrentperTerm",
                    "ARS" => "usp_agingcurrentSalesman",
                    _ => "usp_agingapcurrent"
                };
                using (SqlCommand mycommand = new SqlCommand(procedure, myconnection))
                {
                    mycommand.CommandType = CommandType.StoredProcedure;
                    mycommand.Parameters.Add("@ParamCNCode", SqlDbType.VarChar).Value = varCNCode;
                    mycommand.Parameters.Add("@Paramenterdate", SqlDbType.DateTime).Value = endDate;
                    if (procedure == "usp_agingcurrentperCostumer")
                    {
                        mycommand.Parameters.Add("@ParamControlNo", SqlDbType.VarChar).Value = varControlNo;
                    }
                    if (procedure == "usp_agingcurrentperTerm")
                    {
                        mycommand.Parameters.Add("@ParamTerm", SqlDbType.VarChar).Value = varTerm;
                        mycommand.Parameters.Add("@ParamSMCode", SqlDbType.VarChar).Value = varSmCode;

                    }
                    if (procedure == "usp_agingcurrentSalesman")
                    {
                        mycommand.Parameters.Add("@ParamSMCode", SqlDbType.VarChar).Value = varSmCode;
                    }
                    using (SqlDataReader dr = await mycommand.ExecuteReaderAsync())
                    {
                        while (await dr.ReadAsync())
                        {
                            var varlist = new ModelAging
                            {
                                MinDate = DateTime.Parse(dr["MinDate"].ToString()),
                                CustName = dr["CustName"].ToString(),
                                Refer = dr["Refer"].ToString(),
                                MaxTerm = int.Parse(dr["MaxTerm"].ToString()),
                                ActDay = int.Parse(dr["ActDay"].ToString()),
                                Balance = double.Parse(dr["Balance"].ToString()),
                                Current = double.Parse(dr["Current"].ToString()),
                                First = double.Parse(dr["First"].ToString()),
                                Second = double.Parse(dr["Second"].ToString()),
                                Third = double.Parse(dr["Third"].ToString()),
                                Fourth = double.Parse(dr["Fourth"].ToString()),
                                Over = double.Parse(dr["Over"].ToString()),
                                Address = dr["Address"].ToString()    
                            };
                            Mdl1.Add(varlist);
                        }
                    }
                }
            }
            return Mdl1;
        }


        [HttpGet]
        [Route("API/WebAPI/SOA")]
        public IEnumerable<ModelSOA> GetAgingStatement(
     DateTime dtASofDate,
     string strControlNo,
     string strCNCode,
     string strRtype,
     string? strAsmCode = "")
        {
            string strView;
            string sqlStatement;

            // 01 = SOA Without PDC
            // 02 = SOA With PDC
            // 03 = SOA Without PDC Per Salesman
            // 04 = SOA With PDC Per Salesman

            if (strRtype == "01" || strRtype == "03")
            {
                strView = "ViewSOAWOPDC";
            }
            else if (strRtype == "02" || strRtype == "04")
            {
                strView = "ViewSOAWPDC";
            }
            else
            {
                throw new ArgumentException("Invalid report type");
            }

            sqlStatement = $@"
SELECT 
    MIN(TDate) AS TDate,
    MAX(CustomerTerm) AS CustTerm,
    Refer,
    MAX(Agents) AS Agents,
    MIN(Voucher) AS Voucher,
    SUM(Charges) AS Charges,
    SUM(Payment) AS Payment,
    (SUM(Charges) - SUM(Payment)) AS Balance,
    DATEADD(day, MAX(TransactionTerm), MIN(TDate)) AS DUEDate
FROM 
    {strView}
WHERE
    ControlNo = @ParamControlNo
    AND CNCode = @ParamCNCode";

            // Apply As Of Date only for SOA Without PDC reports
            if (strRtype == "01" || strRtype == "03")
            {
                sqlStatement += @"
    AND TDate <= @ParameterDate";
            }

            // Per Salesman reports
            if (strRtype == "03" || strRtype == "04")
            {
                sqlStatement += @"
    AND ASMCode = @ParamSmCode";
            }

            sqlStatement += @"
GROUP BY 
    Refer
HAVING 
    (SUM(Charges) - SUM(Payment)) <> 0
ORDER BY 
    MIN(TDate)";

            using (SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (SqlCommand mycommand = new SqlCommand(sqlStatement, myconnection))
            {
                mycommand.CommandType = CommandType.Text;

                mycommand.Parameters.Add("@ParamControlNo", SqlDbType.Char).Value = strControlNo;
                mycommand.Parameters.Add("@ParamCNCode", SqlDbType.Char).Value = strCNCode;

                // Only needed for SOA Without PDC
                if (strRtype == "01" || strRtype == "03")
                {
                    mycommand.Parameters.Add("@ParameterDate", SqlDbType.DateTime).Value = dtASofDate;
                }

                if (strRtype == "03" || strRtype == "04")
                {
                    mycommand.Parameters.Add("@ParamSmCode", SqlDbType.Char).Value = strAsmCode;
                }

                myconnection.Open();

                using (SqlDataReader myreader = mycommand.ExecuteReader())
                {
                    while (myreader.Read())
                    {
                        yield return new ModelSOA
                        {
                            TDate = Convert.ToDateTime(myreader["TDate"]),
                            Refer = myreader["Refer"].ToString(),
                            Balance = Convert.ToDouble(myreader["Balance"]),
                            CustTerm = Convert.ToInt32(myreader["CustTerm"]),
                            Voucher = myreader["Voucher"].ToString(),
                            Charges = Convert.ToDouble(myreader["Charges"]),
                            Payment = Convert.ToDouble(myreader["Payment"]),
                            DueDate = Convert.ToDateTime(myreader["DUEDate"]),
                            Agents = myreader["Agents"].ToString()
                        };
                    }
                }
            }
        }
    }
}
