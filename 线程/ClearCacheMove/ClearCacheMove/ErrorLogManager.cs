using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClearCacheMove
{
    public static class ErrorLogManager
    {
        private static readonly log4net.ILog logger = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public static void LogErrorNoContext(Exception ex)
        {
            logger.Error(ex.Message, ex);
        }

        public static void LogInfoNoContext(string info)
        {
            logger.Info(info);
        }

        public static void LogDebugNoContext(string Debug)
        {
            logger.Debug(Debug);
        }

        public static void LogFatalNoContext(string Fatal)
        {
            logger.Fatal(Fatal);
        }

        public static void LogErrorNoContextElmah(Exception ex)
        {
            logger.Fatal(ex.Message, ex);
        }
    }
}
