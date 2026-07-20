using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.SqlServer.Server;
using System.Data;
using System.Data.Common;
using System.Reflection.PortableExecutable;
using static TAMGLWebAPI.FldrModel.ClsModelSalesman;

namespace TAMGLWebAPI.Controllers
{
    [ApiController]
    public class GetSomethingController : Controller
    {
        SqlConnection? myconnection;
        SqlCommand? mycommand;
        SqlDataReader? dr;
		



		[HttpGet]
        [Route("API/WebAPI/GetName")]
        //[Authorize]
        public IEnumerable<ClsModelCustomer> GetCustomerName(string strNtype, string strCNCode)
        {
            List< ClsModelCustomer> MSSQLClsModelCustomer = new List<ClsModelCustomer>();
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand($"SELECT ControlNo, CustCode, CustName, SPCode    FROM tblCustomer WHERE NType = '{strNtype}' AND Active = 1 AND CNCode = '{strCNCode}' ORDER by CustName ", myconnection);
            dr = mycommand.ExecuteReader();
            while (dr.Read()) 
            {
                ClsModelCustomer ClsModelCustomer1 = new ClsModelCustomer
                {
                    ControlNo = dr["ControlNo"].ToString(),
                    CustCode = dr["CustCode"].ToString(),
                    CustName = dr["CustName"].ToString(),
                    SPCode = dr["SPCode"].ToString(),

                };
                MSSQLClsModelCustomer.Add(ClsModelCustomer1);
            }
            dr.Close();
            myconnection.Close();
            return MSSQLClsModelCustomer;
        }


		

        [HttpGet]
        [Route("API/WebAPI/GeClsModelSignatories")]
        //[Authorize]
        public IEnumerable<ClsModelSignatories> GetSignatories()
        {
            List<ClsModelSignatories> MSSQLClsModelSignatories1 = new List<ClsModelSignatories>();
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();

            mycommand = new SqlCommand($"SELECT SignatoryID, Name, Position FROM tblAuthorizedSignatories ORDER by SignatoryID", myconnection);
            dr = mycommand.ExecuteReader();
            while (dr.Read())
            {

                ClsModelSignatories ClsModelSignatories1 = new ClsModelSignatories
                {
                    SID = dr["SignatoryID"].ToString(),
                    Name = dr["Name"].ToString(),
                    Position = dr["Position"].ToString()
                };
                MSSQLClsModelSignatories1.Add(ClsModelSignatories1);
            }
            dr.Close();
            myconnection.Close();
            return MSSQLClsModelSignatories1;
        }


        //[HttpGet]
        //[Route("API/WebAPI/GetProductsDetails")]
        //[Authorize]
        //public  List<ClsModelProductsDetails> GetProductsDetails(string strStockNumber, string strSPO)
        //{
        //    double varplvarSPPC, varplvarSPPI, varplvarSPPP;
        //    List<ClsModelProductsDetails> MSSQLClsModelProductsDetails = new List<ClsModelProductsDetails>();
        //    myconnection = new SqlConnection( new ClsGetConnection().PlsConnect()); 
        //    myconnection.Open();

        //    mycommand = new SqlCommand($"Select *  FROM tblStocks WHERE StockNumber=@_StockNumber", myconnection);
        //    mycommand.Parameters.AddWithValue("_StockNumber", strStockNumber);
        //    dr = mycommand.ExecuteReader();
        //    dr.Read();
        //    if (strSPO == "01")
        //    {

        //        varplvarSPPC = double.Parse(dr["SPPC1"].ToString());
        //        varplvarSPPI = double.Parse(dr["SPPI1"].ToString());
        //        varplvarSPPP = double.Parse(dr["SPPP1"].ToString());

