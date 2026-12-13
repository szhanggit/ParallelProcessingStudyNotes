using System.Configuration;

namespace ProcessingServer.Lib
{
    public static class SqlHelper
    {
        private static string _connectionStringName = "MODB";

        public static string MOConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings[_connectionStringName].ConnectionString;
            }
        }
    }
}
