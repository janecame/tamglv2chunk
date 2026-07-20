using TAMGLWebAPI.FldrClass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace TAMGLWebAPI.Controllers
{
	
	[ApiController]
	public class FrancisAutoNumController : ControllerBase
	{

		//[HttpGet]
		//[Route("API/WebAPI/GetCategoryAutoNum")]
		//public async Task<string> GetCategoryAutoNum()
		//{
		//	 return new ClsFrancisAutoNum().GetCategoryAutoNum();
		//}

		//[HttpGet]
		//[Route("API/WebAPI/GetChannelAutoNum")]
		//public async Task<string> GetChannelAutoNum()
		//{
		//	return new ClsFrancisAutoNum().GetChannelAutoNum();
		//}

		//[HttpGet]
		//[Route("API/WebAPI/GetSalesmanAutoNum")]
		//public async Task<string> GetSalesmanAutoNum()
		//{
		//	return new ClsFrancisAutoNum().GetSalesmanAutoNum();
		//}

		//[HttpGet]
		//[Route("API/WebAPI/GetCollectorAutoNum")]
		//public async Task<string> GetCollectorAutoNum()
		//{
		//	return new ClsFrancisAutoNum().GetCollectorAutoNum();
		//}

		//[HttpGet]
		//[Route("API/WebAPI/GetGeogAreaAutoNum")]
		//public async Task<string> GetGeogAreaAutoNum()
		//{
		//	return new ClsFrancisAutoNum().GetGeogAreaAutoNum();
		//}

		[HttpGet]
		[Route("API/WebAPI/GetAutoNum")]
		public async Task<string> GetAutoNum(string strVoucher, string strCnCode)
		{

			return await new ClsAutoNum().GetVoucherAutoNum(strVoucher, strCnCode);
		}

		// For Main 6 
		[HttpGet]
		[Route("API/WebAPI/GetAutoNum6")]
		public async Task<string> GetAutoNum6(string? strVoucher, string strCnCode)
		{
			return await new ClsAutoNum().GetVoucherMain6AutoNum(strVoucher, strCnCode);
		}

		[HttpGet]
		[Route("API/WebAPI/GetLastDocNUM")]
		public async Task<string> GetLastDocNum(string strURIVoucher, string strURICNCode)
		{

			return await new ClsFrancisAutoNum().GetLastDocNumAsync(strURIVoucher, strURICNCode);
		}

		[HttpGet]
		[Route("API/WebAPI/GetLastDocNUMMain6")]
		public async Task<string> GetLastDocNum6(string strURIVoucher, string strURICNCode)
		{

			return new ClsFrancisAutoNum().GetLastDocNum6(strURIVoucher, strURICNCode);
		}

        [HttpGet]
        [Route("API/WebAPI/GetAutoNumPickList")]
        public async Task<string> GetAutoNumPickList(string strURIVoucher, string strURICNCode)
        {
            return await new ClsFrancisAutoNum().GetPLAutoNum(strURIVoucher, strURICNCode);
        }

		[HttpGet]
		[Route("API/WebAPI/GetLastDocNumPickListSO")]
		public async Task<string> GetLastDocNumPickListSO(string strURIVoucher, string strURICNCode)
		{

			return new ClsFrancisAutoNum().GetLastPickListNo(strURIVoucher, strURICNCode);
		}

        [HttpGet]
        [Route("API/WebAPI/GetLastDocNUMPO1")]
        public async Task<string> GetLastDocNumPO1(string strURIVoucher, string strURICNCode)
        {

            return new ClsFrancisAutoNum().GetLastDocNumPO(strURIVoucher, strURICNCode);
        }

        [HttpGet]
        [Route("API/WebAPI/GetUserAutonum")]
        public async Task<string> GetUsersAutoNum()
        {

			return new ClsAutoNum().GetUserAutoNum();
        }

		[HttpGet]
		[Route("API/WebAPI/GetVariousAutoNum")]
		public async Task<string> GetVariousAutoNum(string tblName, string varCode, int varLength)
		{

			return await new ClsAutoNum().AutoNumber(tblName, varCode, varLength);
		}

		[HttpGet]
		[Route("API/WebAPI/GetVariousCNCodeAutoNum")]
		public async Task<string> GetVariousCNCodeAutoNum(string tblName, string varCode, int varlength, string varCNCode)
		{

			return await new ClsAutoNum().AutoNumberEntry(tblName, varCode, varlength, varCNCode);
		}

        [HttpGet]
        [Route("API/WebAPI/GetMain4AutoNum")]
        public async Task<string> GetAutoNumMain4(string strVoucher, string strCnCode)
        {

            return await new ClsAutoNum().GetVoucherMain4AutoNum(strVoucher, strCnCode);
        }

        [HttpGet]
        [Route("API/WebAPI/GetLastDocNUMMain4")]
        public async Task<string> GetLastDocNumMain4(string strURIVoucher, string strURICNCode)
        {

            return new ClsFrancisAutoNum().GetLastDocNumMain4(strURIVoucher, strURICNCode);
        }


        [HttpGet]
        [Route("API/WebAPI/GetLastDRNum")]
        public async Task<string> GetLastDRNum( string strURICNCode)
        {

            return new ClsFrancisAutoNum().GetLastDRNum( strURICNCode);
        }
    }
}
