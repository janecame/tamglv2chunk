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
    [Route("API/COA")]
	public class RodrigoListController : ControllerBase
	{
		SqlConnection myconnection;
		SqlCommand mycommand;
		SqlDataReader dr;

        //[HttpPost]
        //[Route("Duplicate/CheckDuplicate")]
        //public string CheckIfDuplicate(string FldTableName, string FldFieldName, string FldValueFieldName)
        //{
        //    myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
        //    myconnection.Open();
        //    string CheckNoTransact = string.Format("SELECT Count(*) FROM {0} WHERE {1}='" + FldValueFieldName + "'", FldTableName, FldFieldName);
        //    SqlCommand com = new SqlCommand(CheckNoTransact, myconnection);
        //    int CountData = int.Parse(com.ExecuteScalar().ToString());
        //    myconnection.Close();
        //    if (CountData > 0)
        //    {
        //        return "Yes";
        //    }
        //    else
        //    {
        //        return "No";
        //    }
        //}
        [HttpGet]
		[Route("GetModelViewMainAccount")]
        public IEnumerable<MdlMainAcct> GetModelViewMainAccount()
        {
            string SqlSentenceView;
            List<MdlMainAcct> MSSQL = new List<MdlMainAcct>();
            SqlSentenceView = $"SELECT * FROM tblTitleAcct ORDER BY AcctNo";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(SqlSentenceView, myconnection);
            dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
                MdlMainAcct Mdl1 = new MdlMainAcct
                {
                    AcctNo = dr["AcctNo"].ToString(),
                    TitleAcct = dr["TitleAcct"].ToString(),
                    FSClass = dr["FSClass"].ToString(),
                    FCCode = dr["FCCode"].ToString(),
                    SCCode = dr["SCCode"].ToString(),
                    NormalBal = dr["NormalBal"].ToString(),
                    UsageCode = dr["UsageCode"].ToString(),
                };
                MSSQL.Add(Mdl1);
            }
            myconnection.Close();
            return MSSQL;
        }

        [HttpGet]
        [Route("GetPAViewList")]
		public IEnumerable<MdlPA> GetPAViewList()
		{
		    List<MdlPA> MdlPAMSSQL = new List<MdlPA>();

		    string sqlStatement = "SELECT PA, AcctNo, TitleAcct, D1Code, D1Desc, D2Code, D2Desc FROM ViewSubAccountTitle ORDER BY PA";
		    myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		    myconnection.Open();
		    mycommand = new SqlCommand(sqlStatement, myconnection);
		    dr = mycommand.ExecuteReader();
		    while (dr.Read())
		    {
		        MdlPA MdlPA1 = new MdlPA
		        {
		            PA = dr["PA"].ToString(),
		            AcctNo = dr["AcctNo"].ToString(),
		            TitleAcct = dr["TitleAcct"].ToString(),
		            D1Code = dr["D1Code"].ToString(),
		            D1Desc = dr["D1Desc"].ToString(),
		            D2Code = dr["D2Code"].ToString(),
		            D2Desc = dr["D2Desc"].ToString(),
		        };
		        MdlPAMSSQL.Add(MdlPA1);
		    }
		    myconnection.Close();
		    return MdlPAMSSQL;
		}

		[HttpGet]
		[Route("GetModelViewTrialBal")]
		public IEnumerable<ModelViewTrialBal> GetModelViewTrialBal(DateTime varTDate, DateTime varEDate, string varCNCode)
		{
		    string SqlSentenceView;
		    List<ModelViewTrialBal> MSSQL = new List<ModelViewTrialBal>();
		    SqlSentenceView = $"SELECT TDate, AcctNo, TitleAcct, Debit, Credit, NormalBal FROM ViewTrialBalance  WHERE TDate BETWEEN '{varTDate}' AND  '{varEDate}' AND CNCode = '{varCNCode}'";
		    myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		    myconnection.Open();
		    mycommand = new SqlCommand(SqlSentenceView, myconnection);
		    dr = mycommand.ExecuteReader();
		    while (dr.Read())
		    {
		        ModelViewTrialBal MdlList = new ModelViewTrialBal
		        {
		            TDate = dr["TDate"].ToString(),
		            AcctNo = dr["AcctNo"].ToString(),
		            TitleAcct = dr["TitleAcct"].ToString(),
		            Debit = dr["Debit"].ToString(),
		            Credit = dr["Credit"].ToString(),
		            NormalBal = dr["NormalBal"].ToString(),
		        };
		        MSSQL.Add(MdlList);
		    }
		    myconnection.Close();
		    return MSSQL;
		}


		[HttpGet]
		[Route("Select/TitleAccount")]
		public IEnumerable<AcctTitle> GetListTitleAcct()
		{
			List<AcctTitle> ViewAcctTitle1MSSQL = new List<AcctTitle>();
			string SqlSentenceView = "SELECT AcctNo,TitleAcct FROM tblTitleAcct ORDER BY TitleAcct";
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(SqlSentenceView, myconnection);
			dr = mycommand.ExecuteReader();
			while (dr.Read())
			{
				AcctTitle AcctTitle1 = new AcctTitle
				{
					AcctNo = dr["AcctNo"].ToString(),
					TitleAcct = dr["TitleAcct"].ToString(),
				};
				ViewAcctTitle1MSSQL.Add(AcctTitle1);
			}
			myconnection.Close();
			return ViewAcctTitle1MSSQL;
		}

		[HttpGet]
		[Route("GFSWEBAPIList/FSList")]
		public IEnumerable<FSList> GetListFS()
		{
			List<FSList> FSListMSSQL = new List<FSList>();
			string SqlSentenceView = "SELECT Code, Description FROM tblCOAGrouping WHERE GroupCode = '01'";
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(SqlSentenceView, myconnection);
			dr = mycommand.ExecuteReader();
			while (dr.Read())
			{

				FSList FSList1 = new FSList
				{
					Code = dr["Code"].ToString(),
					Description = dr["Description"].ToString(),

				};
				FSListMSSQL.Add(FSList1);
			}
			myconnection.Close();
			return FSListMSSQL;
		}
		[HttpGet]
		[Route("GFSWEBAPIList/FCList")]
		public IEnumerable<FCList> GetListFC()
		{
			List<FCList> FCListMSSQL = new List<FCList>();
			string SqlSentenceView = "SELECT FCCode, FCDesc FROM tblFSFirstCaption";
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(SqlSentenceView, myconnection);
			dr = mycommand.ExecuteReader();
			while (dr.Read())
			{

				FCList FCList1 = new FCList
				{
					FCCode = dr["FCCode"].ToString(),
					FCDesc = dr["FCDesc"].ToString(),
					//FCSort = dr["FCSort"].ToString(),

				};
				FCListMSSQL.Add(FCList1);
			}
			myconnection.Close();
			return FCListMSSQL;
		}
		[HttpGet]
		[Route("GFSWEBAPIList/SCList")]
		public IEnumerable<SCList> GetListSC()
		{

			List<SCList> SCListMSSQL = new List<SCList>();
			string SqlSentenceView = "SELECT SCCode, Description FROM tblFSSecondCaption";
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(SqlSentenceView, myconnection);
			dr = mycommand.ExecuteReader();
			while (dr.Read())
			{
				SCList SCList1 = new SCList
				{
					SCCode = dr["SCCode"].ToString(),
					Description = dr["Description"].ToString(),
				};
				SCListMSSQL.Add(SCList1);
			}
			myconnection.Close();
			return SCListMSSQL;
		}
		[HttpGet]
		[Route("GFSWEBAPIList/NormalBalList")]
		public IEnumerable<NormalBal> GetNormalBalList()
		{
			List<NormalBal> NormalBalMSSQL = new List<NormalBal>();
			string SqlSentenceView = "SELECT Code, Description FROM tblCOAGrouping WHERE GroupCode = '02'";
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(SqlSentenceView, myconnection);
			dr = mycommand.ExecuteReader();
			while (dr.Read())
			{
				NormalBal NormalBal1 = new NormalBal
				{
					Code = dr["Code"].ToString(),
					Description = dr["Description"].ToString(),

				};
				NormalBalMSSQL.Add(NormalBal1);
			}
			myconnection.Close();
			return NormalBalMSSQL;
		}
		[HttpGet]
		[Route("GFSWEBAPIList/UsageCodeList")]
		public IEnumerable<ViewUsageCode> GetListUsageCode()
		{
			List<ViewUsageCode> ViewUsageCodeMSSQL = new List<ViewUsageCode>();
			string SqlSentenceView = "SELECT UsageCode, UsageDesc FROM tblClassificationUsage ORDER BY UsageDesc";
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(SqlSentenceView, myconnection);
			dr = mycommand.ExecuteReader();
			while (dr.Read())
			{
				ViewUsageCode ViewUsageCode1 = new ViewUsageCode
				{
					UsageCode = dr["UsageCode"].ToString(),
					UsageDesc = dr["UsageDesc"].ToString(),
				};
				ViewUsageCodeMSSQL.Add(ViewUsageCode1);
			}
			myconnection.Close();
			return ViewUsageCodeMSSQL;
		}
		[HttpGet]
		[Route("GFSWEBAPIList/ListOfAccountTitle")]
		public AcctTitle GetListUpdate(string strURIAcctTitle2)
		{
			AcctTitle ViewListAcctTitleMSSQL = new AcctTitle();
			string SqlSentenceView = $"SELECT * FROM tblTitleAcct Where AcctNo =  '{strURIAcctTitle2}' ";
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(SqlSentenceView, myconnection);
			dr = mycommand.ExecuteReader();
			dr.Read();
			if (dr.HasRows)
			{
				ViewListAcctTitleMSSQL = new AcctTitle
				{
					AcctNo = dr["AcctNo"].ToString(),
					TitleAcct = dr["TitleAcct"].ToString(),
					FSClass = dr["FSClass"].ToString(),
					FCCode = dr["FCCode"].ToString(),
					SCCode = dr["SCCode"].ToString(),
					NormalBal = dr["NormalBal"].ToString(),
					UsageCode = dr["UsageCode"].ToString(),
					
				};
				//ViewListAcctTitleMSSQL.Add(AcctTitle1);
			}
			myconnection.Close();
			return ViewListAcctTitleMSSQL;
		}


		[HttpGet]
        [Route("Departments/GetDepartments")]
        public IActionResult GetDepartments()
        {
            try
            {
                List<DepartmentModel> departments = new List<DepartmentModel>();
                string connectionString = new ClsGetConnection().PlsConnect();
                string sqlStatement = "SELECT D1Code, D1Desc FROM tblDept1";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(sqlStatement, connection);
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        DepartmentModel department = new DepartmentModel
                        {
                            D1Code = reader["D1Code"].ToString(),
                            D1Desc = reader["D1Desc"].ToString()
                        };
                        departments.Add(department);
                    }

                    reader.Close();
                }

                return Ok(departments);
            }
            catch (Exception ex)
            {
                return BadRequest($"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("Departments/GetDepartments2")]
        public IActionResult GetDepartments2()
        {
            try
            {
                List<DepartmentModel2> departments = new List<DepartmentModel2>();
                string connectionString = new ClsGetConnection().PlsConnect();
                string sqlStatement = "SELECT D2Code, D2Desc FROM tblDept2";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(sqlStatement, connection);
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        DepartmentModel2 department = new DepartmentModel2
                        {
                            D2Code = reader["D2Code"].ToString(),
                            D2Desc = reader["D2Desc"].ToString()
                        };
                        departments.Add(department);
                    }

                    reader.Close();
                }

                return Ok(departments);
            }
            catch (Exception ex)
            {
                return BadRequest($"Internal server error: {ex.Message}");
            }
        }


        [HttpGet]
        [Route("AccountTitle/GetPA")]
        public IActionResult GetPA()
        {
            try
            {

                List<PostingAccount> PostingAccountPA = new List<PostingAccount>();
                string connectionString = new ClsGetConnection().PlsConnect();
                string sqlStatement = "SELECT * FROM ViewPA ORDER BY AT ASC";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(sqlStatement, connection);
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        PostingAccount PostingAccountPA1 = new PostingAccount
                        {
                            PA = reader["PA"].ToString(),
                            AT = reader["AT"].ToString(),
                            D2Desc = reader["D2Desc"].ToString(),
                            D1Desc = reader["D1Desc"].ToString(),
                            AcctNo = reader["AcctNo"].ToString(),
                            D1Code = reader["D1Code"].ToString(),
                            D2Code = reader["D2Code"].ToString(),
                            //Rownum = int.Parse(reader["Rownum"].ToString())
                        };
                        PostingAccountPA.Add(PostingAccountPA1);
                    }

                    reader.Close();
                }

                return Ok(PostingAccountPA);
            }
            catch (Exception ex)
            {
                return BadRequest($"Internal server error: {ex.Message}");
            }
        }


        [HttpGet]
        [Route("AccountTitle/GetAccountTitle")]
        public IActionResult GetAccountTitle()
        {
            try
            {
                List<AccountTitle> AccountTitles = new List<AccountTitle>();
                string connectionString = new ClsGetConnection().PlsConnect();
                string sqlStatement = "SELECT AcctNo, TitleAcct FROM tblTitleAcct";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand(sqlStatement, connection);
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        AccountTitle AccountTitle = new AccountTitle
                        {
                            AccountNo = reader["AcctNo"].ToString(),
                            AcctTitle = reader["TitleAcct"].ToString()
                        };
                        AccountTitles.Add(AccountTitle);
                    }

                    reader.Close();
                }

                return Ok(AccountTitles);
            }
            catch (Exception ex)
            {
                return BadRequest($"Internal server error: {ex.Message}");
            }
        }


        [HttpGet]
        [Route("GetNextDept1Code")]
        public IActionResult GetNextDept1Code()
        {
            try
            {
                string nextCode = "";
                using (SqlConnection connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand("SELECT TOP 1 D1Code FROM tblDept1 ORDER BY D1Code DESC", connection);
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        string lastCode = reader["D1Code"].ToString();
                        int nextNumber = int.Parse(lastCode) + 1;
                        nextCode = nextNumber.ToString().PadLeft(4, '0');
                    }
                    else
                    {
                        nextCode = "0001"; // If no records found, start with 0001
                    }
                    reader.Close();
                }
                return Ok(nextCode);
            }
            catch (Exception ex)
            {
                return BadRequest($"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("GetNextDept2Code")]
        public IActionResult GetNextDept2Code()
        {
            try
            {
                string nextCode = "";
                using (SqlConnection connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand("SELECT TOP 1 D2Code FROM tblDept2 ORDER BY D2Code DESC", connection);
                    SqlDataReader reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        string lastCode = reader["D2Code"].ToString();
                        int nextNumber = int.Parse(lastCode) + 1;
                        nextCode = nextNumber.ToString().PadLeft(4, '0');
                    }
                    else
                    {
                        nextCode = "0001"; // If no records found, start with 0001
                    }
                    reader.Close();
                }
                return Ok(nextCode);
            }
            catch (Exception ex)
            {
                return BadRequest($"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        [Route("ListEntry/DuplicatePA")]
        public int GetDuplicateCheckWriterSetup(string PA)
        {
            string SqlSentenceView = @"SELECT COUNT(*) FROM tblPA WHERE LOWER(REPLACE(PA, ' ', '')) = LOWER(REPLACE(@PA, ' ', ''))";

            using (var myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                myconnection.Open();
                using (var mycommand = new SqlCommand(SqlSentenceView, myconnection))
                {
                    mycommand.Parameters.Add(new SqlParameter("@PA", SqlDbType.VarChar) { Value = PA });

                    int count = (int)mycommand.ExecuteScalar();

                    return count > 0 ? 1 : 0;
                }
            }
        }


        [HttpGet]
        [Route("GetSellingPriceOption")]
        //[Authorize]
        public IEnumerable<ClsModelSellingPriceOption> GetSPOption()
        {
            List<ClsModelSellingPriceOption> ClsModelSellingPriceOptionMSSQL = new List<ClsModelSellingPriceOption>();
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand("SELECT SPCode, SPDesc FROM tblSPOption ORDER BY SPCode", myconnection);
            dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
				ClsModelSellingPriceOption ClsModelSellingPriceOption1 = new ClsModelSellingPriceOption()
                {
                    SPCode = dr["SPCode"].ToString(),
                    SPDesc = dr["SPDesc"].ToString()
                };
				ClsModelSellingPriceOptionMSSQL.Add(ClsModelSellingPriceOption1);
            }
            dr.Close();
            myconnection.Close();
            return ClsModelSellingPriceOptionMSSQL;
        }


        //[HttpGet]
        //[Route("GetProducts")]
        ////[Authorize]
        //public IEnumerable<ClsModelProduct> GetProducts()
        //{
        //    List<ClsModelProduct> MSSQLClsModelProduct = new List<ClsModelProduct>();

        //    myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
        //    myconnection.Open();

        //    mycommand = new SqlCommand("SELECT StockNumber, StockDesc FROM tblStocks", myconnection);
        //    dr = mycommand.ExecuteReader();
        //    while (dr.Read())
        //    {
        //        ClsModelProduct ClsModelProduct1 = new ClsModelProduct()
        //        {
        //            productNo = dr["StockNumber"].ToString(),
        //            productDesc = dr["StockDesc"].ToString()
        //        };
        //        MSSQLClsModelProduct.Add(ClsModelProduct1);
        //    }
        //    dr.Close();
        //    myconnection.Close();
        //    return MSSQLClsModelProduct;
        //}

        //Company Details
        [HttpGet]
        [Route("GetCompany")]

        public IEnumerable<ClsModelCompany> GetCompany()
        {
            List<ClsModelCompany> MSSQLClsModelCompany = new List<ClsModelCompany>();
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();

            mycommand = new SqlCommand("SELECT CName, CAddress  FROM tblCompanyName", myconnection);
            dr = mycommand.ExecuteReader(0);
            while (dr.Read())
            {
                ClsModelCompany ClsModelCompany1 = new ClsModelCompany()
                {
                    CompanyName = dr["CName"].ToString(),
                    Address = dr["CAddress"].ToString(),
                    //TIN = dr["TIN"].ToString(),

                };
                MSSQLClsModelCompany.Add(ClsModelCompany1);
            }
            dr.Close();
            myconnection.Close();
            return MSSQLClsModelCompany;
        }



    }

}