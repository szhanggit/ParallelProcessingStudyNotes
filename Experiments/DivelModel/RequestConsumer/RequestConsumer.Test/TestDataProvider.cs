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
    public class TestDataProvider
    {         
        public TestDataProvider()
        {
            
        }

        private TestContext testContextInstance;

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext
        {
            get
            {
                return testContextInstance;
            }
            set
            {
                testContextInstance = value;
            }
        }

        [TestMethod]
        public void TestLoadMessage()
        {
            var list = DataProvider.LoadMessage(10);
        }

        [TestMethod]
        public void TestUpdateMessageProcessDate()
        {
            List<string> list = new List<string> {
                "ea8f7600-2148-4dc3-bd64-05b6a03c4cac",
                "06afa9cf-5aae-4c52-9ea9-929edfa57829",
                "ecd9ad79-ef5a-4423-9092-2caad60f4568",
                "9ed5060e-12b7-4643-84ae-e9e28c8eb898",
                "df4eacd5-c7e3-4a87-8b43-6df02b92e47c",
                "edcbea7a-814a-477a-be74-dc63b470d84e",
                "5898cbd5-c412-4f60-897d-4fb322b5eef9",
                "f13e5107-6f77-4968-861b-2d689a247bd8",
                "d6476652-a880-402a-8d8a-04a8faa9745a",
                "fce9f054-aa40-4229-ad73-60b6f8eb39b5"
            };
            DataProvider.UpdateMessageProcessDate(list);
        }

        [TestMethod]
        public void TestLoadMessageMethod()
        {
            MessageDistributor.Default.TestLoadMessage();
        }

        [TestMethod]
        public void TestUpdateMessageStatus()
        {
            eMessage message = new eMessage();
            message.Id = 1;
            message.ProceccedDate = DateTime.Now;
            message.MessageStatus = 3;
            message.ProcessingMsgId = "test";
            int flag = DataProvider.UpdateMessageStatus(message);
        }
    }
}