        //    }
        //    else if (strSPO == "02")
        //    {
        //        varplvarSPPC = double.Parse(dr["SPPC2"].ToString());
        //        varplvarSPPI = double.Parse(dr["SPPI2"].ToString());
        //        varplvarSPPP = double.Parse(dr["SPPP2"].ToString());
        //    }
        //    else if (strSPO == "03")
        //    {
        //        varplvarSPPC = double.Parse(dr["SPPC3"].ToString());
        //        varplvarSPPI = double.Parse(dr["SPPI3"].ToString());
        //        varplvarSPPP = double.Parse(dr["SPPP3"].ToString());
        //    }
        //    else if (strSPO == "04")
        //    {
        //        varplvarSPPC = double.Parse(dr["SPPC4"].ToString());
        //        varplvarSPPI = double.Parse(dr["SPPI4"].ToString());
        //        varplvarSPPP = double.Parse(dr["SPPP4"].ToString());
        //    }
        //    else if (strSPO == "05")
        //    {
        //        varplvarSPPC = double.Parse(dr["SPPC5"].ToString());
        //        varplvarSPPI = double.Parse(dr["SPPI5"].ToString());
        //        varplvarSPPP = double.Parse(dr["SPPP5"].ToString());
        //    }
        //    else if (strSPO == "06")
        //    {
        //        varplvarSPPC = double.Parse(dr["SPPC6"].ToString());
        //        varplvarSPPI = double.Parse(dr["SPPI6"].ToString());
        //        varplvarSPPP = double.Parse(dr["SPPP6"].ToString());
        //    }
        //    else if (strSPO == "07")
        //    {
        //        varplvarSPPC = double.Parse(dr["SPPC7"].ToString());
        //        varplvarSPPI = double.Parse(dr["SPPI7"].ToString());
        //        varplvarSPPP = double.Parse(dr["SPPP7"].ToString());
        //    }
        //    else if (strSPO == "08")
        //    {
        //        varplvarSPPC = double.Parse(dr["SPPC8"].ToString());
        //        varplvarSPPI = double.Parse(dr["SPPI8"].ToString());
        //        varplvarSPPP = double.Parse(dr["SPPP8"].ToString());
        //    }
        //    else if (strSPO == "09")
        //    {
        //        varplvarSPPC = double.Parse(dr["SPPC9"].ToString());
        //        varplvarSPPI = double.Parse(dr["SPPI9"].ToString());
        //        varplvarSPPP = double.Parse(dr["SPPP9"].ToString());
        //    }
        //    else if (strSPO == "10")
        //    {
        //        varplvarSPPC = double.Parse(dr["SPPC10"].ToString());
        //        varplvarSPPI = double.Parse(dr["SPPI10"].ToString());
        //        varplvarSPPP = double.Parse(dr["SPPP10"].ToString());
        //    }
        //    else
        //    {
        //        varplvarSPPC = double.Parse(dr["SPPC1"].ToString());
        //        varplvarSPPI = double.Parse(dr["SPPI1"].ToString());
        //        varplvarSPPP = double.Parse(dr["SPPP1"].ToString());
        //    }

        //    ClsModelProductsDetails ClsModelProductsDetails1 = new ClsModelProductsDetails
        //    {
        //        plvarib = double.Parse(dr["IB"].ToString()),
        //        plvarpiece = double.Parse(dr["Piece"].ToString()),
        //        plvarUCost = double.Parse(dr["UCost"].ToString()),
        //        plsvarUMCS = dr["UMCS"].ToString(),
        //        plsvarUMIB = dr["UMIB"].ToString(),
        //        plsvarUMPC = dr["UMPC"].ToString(),
        //        plsvarVC = double.Parse(dr["VC"].ToString()),
        //        plsvarVatSetup = bool.Parse(dr["VatSetup"].ToString()),
        //        plvarSPPC = varplvarSPPC,
        //        plvarSPPP = varplvarSPPP,
        //        plvarSPPI = varplvarSPPI,
        //        ClsModelUM = new ClsGetSomething().GetUm(int.Parse(dr["IB"].ToString()), dr["UMCS"].ToString(), dr["UMIB"].ToString(), dr["UMPC"].ToString())
        //    };
        //    MSSQLClsModelProductsDetails.Add(ClsModelProductsDetails1);


        //    dr.Close();
        //    myconnection.Close();
        //    return MSSQLClsModelProductsDetails;
        //}


        [HttpGet]
        [Route("API/WebAPI/GetVATRate")]
        //[Authorize]
        public async Task<double> GetVATRate()
        {
            string plsVATRate;
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();

            mycommand = new SqlCommand("Select VAT FROM tblVat", myconnection);
            dr = mycommand.ExecuteReader();
            dr.Read();
            plsVATRate = ((Convert.ToDouble(dr["VAT"]) / 100) + 1).ToString();

            dr.Close();
            myconnection.Close();
            return Convert.ToDouble(plsVATRate);
        }

