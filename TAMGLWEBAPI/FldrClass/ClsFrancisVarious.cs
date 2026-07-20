using Microsoft.Data.SqlClient;
using System.Data;
using System.Runtime.Intrinsics.Arm;
using System.Transactions;
using TAMGLWebAPI.FldrModel;
using static TAMGLWebAPI.FldrModel.ModeltblCS2;

namespace TAMGLWebAPI.FldrClass
{
	public class ClsFrancisVarious
	{
		SqlConnection myconnection;
		SqlDataReader myreader, dr;
		SqlCommand mycommand;
		public string plsFCDesc, plsFCSort, plsDescription, plsNumber, plsTitleAcct;
		public string plvarpiecebal, plvaribbal, plvarcsbal;
		public string strQtyConverttoPiece;
		public string plsUCost, plsUVAT;
		public string plvarib, plvarpiece;

		public string GetNetIncome(DateTime enterDate, string cnCode)
		{

			const string sql = @"
        SELECT SUM(TotNetAmt) AS SumTotNetAmt
        FROM ViewIncomeStatement
        WHERE TDate <= @EnterDate AND CNCode = @CNCode";

			try
			{
				using (var connection = new SqlConnection(new ClsGetConnection().PlsConnect()))
				using (var command = new SqlCommand(sql, connection))
				{
                    command.Parameters.Add("@EnterDate", SqlDbType.DateTime).Value = enterDate;
                    command.Parameters.Add("@CNCode", SqlDbType.VarChar, 50).Value = cnCode;

					connection.Open();

					using (var reader = command.ExecuteReader())
					{
						if (reader.Read() && reader["SumTotNetAmt"] != DBNull.Value)
						{
							double netIncome = Convert.ToDouble(reader["SumTotNetAmt"]);
							return netIncome.ToString("N2");
						}
					}
				}
			}
			catch (Exception ex)
			{
				// Optional: log ex.Message or rethrow
				throw new ApplicationException("Error retrieving net income.", ex);
			}

			return "0.00";
		}


		public void GetDetailsRetainedEarning()
		{
			string SqlStatement = "SELECT FCDesc, FCSort, Description, Number, TitleAcct FROM ViewFSRetainedEarnings";
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand(SqlStatement, myconnection);
			myreader = mycommand.ExecuteReader();
			myreader.Read();
			plsFCDesc = myreader["FCDesc"].ToString();
			plsFCSort = myreader["FCSort"].ToString();
			plsDescription = myreader["Description"].ToString();
			plsNumber = myreader["Number"].ToString();
			plsTitleAcct = myreader["TitleAcct"].ToString();
			myreader.Close();
			myconnection.Close();
		}

		//public string ClsGetAvailSaleBal(string strStockNumber, string strWHCode, string strCNCode)
		//{
		//	string plsavailbal;
		//	myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
		//	myconnection.Open();

		//	mycommand = new SqlCommand("usp_AvailSale", myconnection);
		//	mycommand.CommandType = CommandType.StoredProcedure;
		//	mycommand.Parameters.Add("@ParamStockNumber", SqlDbType.VarChar).Value = strStockNumber;
		//	mycommand.Parameters.Add("@ParamWHCode", SqlDbType.VarChar).Value = strWHCode;
		//	mycommand.Parameters.Add("@ParamCNCode", SqlDbType.VarChar).Value = strCNCode;
		//	mycommand.Parameters.Add("@AvailSaleBal", System.Data.SqlDbType.Int).Direction = System.Data.ParameterDirection.ReturnValue;
		//	mycommand.ExecuteNonQuery();

		//	//plsavailbal = (int)mycommand.Parameters["@AvailSaleBal"].Value;
		//	plsavailbal = mycommand.Parameters["@AvailSaleBal"].Value.ToString();
		//	myconnection.Close();
		//	return plsavailbal;
		//}

