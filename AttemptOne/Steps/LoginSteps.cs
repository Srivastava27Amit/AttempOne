using AttemptOne.Configurations;
using AttemptOne.Pages;
using NUnit.Framework;
using System.Configuration;
using TechTalk.SpecFlow;


namespace AttemptOne.Steps
{
   [Binding]
    public class LoginSteps
    {
        private readonly HttpClient _client = new HttpClient();

        [Given(@"I verify login via API")]
        public async Task VerifyLoginViaApi()
        {
            var values = new Dictionary<string, string>
        {
            { "email", "autoTest2233@gmail.com" },
            { "password", "Test@2233" }
        };

            var content = new FormUrlEncodedContent(values);
            var apiUrl = AppConfig.VerifyUrl;
            var response = await _client.PostAsync(apiUrl, content);
            var responseString = await response.Content.ReadAsStringAsync();

            // Output the response for debugging
            Console.WriteLine("Response Code: " + response.StatusCode);
            Console.WriteLine("Response: " + responseString);

            // Add assertions if needed for validation
            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Login verification failed.");
            }
        }
    }
}