        [HttpGet]
        [Route("API/WebAPI/GetTaxWithheldRate")]
        //[Authorize]
        public async Task<double> GetTaxWithheldRate(string strTWHCode)
        {
            string result;
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();

            mycommand = new SqlCommand($"SELECT * FROM tblTaxWithHeldRate WHERE TWHCode='{strTWHCode}'", myconnection);
            dr = mycommand.ExecuteReader();
            dr.Read();

            result = (Convert.ToDouble(dr["TWHRate"]) / 100).ToString("N2");

            dr.Close();
            myconnection.Close();
            return Convert.ToDouble(result);
        }

        [HttpGet]
        [Route("API/WebAPI/GetPA")]
        //[Authorize]
        public IEnumerable<ClsModelPA> GetPA()
        {
            List<ClsModelPA> MSSQLClsModelPA = new List<ClsModelPA>();

            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();

            mycommand = new SqlCommand("SELECT PA,AT FROM viewpa", myconnection);
            dr = mycommand.ExecuteReader();
            while (dr.Read()) 
            {
                ClsModelPA ClsModelPA1 = new ClsModelPA()
                {
                    PA = dr["PA"].ToString(),
                    AT = dr["AT"].ToString()
                };
                MSSQLClsModelPA.Add(ClsModelPA1);
            }
            dr.Close();
            myconnection.Close();
            return MSSQLClsModelPA;
        }

        //[HttpGet]
        //[Route("API/WebAPI/GetSalesman")]
        ////[Authorize]
        //public IEnumerable<ClsModelSalesman> GetSalesman()
        //{
        //    List<ClsModelSalesman> MSSQLClsModelSalesman = new List<ClsModelSalesman>();

        //    myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
        //    myconnection.Open();

        //    mycommand = new SqlCommand("SELECT SMCode, SMDesc FROM tblSalesman WHERE Active=1 ORDER by SMDesc", myconnection);
        //    dr = mycommand.ExecuteReader();
        //    while (dr.Read())
        //    {
        //        ClsModelSalesman ClsModelSalesman1 = new ClsModelSalesman()
        //        {
        //            SMCode = dr["SMCode"].ToString(),
        //            SMDesc = dr["SMDesc"].ToString()
        //        };
        //        MSSQLClsModelSalesman.Add(ClsModelSalesman1);
        //    }
        //    dr.Close();
        //    myconnection.Close();
        //    return MSSQLClsModelSalesman;
        //}

        [HttpGet]
        [Route("API/WebAPI/GetAllName")]
        //[Authorize]
        public IEnumerable<ClsModelCustomer> GetAllCustomerName(string strCNCode)
        {
            List<ClsModelCustomer> MSSQLClsModelCustomer = new List<ClsModelCustomer>();
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand($"SELECT ControlNo, CustCode, CustName, SPCode  FROM tblCustomer WHERE  Active = 1 AND CNCode = '{strCNCode}' ORDER by CustName ", myconnection);
            dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
                ClsModelCustomer ClsModelCustomer1 = new ClsModelCustomer
                {
                    ControlNo = dr["ControlNo"].ToString(),
                    CustCode = dr["CustCode"].ToString(),
                    CustName = dr["CustName"].ToString(),
                    SPCode = dr["SPCode"].ToString(),

                };
                MSSQLClsModelCustomer.Add(ClsModelCustomer1);
            }
            dr.Close();
            myconnection.Close();
            return MSSQLClsModelCustomer;
        }

		//[HttpGet]
		//[Route("API/WebAPI/GetDivision")]
		//[Authorize]
		//public IEnumerable<ClsModelDivision> GetDivision()
		//{
		//    List<ClsModelDivision> MSSQLDivisionDesc = new List<ClsModelDivision>();

		//    myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//    myconnection.Open();

		//    mycommand = new SqlCommand("SELECT DivisionCode, DivisionDesc FROM tblDivision ORDER by DivisionDesc", myconnection);
		//    dr = mycommand.ExecuteReader();
		//    while (dr.Read())
		//    {
		//        ClsModelDivision ClsModelDivision1 = new ClsModelDivision()
		//        {
		//            DivisionCode = dr["DivisionCode"].ToString(),
		//            DivisionDesc = dr["DivisionDesc"].ToString()
		//        };
		//        MSSQLDivisionDesc.Add(ClsModelDivision1);
		//    }
		//    dr.Close();
		//    myconnection.Close();
		//    return MSSQLDivisionDesc;
		//}

		//[HttpGet]
		//[Route("API/WebAPI/GetDefaultValue")]
		//public async Task<ActionResult<ModelDefaultValue>> GetCustomerByCode(string cncode)
		//{
            
		//	using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());

