using Microsoft.Analytics.Interfaces;
using Microsoft.Analytics.Interfaces.Streaming;
using Microsoft.Analytics.Types.Sql;
using Microsoft.Analytics.UnitTest;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RequestConsumer.Lib;

namespace RequestConsumer.Test
{
    [TestClass]
    public class TestRequestSendingAdaptor
    {
        [TestMethod]
        public void TestPostMethod()
        {
            RequestSendingAdaptor rsa = new RequestSendingAdaptor();
            rsa.PostMethod("http://localhost:56307/api/", "Values", "ClientMessage");
        }

        [TestMethod]
        public void TestConfibLib()
        {
            string ServerDomain = "ServerDomain".ConfigStringValue();
            string PostMethod = "PostMethod".ConfigStringValue();
            int ProcessSize = "ProcessSize".ConfigIntValue(0);
        }
    }
}
