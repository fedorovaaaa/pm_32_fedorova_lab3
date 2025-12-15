using Newtonsoft.Json;
using NUnit.Framework;
using RestSharp;
using Reqnroll;
using Lab3_ApiTesting.Models;

namespace Lab3_ApiTesting.Step
{
    [Binding]
    public class AdviceStepDefinitions
    {
        private RestClient client;
        private RestResponse response;
        private string savedId;

        // GIVEN 

        [Given(@"the Advice API base URL is ""(.*)""")]
        public void GivenTheAdviceApiBaseUrlIs(string baseUrl)
        {
            client = new RestClient(baseUrl);
        }

        [Given(@"I know an advice id ""(.*)""")]
        public void GivenIKnowAnAdviceId(string id)
        {
            savedId = id;
        }

        // WHEN 

        [When(@"I request a random advice")]
        public void WhenIRequestRandomAdvice()
        {
            var request = new RestRequest("advice", Method.Get);
            request.AddHeader("Accept", "application/json");

            response = client.Execute(request);

            var data = JsonConvert.DeserializeObject<AdviceResponse>(response.Content);
            savedId = data.slip.id.ToString();
        }

        [When(@"I request an advice by this id")]
        public void WhenIRequestAdviceById()
        {
            var request = new RestRequest($"advice/{savedId}", Method.Get);
            request.AddHeader("Accept", "application/json");

            response = client.Execute(request);
        }

        [When(@"I search advice with keyword ""(.*)""")]
        public void WhenISearchAdviceWithKeyword(string keyword)
        {
            var request = new RestRequest($"advice/search/{keyword}", Method.Get);
            request.AddHeader("Accept", "application/json");

            response = client.Execute(request);
        }

        // THEN 

        [Then(@"the response status should be (.*)")]
        public void ThenStatusShouldBe(int expectedStatus)
        {
            Assert.That((int)response.StatusCode, Is.EqualTo(expectedStatus));
        }

        [Then(@"the advice text should not be empty")]
        public void ThenAdviceTextShouldNotBeEmpty()
        {
            var data = JsonConvert.DeserializeObject<AdviceResponse>(response.Content);
            Assert.That(data.slip.advice.Length, Is.GreaterThan(0));
        }

        [Then(@"at least one advice should be returned")]
        public void ThenAtLeastOneAdviceShouldBeReturned()
        {
            var data = JsonConvert.DeserializeObject<SearchResult>(response.Content);
            Assert.That(data.slips.Length, Is.GreaterThan(0));
        }
    }
}
