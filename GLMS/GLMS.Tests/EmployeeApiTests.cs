using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace GLMS.Tests
{
    [TestClass]
    public class EmployeeApiTests
    {
        private HttpClient _client;

        [TestInitialize]
        public void Setup()
        {
            _client = new HttpClient { BaseAddress = new Uri("https://localhost:5001") };
            _client.DefaultRequestHeaders.Add("User-Agent", "SecurityTest");
        }

        [TestMethod]
        public async Task EmployeeLogin_ValidCredentials_ReturnsSuccess()
        {
            var loginData = new { username = "emp_verifier", password = "Logistics@VerifY2025!" };
            var content = new StringContent(JsonSerializer.Serialize(loginData), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/employee/login", content);

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(response.IsSuccessStatusCode, "Employee login should succeed");
        }

        [TestMethod]
        public async Task EmployeeLogin_InvalidCredentials_ReturnsUnauthorized()
        {
            var loginData = new { username = "emp_verifier", password = "wrongpassword" };
            var content = new StringContent(JsonSerializer.Serialize(loginData), Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/employee/login", content);

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.AreEqual(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [TestMethod]
        public async Task EmployeeDashboard_RequiresAuthentication()
        {
            var response = await _client.GetAsync("/employee/dashboard");

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(
                response.StatusCode == System.Net.HttpStatusCode.Redirect ||
                response.StatusCode == System.Net.HttpStatusCode.Unauthorized);
        }
    }
}