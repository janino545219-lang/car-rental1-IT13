using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace CarRental
{
    public static class Database
    {
        private static readonly string connectionString = "Server=db44446.public.databaseasp.net; Database=db44446; User Id=db44446; Password=w=4B%9Qye#3G; Encrypt=True; TrustServerCertificate=True; MultipleActiveResultSets=True;           ";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection (connectionString);    
        }
    }
}
