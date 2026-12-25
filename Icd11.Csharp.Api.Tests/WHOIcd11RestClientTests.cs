//using NUnit.Framework;
//using WHOIcd11RestApi;

//namespace Icd11.Csharp.Api.Tests
//{

//    [TestFixture]
//    public class WHOIcd11RestClientTests
//    {
//        [Test]
//        public async Task TestSearchAsync()
//        {
//            var client = new WHOIcd11RestClient();
//            var results = await client.S("diabetes");
//            Assert.IsNotNull(results);
//            Assert.IsTrue(results.Length > 0);
//        }
//        [Test]
//        public async Task TestLookupAsync()
//        {
//            var client = new WHOIcd11RestClient();
//            var results = await client.LookupAsync("5A11");
//            Assert.IsNotNull(results);
//            Assert.IsTrue(results.Length > 0);
//        }

//    }
//}