		public async Task<string> ClsGetAvailSaleBalAsync(string strStockNumber, string strWHCode, string strCNCode)
		{
			using var connection = new SqlConnection(new ClsGetConnection().PlsConnect());
			await connection.OpenAsync();

			using var command = new SqlCommand("usp_AvailSale", connection)
			{
				CommandType = CommandType.StoredProcedure
			};

			command.Parameters.Add("@ParamStockNumber", SqlDbType.VarChar).Value = strStockNumber;
			command.Parameters.Add("@ParamWHCode", SqlDbType.VarChar).Value = strWHCode;
			command.Parameters.Add("@ParamCNCode", SqlDbType.VarChar).Value = strCNCode;
			command.Parameters.Add("@AvailSaleBal", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;

			await command.ExecuteNonQueryAsync();

			return command.Parameters["@AvailSaleBal"].Value?.ToString() ?? "0";
		}
		public void ClsGetConvertedPieceBal(int varpcbalance, int varIB, int varPiece)
		{

			int piecebal = varpcbalance % varPiece;
			plvarpiecebal = piecebal.ToString();
			//IB Total Converted
			if (varIB == 0)
			{
				plvaribbal = "0";
			}
			else
			{
				int SIB = varpcbalance - piecebal;
				int DPC = SIB / varPiece;
				int ibbal = (DPC % varIB);
				
				plvaribbal = ibbal.ToString();
			}

			//CS Total Converted
			int divBy;
			int CaseQ;
			int CSIB = varpcbalance - piecebal;
			int CDPC = CSIB / varPiece;
			if (varIB == 0)
			{
				divBy = varPiece;
				CaseQ = CSIB;
			}
			else
			{
				divBy = varIB;
				CaseQ = CDPC - Convert.ToInt32(plvaribbal);
			}
			plvarcsbal = (CaseQ / divBy).ToString();
		}

		public string ClsConvertToPieceQty(string varstrUM, int varQty, int varinttxtIB, int varinttxtPiece)
		{
			if (varinttxtIB == 0)
			{
				if (varstrUM == "CS")
				{
					strQtyConverttoPiece = (varQty * varinttxtPiece).ToString();
				}
				else if (varstrUM == "PC")
				{
					strQtyConverttoPiece = varQty.ToString();
				}
			}
			else
			{
				if (varstrUM == "CS")
				{
					strQtyConverttoPiece = ((varQty * varinttxtIB) * varinttxtPiece).ToString();
				}
				else if (varstrUM == "IB")
				{
					strQtyConverttoPiece = (varQty * varinttxtPiece).ToString();
				}
				else
				{
					strQtyConverttoPiece = varQty.ToString();
				}
			}
			return strQtyConverttoPiece;
		}

		public List<ModelGettblMain7> GettblMain7(string strIC, SqlConnection myconnection2)
		{
			List<ModelGettblMain7> Model7 = new List<ModelGettblMain7>();
			string sqlStatement = $"SELECT * FROM ViewSOEdittblMain7 WHERE IC = '{strIC}'";
			mycommand = new SqlCommand(sqlStatement, myconnection2);
			dr = mycommand.ExecuteReader();
			while (dr.Read())
			{
				double dblTotalGross = Convert.ToDouble(dr["POut"].ToString()) * Convert.ToDouble(dr["UP"].ToString());
				double dblTotalDisct = Convert.ToDouble(dr["ActDisct"].ToString())+Convert.ToDouble(dr["PDisct"].ToString());
				string strtotalGrossWOVat = (dblTotalGross - double.Parse(dr["VAT"].ToString())).ToString("N2");

				string strtotalReceivable = (dblTotalGross - dblTotalDisct).ToString("N2");
				Model7.Add(new ModelGettblMain7
				{
					IC = dr["IC"].ToString(),
					StockNumber = dr["StockNumber"].ToString(),
					StockDesc = dr["StockDesc"].ToString(),
					POut = int.Parse(dr["POut"].ToString()),
					UP = double.Parse(dr["UP"].ToString()),
					Cost = double.Parse(dr["Cost"].ToString()),
					VAT = double.Parse(dr["VAT"].ToString()),
					ActDisct = double.Parse(dr["ActDisct"].ToString()),
					PDisct = double.Parse(dr["PDisct"].ToString()),
					UM = dr["UM"].ToString(),
					RowNum = int.Parse(dr["RowNum"].ToString()),
					D1 = double.Parse(dr["D1"].ToString()),
					D2 = double.Parse(dr["D2"].ToString()),
					D3 = double.Parse(dr["D3"].ToString()),
					totalGrossWOVat = Convert.ToDouble(strtotalGrossWOVat),
					totalReceivable = Convert.ToDouble(strtotalReceivable)
				});
			}
			dr.Close();
			return Model7;
		}


        public List<ModelGetViewPO2> GettblPO2(string strIC, SqlConnection myconnection2)
        {
            List<ModelGetViewPO2> ModelPO2 = new List<ModelGetViewPO2>();
            string sqlStatement = $"SELECT * FROM ViewPO2 WHERE IC = '{strIC}'";
            mycommand = new SqlCommand(sqlStatement, myconnection2);
            dr = mycommand.ExecuteReader();
            while (dr.Read())
            {
                ModelPO2.Add(new ModelGetViewPO2
                {
                    IC = dr["IC"].ToString(),
                    StockNumber = dr["StockNumber"].ToString(),
                    StockDesc = dr["StockDesc"].ToString(),
                    PIn = int.Parse(dr["PIn"].ToString()),
                    UP = double.Parse(dr["UP"].ToString()),
                    Cost = double.Parse(dr["Cost"].ToString()),
                    VAT = double.Parse(dr["VAT"].ToString()),
                    ActDisct = double.Parse(dr["ActDisct"].ToString()),
                    PDisct = double.Parse(dr["PDisct"].ToString()),
                    UM = dr["UM"].ToString(),
                    RowNum = int.Parse(dr["RowNum"].ToString()),
                    D1 = double.Parse(dr["D1"].ToString()),
                    D2 = double.Parse(dr["D2"].ToString()),
                    D3 = double.Parse(dr["D3"].ToString()),
					Aqty = double.Parse(dr["Aqty"].ToString()),
					Rqty = double.Parse(dr["Rqty"].ToString()),
					CancelItem  = bool.Parse(dr["CancelItem"].ToString())
                });
            }
            dr.Close();
            return ModelPO2;
        }



        //public List<ModeltblCS2> GettblCS2(string strFldGuid, SqlConnection myconnection2)
        //{
        //	int intPOut = 0;
        //	string strUM = "CS";
        //	List<ModeltblCS2> Model2 = new List<ModeltblCS2>();
        //	string sqlStatement = $"SELECT * FROM ViewLinkCS2 WHERE FldGuid = '{strFldGuid}' ORDER BY RowNum";
        //	mycommand = new SqlCommand(sqlStatement, myconnection2);
        //	dr = mycommand.ExecuteReader();
        //	while (dr.Read())
        //	{
        //		if (Convert.ToInt32(dr["QtyCS"].ToString()) != 0)
        //		{
        //			intPOut = Convert.ToInt32(dr["QtyCS"].ToString());
        //			strUM = "CS";
        //		}
        //		else if (Convert.ToInt32(dr["QtyIB"].ToString()) != 0)
        //		{
        //			intPOut = Convert.ToInt32(dr["QtyIB"].ToString());
        //			strUM = "IB";
        //		}
        //		else if (Convert.ToInt32(dr["QtyPC"].ToString()) != 0)
        //		{
        //			intPOut = Convert.ToInt32(dr["QtyPC"].ToString());
        //			strUM = "PC";
        //		}
        //		double dblActDisct = new ClsComputation().GetActDisct(Convert.ToDouble(dr["SellingPrice"].ToString())*intPOut,
        //			Convert.ToDouble(dr["D1"].ToString()), Convert.ToDouble(dr["D2"].ToString()), Convert.ToDouble(dr["D3"].ToString()));
        //		Model2.Add(new ModeltblCS2
        //		{
        //			StockNumber = dr["StockNumber"].ToString(),
        //			StockDesc = dr["StockDesc"].ToString(),
        //			POut = intPOut,
        //			UM = strUM,
        //			UP = Convert.ToDouble(dr["SellingPrice"].ToString()),
        //			Cost = Convert.ToDouble(dr["TotalCost"].ToString()),
        //			VAT = 0,
        //			ActDisct = dblActDisct,
        //			PDisct = Convert.ToDouble(dr["DPeso"].ToString()),
        //			D1 = Convert.ToDouble(dr["D1"].ToString()),
        //			D2 = Convert.ToDouble(dr["D2"].ToString()),
        //			D3 = Convert.ToDouble(dr["D3"].ToString())
        //		});
        //	}
        //	dr.Close();
        //	return Model2;
        //}

        public List<ModeltblCS2> GettblCS2(string strFldGuid, SqlConnection conn)
		{
			var result = new List<ModeltblCS2>();

			string sqlStatement = @"
        SELECT StockNumber, StockDesc, QtyCS, QtyIB, QtyPC,
               SellingPrice, TotalCost, DPeso, D1, D2, D3
        FROM ViewLinkCS2
        WHERE FldGuid = @FldGuid
        ORDER BY RowNum";

			using (SqlCommand cmd = new SqlCommand(sqlStatement, conn))
			{
				cmd.Parameters.Add("@FldGuid", SqlDbType.VarChar).Value = strFldGuid;

				using (SqlDataReader reader = cmd.ExecuteReader())
				{
					while (reader.Read())
					{
						int qtyCS = reader["QtyCS"] == DBNull.Value ? 0 : Convert.ToInt32(reader["QtyCS"]);
						int qtyIB = reader["QtyIB"] == DBNull.Value ? 0 : Convert.ToInt32(reader["QtyIB"]);
						int qtyPC = reader["QtyPC"] == DBNull.Value ? 0 : Convert.ToInt32(reader["QtyPC"]);

						int pOut = 0;
						string um = "CS";

						if (qtyCS != 0) { pOut = qtyCS; um = "CS"; }
						else if (qtyIB != 0) { pOut = qtyIB; um = "IB"; }
						else if (qtyPC != 0) { pOut = qtyPC; um = "PC"; }

						double sellingPrice = Convert.ToDouble(reader["SellingPrice"]);
						double d1 = Convert.ToDouble(reader["D1"]);
						double d2 = Convert.ToDouble(reader["D2"]);
						double d3 = Convert.ToDouble(reader["D3"]);

						double actDisct = new ClsComputation().GetActDisct(sellingPrice * pOut, d1, d2, d3);

						result.Add(new ModeltblCS2
						{
							StockNumber = reader["StockNumber"].ToString(),
							StockDesc = reader["StockDesc"].ToString(),
							POut = pOut,
							UM = um,
							UP = sellingPrice,
							Cost = Convert.ToDouble(reader["TotalCost"]),
							VAT = 0,
							ActDisct = actDisct,
							PDisct = Convert.ToDouble(reader["DPeso"]),
							D1 = d1,
							D2 = d2,
							D3 = d3
						});
					}
				}
			}

			return result;
		}


        public List<ModeltblSO2> GettblSO2(string strFldGuid, SqlConnection conn)
        {
            var result = new List<ModeltblSO2>();

            string sqlStatement = @"
        SELECT StockNumber, StockDesc, QtyCS, QtyIB, QtyPC,
               SellingPrice, TotalCost, DPeso, D1, D2, D3
        FROM ViewLinkSO2
        WHERE FldGuid = @FldGuid
        ORDER BY RowNum";

            using (SqlCommand cmd = new SqlCommand(sqlStatement, conn))
            {
                cmd.Parameters.Add("@FldGuid", SqlDbType.VarChar).Value = strFldGuid;

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int qtyCS = reader["QtyCS"] == DBNull.Value ? 0 : Convert.ToInt32(reader["QtyCS"]);
                        int qtyIB = reader["QtyIB"] == DBNull.Value ? 0 : Convert.ToInt32(reader["QtyIB"]);
                        int qtyPC = reader["QtyPC"] == DBNull.Value ? 0 : Convert.ToInt32(reader["QtyPC"]);

                        int pOut = 0;
                        string um = "CS";

                        if (qtyCS != 0) { pOut = qtyCS; um = "CS"; }
                        else if (qtyIB != 0) { pOut = qtyIB; um = "IB"; }
                        else if (qtyPC != 0) { pOut = qtyPC; um = "PC"; }

                        double sellingPrice = Convert.ToDouble(reader["SellingPrice"]);
                        double d1 = Convert.ToDouble(reader["D1"]);
                        double d2 = Convert.ToDouble(reader["D2"]);
                        double d3 = Convert.ToDouble(reader["D3"]);

                        double actDisct = new ClsComputation().GetActDisct(sellingPrice * pOut, d1, d2, d3);

                        result.Add(new ModeltblSO2
                        {
                            StockNumber = reader["StockNumber"].ToString(),
                            StockDesc = reader["StockDesc"].ToString(),
                            POut = pOut,
                            UM = um,
                            UP = sellingPrice,
                            Cost = Convert.ToDouble(reader["TotalCost"]),
                            VAT = 0,
                            ActDisct = actDisct,
                            PDisct = Convert.ToDouble(reader["DPeso"]),
                            D1 = d1,
                            D2 = d2,
                            D3 = d3
                        });
                    }
                }
            }

