using TAMGLWebAPI.FldrClass;
using TAMGLWebAPI.FldrModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace TAMGLWebAPI.Controllers
{
	
	[ApiController]
	public class FrancisListController : ControllerBase
	{
		SqlConnection myconnection;
		SqlCommand mycommand;
		SqlDataReader myreader, dr;

		
		[HttpGet]
		[Route("API/Basic/GetCategoryList")]
		public async Task<ActionResult<IEnumerable<ModeltblCategory>>> GetCategoryList(string cncode)
		{
			var result = new List<ModeltblCategory>();
			var query = "SELECT CatCode, CatDesc FROM tblCategory WHERE CNCode = @CNCode ORDER BY CatDesc";

			try
			{
				using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var cmd = new SqlCommand(query, conn);
				cmd.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });

				await conn.OpenAsync();
				using var reader = await cmd.ExecuteReaderAsync();
				while (await reader.ReadAsync())
				{
					result.Add(new ModeltblCategory
					{
						CatCode = reader["CatCode"].ToString(),
						CatDesc = reader["CatDesc"].ToString()
					});
				}
				return Ok(result);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Error retrieving category list: {ex.Message}");
			}
		}

		[HttpGet]
		[Route("API/Basic/GetChannelList")]
		public async Task<ActionResult<IEnumerable<ModeltblChannel>>> GetChannelList(string cncode)
		{
			var result = new List<ModeltblChannel>();
			var query = "SELECT ChannelCode, ChannelDesc FROM tblChannel WHERE CNCode = @CNCode ORDER BY ChannelDesc";

			try
			{
				using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var cmd = new SqlCommand(query, conn);
				cmd.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });

				await conn.OpenAsync();
				using var reader = await cmd.ExecuteReaderAsync();
				while (await reader.ReadAsync())
				{
					result.Add(new ModeltblChannel
					{
						ChannelCode = reader["ChannelCode"].ToString(),
						ChannelDesc = reader["ChannelDesc"].ToString()
					});
				}
				return Ok(result);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Error retrieving channel list: {ex.Message}");
			}
		}

		[HttpGet]
		[Route("API/Basic/GetSalesmanList")]
		public async Task<ActionResult<IEnumerable<ModeltblSalesman>>> GetSalesmanList(string cncode)
		{
			var result = new List<ModeltblSalesman>();
			var query = "SELECT SMCode, SMDesc, WHCode, WHDesc, Active  FROM ViewSalesman WHERE CNCode = @CNCode ORDER BY SMDesc";

			try
			{
				using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var cmd = new SqlCommand(query, conn);
				cmd.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });

				await conn.OpenAsync();	
				using var reader = await cmd.ExecuteReaderAsync();
				while (await reader.ReadAsync())
				{
					result.Add(new ModeltblSalesman
					{
						SMCode = reader["SMCode"].ToString(),
						SMDesc = reader["SMDesc"].ToString(),
						WHDesc = reader["WHDesc"].ToString(),
						WHCode = reader["WHCode"].ToString(),
						Active = Convert.ToBoolean(reader["Active"]),

					});
				}
				return Ok(result);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Error retrieving salesman list: {ex.Message}");
			}
		}


		[HttpGet]
		[Route("API/Basic/GetCheckSalesmanDuplicate")]
		public async Task<IActionResult> GetCheckSalesmanDuplicate(string cncode, string smdesc, string smcode)
		{
			try
			{
				using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());

				var query = @" SELECT COUNT(*) FROM tblSalesman WHERE CNCode = @CNCode AND LTRIM(RTRIM(UPPER(SMDesc))) = LTRIM(RTRIM(UPPER(@SMDesc))) AND SMCode <> @SMCode";


				using var cmd = new SqlCommand(query, conn);
				cmd.Parameters.AddWithValue("@CNCode", cncode);
				cmd.Parameters.AddWithValue("@SMDesc", smdesc);
				cmd.Parameters.AddWithValue("@SMCode", smcode);

				await conn.OpenAsync();
				int count = (int)await cmd.ExecuteScalarAsync();

				return Ok(new
				{
					exists = count > 0
				});
			}
			catch (Exception ex)
			{
				return StatusCode(500, ex.Message);
			}
		}



		[HttpGet]
		[Route("API/Basic/GetCollectorList")]
		public async Task<ActionResult<IEnumerable<ModeltblCollector>>> GetCollectorList(string cncode)
		{
			var result = new List<ModeltblCollector>();
			var query = "SELECT CollectCode, CollectName FROM tblCollector WHERE CNCode = @CNCode ORDER BY CollectName";

			try
			{
				using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var cmd = new SqlCommand(query, conn);
				cmd.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });

				await conn.OpenAsync();
				using var reader = await cmd.ExecuteReaderAsync();
				while (await reader.ReadAsync())
				{
					result.Add(new ModeltblCollector
					{
						CollectCode = reader["CollectCode"].ToString(),
						CollectName = reader["CollectName"].ToString()
					});
				}
				return Ok(result);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Error retrieving collector list: {ex.Message}");
			}
		}

		[HttpGet]
		[Route("API/Basic/GetGeogAreaList")]
		public async Task<ActionResult<IEnumerable<ModeltblGeogArea>>> GetGeogAreaList(string cncode)
		{
			var result = new List<ModeltblGeogArea>();
			var query = "SELECT GACode, GADesc FROM tblGeogArea WHERE CNCode = @CNCode ORDER BY GADesc";

			try
			{
				using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var cmd = new SqlCommand(query, conn);
				cmd.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });

				await conn.OpenAsync();
				using var reader = await cmd.ExecuteReaderAsync();
				while (await reader.ReadAsync())
				{
					result.Add(new ModeltblGeogArea
					{
						GACode = reader["GACode"].ToString(),
						GADesc = reader["GADesc"].ToString()
					});
				}
				return Ok(result);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Error retrieving geographic area list: {ex.Message}");
			}
		}

		[HttpGet]
		[Route("API/GetListtblCustomer")]
		public async Task<ActionResult<IEnumerable<ModeltblCustomerList>>> GetListtblCustomer(string strURINType, string strURICNCode)
		{
			var result = new List<ModeltblCustomerList>();
			var query = "SELECT tblCustomer.ControlNo, CustName, SPCode,  Term, Address FROM tblCustomer" +
				"  WHERE NType = @NType AND CNCode = @CNCode ORDER BY CustName";

			try
			{
				using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var cmd = new SqlCommand(query, conn);
				cmd.Parameters.Add(new SqlParameter("@NType", SqlDbType.VarChar) { Value = strURINType });
				cmd.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = strURICNCode });

				await conn.OpenAsync();
				using var reader = await cmd.ExecuteReaderAsync();
				while (await reader.ReadAsync())
				{
					string strSMCode = new ClsGetSomething().GetDefaultSalesman(reader["ControlNo"].ToString());
					result.Add(new ModeltblCustomerList
					{
						ControlNo = reader["ControlNo"].ToString(),
						CustName = reader["CustName"].ToString(),
						SPCode = reader["SPCode"].ToString(),
						SMCode = strSMCode,
						//CollectCode = reader["CollectCode"].ToString(),
						Term = Convert.ToInt32(reader["Term"].ToString()),
						Address = reader["Address"].ToString()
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
		[Route("API/WebAPI/GetListtblWarehouse")]
		public async Task<ActionResult<IEnumerable<ClsModelWarehouse>>> GetWarehouse(string cncode)
		{
			var result = new List<ClsModelWarehouse>();
			var query = "SELECT WHCode, WHDesc FROM tblWarehouse WHERE CNCode = @CNCode ORDER BY WHDesc";

			try
			{
				using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var cmd = new SqlCommand(query, conn);
				cmd.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });

				await conn.OpenAsync();
				using var reader = await cmd.ExecuteReaderAsync();
				while (await reader.ReadAsync())
				{
					result.Add(new ClsModelWarehouse
					{
						WHCode = reader["WHCode"].ToString(),
						WHDesc = reader["WHDesc"].ToString()
					});
				}
				return Ok(result);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Error retrieving warehouse list: {ex.Message}");
			}
		}

		

		[HttpGet]
		[Route("API/WebAPI/GetListtblStock")]
		public async Task<ActionResult<IEnumerable<ModelProductInfo>>> GetListStocks(string cncode)
		{
			var result = new List<ModelProductInfo>();
			var query = "SELECT * FROM tblStocks WHERE Active = 1 AND CNCode = @CNCode ORDER BY StockDesc";

			try
			{
				using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var cmd = new SqlCommand(query, conn);
				cmd.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });

				await conn.OpenAsync();
				using var reader = await cmd.ExecuteReaderAsync();
				while (await reader.ReadAsync())
				{
					result.Add(new ModelProductInfo
					{
						StockNumber = reader["StockNumber"].ToString(),
						StockCode = reader["StockCode"].ToString(),
						StockDesc = reader["StockDesc"].ToString(),
						CatCode = reader["CatCode"].ToString(),
						SupplierCode = reader["SupplierCode"].ToString(),
						UCost = Convert.ToDouble(reader["UCost"]),
						ReorderPoint = Convert.ToInt32(reader["ReorderPoint"]),
						MaintainingBal = Convert.ToInt32(reader["MaintainingBal"]),
						VATAmt = Convert.ToDouble(reader["VATAmt"]),
						IB = Convert.ToInt32(reader["IB"]),
						Piece = Convert.ToInt32(reader["Piece"]),
						UMCS = reader["UMCS"].ToString(),
						UMIB = reader["UMIB"].ToString(),
						UMPC = reader["UMPC"].ToString(),
						SPPC1 = Convert.ToDouble(reader["SPPC1"]),
						SPPI1 = Convert.ToDouble(reader["SPPI1"]),
						SPPP1 = Convert.ToDouble(reader["SPPP1"])
					});
				}
				return Ok(result);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Error retrieving stock list: {ex.Message}");
			}
		}

		[HttpGet]
		[Route("API/WebAPI/GetListtblUM")]
		//[Authorize]
		public IEnumerable<ModeltblUM> GetListtblUM()
		{
			List<ModeltblUM> ModeltblUMMSSQL = new List<ModeltblUM>();
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();

			mycommand = new SqlCommand($"SELECT UM FROM tblUM", myconnection);
			myreader = mycommand.ExecuteReader();
			while (myreader.Read())
			{

				ModeltblUM ModeltblUM1 = new ModeltblUM
				{
					UM = myreader["UM"].ToString(),
				};
				ModeltblUMMSSQL.Add(ModeltblUM1);
			}
			myreader.Close();
			myconnection.Close();
			return ModeltblUMMSSQL;
		}

		[HttpGet]
		[Route("API/WebAPI/GetListtblUM1")]
		//[Authorize]
		public IEnumerable<ModeltblUM> GetListtblUM1()
		{
			List<ModeltblUM> ModeltblUMMSSQL = new List<ModeltblUM>();
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();

			mycommand = new SqlCommand($"SELECT UM FROM tblUM1", myconnection);
			myreader = mycommand.ExecuteReader();
			while (myreader.Read())
			{

				ModeltblUM ModeltblUM1 = new ModeltblUM
				{
					UM = myreader["UM"].ToString(),
				};
				ModeltblUMMSSQL.Add(ModeltblUM1);
			}
			myreader.Close();
			myconnection.Close();
			return ModeltblUMMSSQL;
		}
        
        //[HttpGet]
        //[Route("API/WebAPI/Admin/GetModelAdmintblUser")]
        //[Authorize]
        //public IEnumerable<ModelAdmintblUsers> GetModelAdmintblUser()
        //{
        //    string SqlSentenceView;
        //    List<ModelAdmintblUsers> MSSQL = new List<ModelAdmintblUsers>();
        //    SqlSentenceView = $"SELECT * FROM tblUser ORDER BY UserName";
        //    myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
        //    myconnection.Open();
        //    mycommand = new SqlCommand(SqlSentenceView, myconnection);
        //    dr = mycommand.ExecuteReader();
        //    while (dr.Read())
        //    {
        //        ModelAdmintblUsers MdlAdmintblUser = new ModelAdmintblUsers
        //        {
        //            UserCode = dr["UserCode"].ToString(),
        //            PWord = dr["PWord"].ToString(),
        //            GroupCode = dr["GroupCode"].ToString(),
        //            UserName = dr["UserName"].ToString(),
        //            CompleteName = dr["CompleteName"].ToString(),
        //            CNCode = dr["CNCode"].ToString(),
        //            Active = bool.Parse(dr["Active"].ToString())
        //        };
        //        MSSQL.Add(MdlAdmintblUser);
        //    }
        //    myconnection.Close();
        //    return MSSQL;
        //}
        //[HttpGet]
        //[Route("API/WebAPI/GetModeltblObjects")]
        //public IEnumerable<ModeltblObjects> GetModeltblObjects()
        //{
        //    List<ModeltblObjects> MSSQL = [];
        //    string SqlSentenceView = $"SELECT * FROM tblObjects";
        //    myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
        //    myconnection.Open();
        //    mycommand = new SqlCommand(SqlSentenceView, myconnection);
        //    dr = mycommand.ExecuteReader();
        //    while (dr.Read())
        //    {
        //        ModeltblObjects Mdl1 = new()
        //        {
        //            ObjectName = dr["ObjectName"].ToString(),
        //            Path = dr["Path"].ToString(),
        //        };
        //        MSSQL.Add(Mdl1);
        //    }
        //    myconnection.Close();
        //    return MSSQL;
        //}

        //[HttpGet]
        //[Route("API/WebAPI/GetModeltblPermission")]
        //public IEnumerable<ModeltblPermission> GetModeltblPermission(string strGroupCode)
        //{
        //    List<ModeltblPermission> MSSQL = [];
        //    string SqlSentenceView = $"SELECT tblPermission.*, tblObjects.ObjectName FROM tblPermission INNER JOIN tblObjects ON tblObjects.Path = tblPermission.Path WHERE tblPermission.GroupCode='{strGroupCode}'";
        //    myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
        //    myconnection.Open();
        //    mycommand = new SqlCommand(SqlSentenceView, myconnection);
        //    dr = mycommand.ExecuteReader();
        //    while (dr.Read())
        //    {
        //        ModeltblPermission Mdl1 = new()
        //        {
        //            GroupCode = dr["GroupCode"].ToString(),
        //            Path = dr["Path"].ToString(),
        //            ObjectName = dr["ObjectName"].ToString(),
        //            RowNum = dr["RowNum"].ToString(),
        //        };
        //        MSSQL.Add(Mdl1);
        //    }
        //    myconnection.Close();
        //    return MSSQL;
        //}

        //[HttpGet]
        //[Route("API/WebAPI/GetModeltblGroup")]
        //public IEnumerable<ModeltblGroup> GetModeltblGroup(string cncode)
        //{
        //    List<ModeltblGroup> MSSQL = [];
        //    string SqlSentenceView = $"SELECT * FROM tblGroup WHERE CNCode = '"+cncode+"'";
        //    myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
        //    myconnection.Open();
        //    mycommand = new SqlCommand(SqlSentenceView, myconnection);
        //    dr = mycommand.ExecuteReader();
        //    while (dr.Read())
        //    {
        //        ModeltblGroup Mdl1 = new()
        //        {
        //            GroupCode = dr["GroupCode"].ToString(),
        //            GroupName = dr["GroupName"].ToString(),
        //        };
        //        MSSQL.Add(Mdl1);
        //    }
        //    myconnection.Close();
        //    return MSSQL;
        //}

        [HttpGet]
        [Route("API/WEBAPI/LoginUser/Permission")]
        public async Task<bool> GetUserPermission(string varGroupCode, string varPath)
        {
            bool isExist = false;
            string sqlStatement = $"SELECT Count(*) AS isExist FROM tblPermission WHERE GroupCode = @_GroupCode AND Path = @_Path";

            using (SqlConnection myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            {
                await myconnection.OpenAsync();

                using (SqlCommand mycommand = new SqlCommand(sqlStatement, myconnection))
                {
                    // Use parameterized queries to avoid SQL injection risks
                    mycommand.Parameters.AddWithValue("@_GroupCode", varGroupCode);
                    mycommand.Parameters.AddWithValue("@_Path", varPath);

                    using (SqlDataReader dr = await mycommand.ExecuteReaderAsync())
                    {
                        if (await dr.ReadAsync()) // Asynchronously read the result
                        {
                            isExist = dr.GetInt32(0) > 0; // Assume first column is the count
                        }
                    }
                }
            }

            return isExist;
        }
        [HttpGet]
        [Route("API/Entry/GetPA")]
        public IEnumerable<ModelPostingAccount> GetPA()
        {
            List<ModelPostingAccount> ModelPostingAccount = new List<ModelPostingAccount>();
            string sqlStatement = $"SELECT * FROM tblPA INNER JOIN tblTitleAcct ON tblPA.AcctNo = tblTitleAcct.AcctNo " +
                $"INNER JOIN tblDept1 ON tblPA.D1Code = tblDept1.D1Code INNER JOIN tblDept2 ON tblPA.D2Code = tblDept2.D2Code";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(sqlStatement, myconnection);
            myreader = mycommand.ExecuteReader();
            while (myreader.Read())
            {
                ModelPostingAccount ModelPostingAccount1 = new ModelPostingAccount
                {
                    PA = myreader["PA"].ToString(),
                    TitleAcct = myreader["TitleAcct"].ToString(),
                    D1Desc = myreader["D1Desc"].ToString(),
                    D2Desc = myreader["D2Desc"].ToString(),
                    D1Code = myreader["D1Code"].ToString(),
                    D2Code = myreader["D2Code"].ToString(),
                    AcctNo = myreader["AcctNo"].ToString(),
                };
                ModelPostingAccount.Add(ModelPostingAccount1);
            }
            myconnection.Close();
            return ModelPostingAccount;
        }

        [HttpGet]
        [Route("API/Entry/GetTitleAcct")]
        public IEnumerable<ModelTblTitleAccount> GetTitleAcct()
        {
            List<ModelTblTitleAccount> ModelTblTitleAccount = new List<ModelTblTitleAccount>();
            string sqlStatement = $"SELECT * FROM tblTitleAcct ORDER BY AcctNo";
            myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
            myconnection.Open();
            mycommand = new SqlCommand(sqlStatement, myconnection);
            myreader = mycommand.ExecuteReader();
            while (myreader.Read())
            {
                ModelTblTitleAccount ModelTblTitleAccount1 = new ModelTblTitleAccount
                {
                    AcctNo = myreader["AcctNo"].ToString(),
                    TitleAcct = myreader["TitleAcct"].ToString(),
                    FSClass = myreader["FSClass"].ToString(),
                    FCCode = myreader["FCCode"].ToString(),
                    SCCode = myreader["SCCode"].ToString(),
                    NormalBal = myreader["NormalBal"].ToString(),
                    UsageCode = myreader["UsageCode"].ToString(),
                };
                ModelTblTitleAccount.Add(ModelTblTitleAccount1);
            }
            myconnection.Close();
            return ModelTblTitleAccount;
        }

        [HttpGet]
        [Route("API/HJPCGL/GetReference")]
        public IEnumerable<MdlReference> GetReference(string controlNo, string strVoucher)
        {
            var referenceList = new List<MdlReference>();

            string sqlQuery = @"
    SELECT Reference, DocNum 
    FROM tblMain1 
    WHERE ControlNo = @ControlNo AND Voucher = @Voucher";

            string sqlQuery1 = @"
    SELECT PONum AS Reference, DocNum 
    FROM tblMain6 
    WHERE ControlNo = @ControlNo AND Voucher = @Voucher";

            string sqlQuery2 = @"
    SELECT Reference, DocNum 
    FROM tblPO1
    WHERE ControlNo = @ControlNo AND Voucher = @Voucher";

            string queryToExecute = sqlQuery; // Default query

            // Check the voucher and assign the correct query
            if (strVoucher == "SO" || strVoucher == "QM")
            {
                queryToExecute = sqlQuery1;
            }
            else if (strVoucher == "PO")
            {
                queryToExecute = sqlQuery2;
            }

            using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
            using (var command = new SqlCommand(queryToExecute, connection))
            {
                command.Parameters.AddWithValue("@ControlNo", controlNo);
                command.Parameters.AddWithValue("@Voucher", strVoucher);

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        referenceList.Add(new MdlReference
                        {
                            Reference = reader["Reference"].ToString(),
                            DocNum = reader["DocNum"].ToString()
                        });
                    }
                }
            }

            return referenceList;
        }


        [HttpGet]
        [Route("API/WEBAPI/GetMdlViewAP1Aging")]
        public async Task<IEnumerable<MdlViewAP1Aging>> GetMdlViewAP1Aging(string varCNCode, string varCtrlNo)
        {
            List<MdlViewAP1Aging> MSSQL = new List<MdlViewAP1Aging>();

            string sqlStatement = $"SELECT * FROM ViewAP1Aging WHERE ControlNo ='{varCtrlNo}' AND CNCode='{varCNCode}'";
            using (SqlConnection myconnection = new(new ClsGetConnection().PlsConnect()))
            {
                await myconnection.OpenAsync();
                using (SqlCommand mycommand = new(sqlStatement, myconnection))
                {
                    using (SqlDataReader dr = await mycommand.ExecuteReaderAsync())
                    {
                        while (await dr.ReadAsync())
                        {
                            var varlist = new MdlViewAP1Aging
                            {
                                Refer = dr["Refer"].ToString(),
                                MinTDate = DateTime.Parse(dr["MinTDate"].ToString()),
                                Balance = double.Parse(dr["Balance"].ToString()),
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
		[Route("API/WebAPI/GetProducts")]
		public async Task<List<ClsModelProducts>> GetProducts(string cncode)
		{
			var products = new List<ClsModelProducts>();
			var query = @"SELECT StockNumber, StockDesc, IB, Piece, Active 
                  FROM tblStocks 
                  WHERE Active = 1 AND CNCode = @CNCode 
                  ORDER BY StockDesc";

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(query, connection))
			{
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });
				await connection.OpenAsync();

				using (var reader = await command.ExecuteReaderAsync())
				{
					while (await reader.ReadAsync())
					{
						products.Add(new ClsModelProducts
						{
							StockNumber = reader["StockNumber"].ToString(),
							StockDesc = reader["StockDesc"].ToString(),
							IB = Convert.ToInt32(reader["IB"]),
							Piece = Convert.ToInt32(reader["Piece"])
						});
					}
				}
			}

			return products;
		}

		[HttpGet]
		[Route("API/WebAPI/GetProductsSearch")]
		public async Task<List<ClsModelProducts>> GetProductsSearch(string cncode, string searchTerm = "")
		{
			var products = new List<ClsModelProducts>();
			var query = @"SELECT TOP 50 StockNumber, StockDesc, IB, Piece, Active
                  FROM tblStocks
                  WHERE Active = 1 AND CNCode = @CNCode AND StockDesc LIKE @SearchTerm
                  ORDER BY StockDesc";

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(query, connection))
			{
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });
				command.Parameters.Add(new SqlParameter("@SearchTerm", SqlDbType.VarChar) { Value = $"%{searchTerm}%" });
				await connection.OpenAsync();

				using (var reader = await command.ExecuteReaderAsync())
				{
					while (await reader.ReadAsync())
					{
						products.Add(new ClsModelProducts
						{
							StockNumber = reader["StockNumber"].ToString(),
							StockDesc = reader["StockDesc"].ToString(),
							IB = Convert.ToInt32(reader["IB"]),
							Piece = Convert.ToInt32(reader["Piece"])
						});
					}
				}
			}

			return products;
		}

		[HttpGet]
		[Route("API/WebAPI/GetProductsPaged")]
		public async Task<ClsModelProductsPaged> GetProductsPaged(string cncode, string searchTerm = "", int page = 1, int pageSize = 12)
		{
			var products = new List<ClsModelProducts>();
			var totalCount = 0;
			var offset = (Math.Max(page, 1) - 1) * pageSize;
			var query = @"SELECT StockNumber, StockDesc, IB, Piece, Active, COUNT(*) OVER() AS TotalCount
                  FROM tblStocks
                  WHERE Active = 1 AND CNCode = @CNCode AND StockDesc LIKE @SearchTerm
                  ORDER BY StockDesc
                  OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(query, connection))
			{
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });
				command.Parameters.Add(new SqlParameter("@SearchTerm", SqlDbType.VarChar) { Value = $"%{searchTerm}%" });
				command.Parameters.Add(new SqlParameter("@Offset", SqlDbType.Int) { Value = offset });
				command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = pageSize });
				await connection.OpenAsync();

				using (var reader = await command.ExecuteReaderAsync())
				{
					while (await reader.ReadAsync())
					{
						products.Add(new ClsModelProducts
						{
							StockNumber = reader["StockNumber"].ToString(),
							StockDesc = reader["StockDesc"].ToString(),
							IB = Convert.ToInt32(reader["IB"]),
							Piece = Convert.ToInt32(reader["Piece"])
						});
						totalCount = Convert.ToInt32(reader["TotalCount"]);
					}
				}
			}

			return new ClsModelProductsPaged { Items = products, TotalCount = totalCount };
		}

		[HttpGet]
		[Route("API/WebAPI/GetAllProducts")]
		public async Task<List<ClsModelProducts>> GetAllProducts(string cncode)
		{
			var products = new List<ClsModelProducts>();
			var query = @"SELECT StockNumber, StockCode, SupplierCode, MaintainingBal, VATAmt, ReorderPoint, UMCS, UMIB, UMPC, StockDesc, IB, Piece, CatCode, Active, 
                  UCost, SPPC1, SPPI1, SPPP1, SPPC2, SPPI2, SPPP2, SPPC3, SPPI3, SPPP3, SPPC4, SPPI4, SPPP4, SPPC5, SPPI5, SPPP5 FROM tblStocks 
                  WHERE CNCode = @CNCode 
                  ORDER BY StockDesc";

			using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
			using (var command = new SqlCommand(query, connection))
			{
				command.Parameters.Add(new SqlParameter("@CNCode", SqlDbType.VarChar) { Value = cncode });
				await connection.OpenAsync();

				using (var reader = await command.ExecuteReaderAsync())
				{
					while (await reader.ReadAsync())
					{
						products.Add(new ClsModelProducts
						{
							StockNumber = reader["StockNumber"].ToString(),
							SupplierCode = reader["SupplierCode"].ToString(),
							MaintainingBal = reader["MaintainingBal"].ToString(),
							ReorderPoint = reader["ReorderPoint"].ToString(),
							VATAmt = reader["VATAmt"].ToString(),
							UMCS = reader["UMCS"].ToString(),
							UMIB = reader["UMIB"].ToString(),
							UMPC = reader["UMPC"].ToString(),
							StockCode = reader["StockCode"].ToString(),
							StockDesc = reader["StockDesc"].ToString(),
							IB = Convert.ToInt32(reader["IB"]),
							Piece = Convert.ToInt32(reader["Piece"]),
							CatCode = reader["CatCode"].ToString(),
							Active = (bool)reader["Active"],
							UCost = Convert.ToDouble(reader["UCost"].ToString()),
							SPPC1 = Convert.ToDouble(reader["SPPC1"].ToString()),
							SPPI1 = Convert.ToDouble(reader["SPPI1"].ToString()),
							SPPP1 = Convert.ToDouble(reader["SPPP1"].ToString()),
							SPPC2 = Convert.ToDouble(reader["SPPC2"].ToString()),
							SPPI2 = Convert.ToDouble(reader["SPPI2"].ToString()),
							SPPP2 = Convert.ToDouble(reader["SPPP2"].ToString()),
							SPPC3 = Convert.ToDouble(reader["SPPC3"].ToString()),
							SPPI3 = Convert.ToDouble(reader["SPPI3"].ToString()),
							SPPP3 = Convert.ToDouble(reader["SPPP3"].ToString()),
							SPPC4 = Convert.ToDouble(reader["SPPC4"].ToString()),
							SPPI4 = Convert.ToDouble(reader["SPPI4"].ToString()),
							SPPP4 = Convert.ToDouble(reader["SPPP4"].ToString()),
							SPPC5 = Convert.ToDouble(reader["SPPC5"].ToString()),
							SPPI5 = Convert.ToDouble(reader["SPPI5"].ToString()),
							SPPP5 = Convert.ToDouble(reader["SPPP5"].ToString()),

						});
					}
				}
			}

			return products;
		}

        [HttpGet]
        [Route("API/CollectionSummary")]
        public async IAsyncEnumerable<MdlCollection> CollectionSummaryAsync(
    DateTime DTBeginDate,
    DateTime DTEndDate,
    string cncode,
    string? strRtype,
    string? collectorCode = null)
        {
            // Require CollectorCode only for CSV2
            if (strRtype == "CSV2" && string.IsNullOrWhiteSpace(collectorCode))
            {
                throw new ArgumentException("CollectorCode is required when Report Type is CSV2.");
            }

            string sqlQuery = @"
SELECT TDate, DocNum, CustName, CollectorName, Reference, MopDesc, Amt, VDate
FROM ViewCollection
WHERE VDate BETWEEN @BeginDate AND @EndDate
AND CNCode = @CNCode";

            // Add collector filter only for CSV2
            if (strRtype == "CSV2")
            {
                sqlQuery += " AND CollectCode = @CollectorCode";
            }

            using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
            await connection.OpenAsync();

            using var command = new SqlCommand(sqlQuery, connection);

            command.Parameters.Add("@BeginDate", SqlDbType.Date).Value = DTBeginDate;
            command.Parameters.Add("@EndDate", SqlDbType.Date).Value = DTEndDate;
            command.Parameters.Add("@CNCode", SqlDbType.VarChar, 20).Value = cncode;

            if (strRtype == "CSV2")
            {
                command.Parameters.Add("@CollectorCode", SqlDbType.VarChar, 20).Value = collectorCode!;
            }

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                yield return new MdlCollection
                {
                    TDate = reader.GetDateTime(reader.GetOrdinal("TDate")),
                    DocNum = reader.GetString(reader.GetOrdinal("DocNum")),
                    CustName = reader.GetString(reader.GetOrdinal("CustName")),
                    CollectorName = reader.GetString(reader.GetOrdinal("CollectorName")),
                    Reference = reader.GetString(reader.GetOrdinal("Reference")),
                    MopDesc = reader.GetString(reader.GetOrdinal("MopDesc")),
                    Amt = Convert.ToDouble(reader["Amt"]),
                    VDate = reader.GetDateTime(reader.GetOrdinal("VDate"))
                };
            }
        }

        [HttpGet]
        [Route("API/CollectionTarget")]
        public async IAsyncEnumerable<MdlCollectionTarget> CollectionTargetAsync(
            DateTime FromDate,
			DateTime ToDate,

            string? strRtype,
            string? strSmCode)
        {
            // Require Salesman Code only for CT1
            if (strRtype == "CT1" && string.IsNullOrWhiteSpace(strSmCode))
            {
                throw new ArgumentException("Salesman Code is required when Report Type is CT1.");
            }

            string sqlQuery = @"
    SELECT MinTDate , CustName, Refer, BalanceAmt, DueDate, MaxTerm
    FROM ViewCollectionTarget
    WHERE DueDate BETWEEN @FromDate AND @ToDate";

            // Per Salesman
            if (strRtype == "CT1")
            {
                sqlQuery += " AND ASmCode = @SmCode";
            }

            using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
            await connection.OpenAsync();

            using var command = new SqlCommand(sqlQuery, connection);

            command.Parameters.Add("@FromDate", SqlDbType.Date).Value = FromDate;

            command.Parameters.Add("@ToDate", SqlDbType.Date).Value = ToDate;


            if (strRtype == "CT1")
            {
                command.Parameters.Add("@SmCode", SqlDbType.VarChar, 20).Value = strSmCode!;
            }

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                yield return new MdlCollectionTarget
                {
                    MinTDate = Convert.ToDateTime(reader["MinTDate"]),
                    CustName = reader.GetString(reader.GetOrdinal("CustName")),
                    Refer = reader["Refer"].ToString(),
                    BalanceAmt = Convert.ToDouble(reader["BalanceAmt"]),
                    DueDate = Convert.ToDateTime(reader["DueDate"]),
                    MaxTerm = Convert.ToInt32(reader["MaxTerm"])
                };
            }
        }

		[HttpGet]
		[Route("API/CollectionTargetSalesman")]
		public async IAsyncEnumerable<ModelCollectionTargetSalesman> CollectionTargetSalesmanAsync(
               DateTime FromDate,
            DateTime ToDate)
		{
			string strSalesmanName;
			string sqlQuery = @"
SELECT ASMCode, SUM(BalanceAmt) AS SUMBalanceAmt
FROM ViewCollectionTarget
WHERE DueDate BETWEEN @FromDate AND @ToDate
GROUP BY ASMCode";

			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			await connection.OpenAsync();

			using var command = new SqlCommand(sqlQuery, connection);
            command.Parameters.Add("@FromDate", SqlDbType.Date).Value = FromDate;

            command.Parameters.Add("@ToDate", SqlDbType.Date).Value = ToDate;
            using var reader = await command.ExecuteReaderAsync();

			while (await reader.ReadAsync())
			{

				strSalesmanName = new ClsGetSomething().SalesmanName(reader["ASMCode"].ToString());
				yield return new ModelCollectionTargetSalesman
				{
					SalesmanName = strSalesmanName,
					TargetAmt = Convert.ToDecimal(reader["SUMBalanceAmt"]),
				};
			}
		}


		[HttpGet]
        [Route("API/MDlCustomerSalesmanList")]
        public async Task<ActionResult<IEnumerable<MDlCustomerSalesmanList>>> GetListCustomerSalesman(string controlNo)
        {
            var result = new List<MDlCustomerSalesmanList>();
            var query = "SELECT * FROM ViewCustomerSalesman" +
                " WHERE ControlNo = @ControlNo  ORDER BY SMDesc";

            try
            {
                using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.Add(new SqlParameter("@ControlNo", SqlDbType.VarChar) { Value = controlNo });
             

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    result.Add(new MDlCustomerSalesmanList
                    {
                        ControlNo = reader["ControlNo"].ToString(),
                        SMCode = reader["SMCode"].ToString(),
                        SMDesc = reader["SMDesc"].ToString(),
                  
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
		[Route("API/ChargeInvoiceList")]
		public async Task<ActionResult<IEnumerable<ModelCIList>>> GetChargeInvoiceList()
		{
		
		var result = new List<ModelCIList>();
			var query = @"SELECT IC, DocNum, CustName, TDate, Reference FROM ViewCIList
				ORDER BY DocNum Desc";

			try
			{
				using var conn = new SqlConnection(new ClsGetConnection().PlsConnect());
				using var cmd = new SqlCommand(query, conn);
				

				await conn.OpenAsync();
				using var reader = await cmd.ExecuteReaderAsync();
				while (await reader.ReadAsync())
				{
					result.Add(new ModelCIList
					{
						IC = reader["IC"].ToString(),
						DocNum = reader["DocNum"].ToString(),
						CustName = reader["CustName"].ToString(),
						TDate = DateTime.Parse(reader["TDate"].ToString()),
						Reference = reader["Reference"].ToString(),

					});
				}
				return Ok(result);
			}
			catch (Exception ex)
			{
				return StatusCode(500, $"Error retrieving customer list: {ex.Message}");
			}
		}

		//[HttpGet]
		//[Route("API/CollectionSummary")]
		//public IEnumerable<MdlCollection> CollectionSummary(string strbeginDate, string strendDate, string strpristrCNCode)
		//{
		//	string sqlquery;
		//	sqlquery = $"SELECT TDate, CustName, ActSalesman, Reference, Amt FROM ViewCollection WHERE TDate BETWEEN '{strbeginDate}' And  '{strendDate}' And CNCode='{strpristrCNCode}' ";
		//	myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//	myconnection.Open();
		//	mycommand = new SqlCommand(sqlquery, myconnection);

		//	dr = mycommand.ExecuteReader();
		//	while (dr.Read())
		//	{
		//		MdlCollection MdlCollection1 = new MdlCollection()
		//		{
		//			TDate = DateTime.Parse(dr["TDate"].ToString()),
		//			CustName = dr["CustName"].ToString(),
		//			ActSalesman = dr["ActSalesman"].ToString(),
		//			Reference = dr["Reference"].ToString(),
		//			Amt = double.Parse(dr["Amt"].ToString()),
		//		};
		//		yield return MdlCollection1;
		//	}
		//}
	}
}
