using Microsoft.Data.SqlClient;
using System;

namespace TAMGLWebAPI.FldrClass
{
    public class ClsRodrigoAutoNum
    {
        public string GetCustomerAutoNum(string cnCode, string NType)
        {
            string plsnumber;
            try
            {
                using (var myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    myconnection.Open();

                    // Query to check if there are any existing
                    // codes with specified criteria
                    string query = "SELECT TOP 1 CustCode FROM tblCustomer WHERE CNCode = @CNCode AND NType = @NType ORDER BY CustCode DESC";
                    using (var mycommand = new SqlCommand(query, myconnection)){
                        

                        mycommand.Parameters.AddWithValue("@CNCode", cnCode);
                        mycommand.Parameters.AddWithValue("@NType", NType);

                        using (var dr = mycommand.ExecuteReader())
                        {
                            if (dr.HasRows)
                            {
                                // Move to the first (and only) result
                                dr.Read();
                                string no1 = dr["CustCode"].ToString();
                                int no2 = int.Parse(no1) + 1;
                                plsnumber = no2.ToString().PadLeft(5, '0');
                            }
                            else
                            {
                                plsnumber = "00001";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle the exception as needed
                //System.Windows.Forms.MessageBox.Show(ex.Message);
                plsnumber = null; // Or handle error case accordingly
            }
            return plsnumber;
        }

        //public string GetProductAutoNum()
        //{
        //    string plsnumber;
        //    try
        //    {
        //        using (var myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
        //        {
        //            myconnection.Open();

        //            // Query to check if there are any existing customer codes with specified criteria
        //            string query = "SELECT Top 1 StockNumber FROM tblStocks ORDER BY StockNumber DESC";
        //            using (var mycommand = new SqlCommand(query, myconnection))
                        
        //            using (var dr = mycommand.ExecuteReader())
        //            {
        //                if (dr.HasRows)
        //                {
        //                    // Move to the first (and only) result
        //                    dr.Read();
        //                    string no1 = dr["StockNumber"].ToString();
        //                    int no2 = int.Parse(no1) + 1;
        //                    plsnumber = no2.ToString().PadLeft(5, '0');
        //                }
        //                else
        //                {
        //                    plsnumber = "00001";
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log or handle the exception as needed
        //        //System.Windows.Forms.MessageBox.Show(ex.Message);
        //        plsnumber = null; // Or handle error case accordingly
        //    }
        //    return plsnumber;
        //}

        public string GetDisburseVoucherAutoNum()
        {
            string plsnumber;
            try
            {
                using (var myconnection = new SqlConnection(new ClsGetConnection().PlsConnect()))
                {
                    myconnection.Open();

                    // Query to check if there are any existing customer codes with specified criteria
                    string query = "SELECT Top 1 DocNum FROM tblMain1 ORDER BY DocNum DESC";
                    using (var mycommand = new SqlCommand(query, myconnection))

                    using (var dr = mycommand.ExecuteReader())
                    {
                        if (dr.HasRows)
                        {
                            // Move to the first (and only) result
                            dr.Read();
                            string no1 = dr["DocNum"].ToString();
                            int no2 = int.Parse(no1) + 1;
                            plsnumber = no2.ToString().PadLeft(7, '0');
                        }
                        else
                        {
                            plsnumber = "000001";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle the exception as needed
                //System.Windows.Forms.MessageBox.Show(ex.Message);
                plsnumber = null; // Or handle error case accordingly
            }
            return plsnumber;
        }

    }
}