            return result;
        }
        public void ClsPDUCost(string strUM, double dblTotalCost, double dbltotalVAT, double dblPIn, int intIB, int intPiece)
		{
			double dblUCost = dblTotalCost / dblPIn;
			double dblUVAT = dbltotalVAT / dblPIn;
			if (strUM == "CS")
			{
				plsUCost = dblUCost.ToString("N2");
				plsUVAT = dblUVAT.ToString("N2");
			}
			else if (strUM == "IB")
			{
				plsUCost = (dblUCost * intIB).ToString("N2");
				plsUVAT = (dblUVAT * intIB).ToString("N2");
			}
			else if (strUM == "PC" && intIB == 0)
			{
				plsUCost = (dblUCost * intPiece).ToString("N2");
				plsUVAT = (dblUVAT * intPiece).ToString("N2");
			}
			else if (strUM == "PC" && intIB != 0)
			{
				plsUCost = ((dblUCost * intPiece) * intIB).ToString("N2");
				plsUVAT = ((dblUVAT * intPiece) * intPiece).ToString("N2");
			}
		}

		public void ClsGetProductBasicDetails(string strStockNumber)
		{
			myconnection = new SqlConnection(new ClsGetConnection().PlsConnect());
			myconnection.Open();
			mycommand = new SqlCommand("Select IB, Piece FROM tblStocks WHERE StockNumber ='" + strStockNumber + "'", myconnection);
			dr = mycommand.ExecuteReader();
			dr.Read();
			{
				plvarib = dr["IB"].ToString();
				plvarpiece = dr["Piece"].ToString();
			}
			dr.Close();
			myconnection.Close();
		}

