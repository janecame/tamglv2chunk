using Microsoft.Data.SqlClient;

namespace TAMGLWebAPI.FldrClass
{
    class ClsExist
    {
        public bool RecordExists(ref SqlConnection _SqlConnection, string _Sql)
        {
            SqlDataReader _SqlDataReader = null;
            try
            {
                // Pass the connection to a command object  
                SqlCommand _SqlCommand = new SqlCommand(_Sql, _SqlConnection);
                
                // Execute the query and get the reader
                _SqlDataReader = _SqlCommand.ExecuteReader();
            }
            catch (Exception)
            {
                return false;
            }

            // Check if a record was found
            if (_SqlDataReader != null && _SqlDataReader.Read())
            {
                _SqlDataReader.Close();
                _SqlDataReader.Dispose();
                return true; // Record found
            }
            else
            {
                if (_SqlDataReader != null)
                {
                    _SqlDataReader.Close();
                    _SqlDataReader.Dispose();
                }
                return false; // Record not found
            }
        }
    }
}
