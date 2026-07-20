using TAMGLWebAPI.FldrClass;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace TAMGLWebAPI.Controllers
{
    [ApiController]
    public class MobileLoginController : ControllerBase
    {
        SqlConnection myconnection;
        SqlCommand mycommand;
       
        
        [HttpGet]
        [Route("API/SWMGLWebAPI/Login/GetSalesmanExist")]
        public string GetUserExist(string pristrUserNameLog)
        {
			using (var conn = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var cmd = new SqlCommand("SELECT COUNT(*) FROM tblSalesman WHERE SMDesc = @SMDesc", conn))
			{
				cmd.Parameters.Add(new SqlParameter("@SMDesc", SqlDbType.VarChar, 50) { Value = pristrUserNameLog });

				conn.Open();
				int count = (int)cmd.ExecuteScalar();

				return count > 0 ? "1" : "2";
			}


			//myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			//myconnection.Open();
			

   //         string CheckNoTransact = string.Format("SELECT Count(*) FROM tblSalesman WHERE SMDesc = '" + pristrUserNameLog + "'");
   //         SqlCommand com = new SqlCommand(CheckNoTransact, myconnection);
   //         int CountData = int.Parse(com.ExecuteScalar().ToString());
   //         myconnection.Close();

   //         if (CountData > 0)
   //         {
   //             return "1"; //User Exists
   //         }
   //         else
   //         {
   //             return "2";//user doesnt exist
   //         }
        }

        [HttpGet]
        [Route("API/SWMGLWebAPI/Login/CheckSalesmanPWord")]
        public string GetPWordResult(string pristrUserNameLog, string pristrPWordLog)
        {
			using (var conn = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var cmd = new SqlCommand("SELECT SMPWord FROM tblSalesman WHERE SMDesc = @SMDesc", conn))
			{
				cmd.Parameters.Add(new SqlParameter("@SMDesc", SqlDbType.VarChar, 50) { Value = pristrUserNameLog });

				conn.Open();
				object result = cmd.ExecuteScalar();
				string dbPassword = result == DBNull.Value ? null : (string)result;

				return dbPassword != null && verifyMd5Hash(pristrPWordLog, dbPassword) ? "1" : "2";
			}


			//myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			//myconnection.Open();

			//string strDBPassword = string.Format("SELECT SMPWord FROM tblSalesman WHERE SMDesc = '" + pristrUserNameLog + "'");
   //         SqlCommand comPWord = new SqlCommand(strDBPassword, myconnection);
   //         string GetPWord = comPWord.ExecuteScalar().ToString();
   //         myconnection.Close();

   //         if (verifyMd5Hash(pristrPWordLog, GetPWord))
   //         {
   //             return "1";//OK
   //         }
   //         else
   //         {
   //             return "2";//Not ok
   //         }
        }

        [HttpGet]
        [Route("API/SWMGLWebAPI/Login/GetOldPWord")]
        public string GetOldPasswordOK(string pristrLogInName, string pristrPWordLog = null)
        {
			using (var conn = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var cmd = new SqlCommand("SELECT SMPWord FROM tblSalesman WHERE SMDesc = @SMDesc", conn))
			{
				cmd.Parameters.Add(new SqlParameter("@SMDesc", SqlDbType.VarChar, 50) { Value = pristrLogInName });

				conn.Open();
				object result = cmd.ExecuteScalar();
				string dbPassword = result == DBNull.Value ? null : (string)result;

				if (string.IsNullOrEmpty(dbPassword) && !string.IsNullOrEmpty(pristrPWordLog))
					return "3"; // null record, but old password provided

				if (string.IsNullOrEmpty(dbPassword) && string.IsNullOrEmpty(pristrPWordLog))
					return "1"; // OK (both null)

				return dbPassword != null && verifyMd5Hash(pristrPWordLog, dbPassword) ? "1" : "2";
			}

			//myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			//myconnection.Open();

			//string strDBPassword = string.Format("SELECT SMPWord FROM tblSalesman WHERE SMDesc = '" + pristrLogInName + "'");
   //         SqlCommand comPWord = new SqlCommand(strDBPassword, myconnection);
   //         string GetPWord = comPWord.ExecuteScalar().ToString();
   //         myconnection.Close();

   //         if (string.IsNullOrEmpty(GetPWord) && pristrPWordLog != null)
   //         {
   //             return "3";//null record not null old password
   //         }
   //         else if (string.IsNullOrEmpty(GetPWord) && string.IsNullOrEmpty(pristrPWordLog))
   //         {
   //             return "1";//OK
   //         }
   //         else if (verifyMd5Hash(pristrPWordLog, GetPWord))
   //         {
   //             return "1";//OK
   //         }
   //         else
   //         {
   //             return "2";//Not ok
   //         }
        }

        [HttpGet]
        [Route("API/SWMGLWebAPI/Login/PutNewPWord")]
        public HttpResponseMessage PostNewPassword(string pristrLogInName, string pristrNewPWord)
        {
			using (var conn = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var cmd = new SqlCommand("UPDATE tblSalesman SET SMPWord = @_SMPWord WHERE SMDesc = @SMDesc", conn))
			{
				cmd.Parameters.Add(new SqlParameter("@_SMPWord", SqlDbType.VarChar, 50) { Value = getMd5Hash(pristrNewPWord) });
				cmd.Parameters.Add(new SqlParameter("@SMDesc", SqlDbType.VarChar, 50) { Value = pristrLogInName });

				conn.Open();
				int rowsAffected = cmd.ExecuteNonQuery();

				// Optional: check rowsAffected for success/failure
				return new HttpResponseMessage(HttpStatusCode.OK);
			}

			//string sqlstatement;
   //         sqlstatement = "UPDATE tblSalesman SET SMPWord=@_SMPWord WHERE SMDesc='" + pristrLogInName + "'";

			//myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			//myconnection.Open();
			//mycommand = new SqlCommand(sqlstatement, myconnection);
   //         mycommand.Parameters.Add("_SMPWord", SqlDbType.VarChar).Value = getMd5Hash(pristrNewPWord);
   //         int n1 = mycommand.ExecuteNonQuery();
   //         myconnection.Close();
   //         return new HttpResponseMessage(HttpStatusCode.OK);
        }

        static bool verifyMd5Hash(string input, string hash)
        {
            // Hash the input.
            string hashOfInput = getMd5Hash(input);

            // Create a StringComparer an compare the hashes.
            StringComparer comparer = StringComparer.OrdinalIgnoreCase;

            if (0 == comparer.Compare(hashOfInput, hash))
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        static string getMd5Hash(string input)
        {
            // Create a new instance of the MD5CryptoServiceProvider object.
            MD5 md5Hasher = MD5.Create();

            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(input));

            // Create a new Stringbuilder to collect the bytes
            // and create a string.
            StringBuilder sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data 
            // and format each one as a hexadecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            // Return the hexadecimal string.
            return sBuilder.ToString();
        }
    }
}