		public async Task<DateTime> GetAzureLocalTime()
		{
			var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time");
			var localDateTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, timeZone);

			//var dateOnly = localDateTime.Date; // This gives you just the date (e.g., 2025-06-29)

			//-If you want just the date as a string:
			//localDateTime.ToString("yyyy-MM-dd")

			//- Want the date and time nicely formatted?
			//localDateTime.ToString("yyyy-MM-dd HH:mm:ss")
			return localDateTime;
		}

        public List<ModelReportSignatories> GetReportSignatories(string strIC, SqlConnection myconnection2)
        {
            List<ModelReportSignatories> model = new List<ModelReportSignatories>();

            string sqlStatement = @"
        SELECT
    (
        SELECT SName
        FROM dbo.tblSignatories
        WHERE SID = dbo.tblMainSignatories.PSID
    ) AS PrepBy,

    (
        SELECT SName
        FROM dbo.tblSignatories
        WHERE SID = dbo.tblMainSignatories.CSID
    ) AS CheckBy,

    (
        SELECT SName
        FROM dbo.tblSignatories
        WHERE SID = dbo.tblMainSignatories.ASID
    ) AS AppBy,
  (
        SELECT SName
        FROM dbo.tblSignatories
        WHERE SID = dbo.tblMainSignatories.RVID
    ) AS RevBy,

  (
        SELECT SName
        FROM dbo.tblSignatories
        WHERE SID = dbo.tblMainSignatories.RCID
    ) AS RecBy

FROM dbo.tblMain1
INNER JOIN dbo.tblMainSignatories
    ON dbo.tblMain1.IC = dbo.tblMainSignatories.IC
WHERE dbo.tblMain1.IC = @IC;";

            using (SqlCommand mycommand = new SqlCommand(sqlStatement, myconnection2))
            {
                mycommand.Parameters.AddWithValue("@IC", strIC);

                using (SqlDataReader myreader = mycommand.ExecuteReader())
                {
                    while (myreader.Read())
                    {
                        model.Add(new ModelReportSignatories
                        {
                            PrepBy = myreader["PrepBy"].ToString(),
                            CheckBy = myreader["CheckBy"].ToString(),
                            AppBy = myreader["AppBy"].ToString(),
                            RecBy = myreader["RecBy"].ToString(),
                            RevBy = myreader["RevBy"] as string
                        });
                    }
                }
            }

            return model;
        }
    }
}