		//	using var commandtblChannel = new SqlCommand("SELECT TOP 1 ChannelCode FROM tblChannel WHERE CNCode = @CNCode", connection);
		//	commandtblChannel.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });

		//	using var commandtblGeogArea = new SqlCommand("SELECT TOP 1 GACode FROM tblGeogArea WHERE CNCode = @CNCode", connection);
		//	commandtblGeogArea.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });

		//	using var commandtblSalesman = new SqlCommand("SELECT TOP 1 SMCode FROM tblSalesman WHERE CNCode = @CNCode", connection);
		//	commandtblSalesman.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });

		//	using var commandtblCollector = new SqlCommand("SELECT TOP 1 CollectCode FROM tblCollector WHERE CNCode = @CNCode", connection);
		//	commandtblCollector.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });

		//	await connection.OpenAsync();
		//	using var readertblChannel = await commandtblChannel.ExecuteReaderAsync();
		//	using var readertblGeogArea = await commandtblGeogArea.ExecuteReaderAsync();
		//	using var readertblSalesman = await commandtblSalesman.ExecuteReaderAsync();
		//	using var readertblCollector = await commandtblCollector.ExecuteReaderAsync();

		//	if (await readertblChannel.ReadAsync())
		//	{
  //              strChannelCode = readertblChannel["ChannelCode"].ToString();
		//	}
		//	if (await readertblGeogArea.ReadAsync())
		//	{
  //              strGACode = readertblGeogArea["GACode"].ToString();
		//	}
		//	if (await readertblSalesman.ReadAsync())
		//	{
  //              strSMCode = readertblSalesman["SMCode"].ToString();
		//	}
		//	if (await readertblCollector.ReadAsync())
		//	{
  //              strCollectCode = readertblCollector["CollectCode"].ToString();
		//	}

  //          { 
		//		var vardefaultvalue = new ModelDefaultValue
		//		{
		//			ChannelCode = strChannelCode,
		//			GACode = strGACode,
		//			SMCode = strSMCode,
		//			CollectCode = strCollectCode
		//		};

		//		return Ok(vardefaultvalue);
		//	}

		//	return NotFound(); // No matching customer
		//}

		[HttpGet]
		[Route("API/WebAPI/GetDefaultValue")]
		public async Task<ActionResult<ModelDefaultValue>> GetDefaultValue(string cncode)
		{
			string strChannelCode = "", strGACode = "", strSMCode = "", strCollectCode = "";

			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			await connection.OpenAsync();

			using (var commandtblChannel = new SqlCommand("SELECT TOP 1 ChannelCode FROM tblChannel WHERE CNCode = @CNCode", connection))
			{
				commandtblChannel.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });
				using var reader = await commandtblChannel.ExecuteReaderAsync();
				if (await reader.ReadAsync())
					strChannelCode = reader["ChannelCode"].ToString();
			}

			using (var commandtblGeogArea = new SqlCommand("SELECT TOP 1 GACode FROM tblGeogArea WHERE CNCode = @CNCode", connection))
			{
				commandtblGeogArea.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });
				using var reader = await commandtblGeogArea.ExecuteReaderAsync();
				if (await reader.ReadAsync())
					strGACode = reader["GACode"].ToString();
			}

			using (var commandtblSalesman = new SqlCommand("SELECT TOP 1 SMCode FROM tblSalesman WHERE CNCode = @CNCode ORDER BY SMCode", connection))
			{
				commandtblSalesman.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });
				using var reader = await commandtblSalesman.ExecuteReaderAsync();
				if (await reader.ReadAsync())
					strSMCode = reader["SMCode"].ToString();
			}

			using (var commandtblCollector = new SqlCommand("SELECT TOP 1 CollectCode FROM tblCollector WHERE CNCode = @CNCode", connection))
			{
				commandtblCollector.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });
				using var reader = await commandtblCollector.ExecuteReaderAsync();
				if (await reader.ReadAsync())
					strCollectCode = reader["CollectCode"].ToString();
			}

			//if (string.IsNullOrEmpty(strChannelCode) &&
			//	string.IsNullOrEmpty(strGACode) &&
			//	string.IsNullOrEmpty(strSMCode) &&
			//	string.IsNullOrEmpty(strCollectCode))
			//{
			//	return NotFound();
			//}

			var vardefaultvalue = new ModelDefaultValue
			{
				ChannelCode = strChannelCode,
				GACode = strGACode,
				SMCode = strSMCode,
				CollectCode = strCollectCode
			};

			return Ok(vardefaultvalue);
		}
	}
}
