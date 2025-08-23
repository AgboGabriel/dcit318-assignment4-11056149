using System;
using System.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.IO;

namespace PharmacyInventoryWinForms.Data
{
    public static class Db
    {
        private static string? _connectionString;

        public static string ConnectionString
        {
            get
            {
                if (_connectionString == null)
                {
                    var builder = new ConfigurationBuilder()
                        .SetBasePath(AppContext.BaseDirectory)
                        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
                    var config = builder.Build();
                    _connectionString = config.GetConnectionString("PharmacyDB");
                }
                return _connectionString!;
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
