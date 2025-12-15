using Lab3_ApiTesting.Models;
using Newtonsoft.Json;
using NUnit.Framework;
using RestSharp;

namespace Lab3_ApiTesting.Step
{
    [Binding]
    public class BookingStepDefinitions
    {
        private RestClient client;
        private RestResponse response;
        private BookingDetails bookingData;
        private int bookingId;
        private string token;

        // GIVEN

        [Given(@"the base URL is ""(.*)""")]
        public void GivenTheBaseURLIs(string baseUrl)
        {
            client = new RestClient(baseUrl);
        }

        [Given(@"I have booking data")]
        public void GivenIHaveBookingData()
        {
            bookingData = new BookingDetails
            {
                firstname = "Vika",
                lastname = "Fedorova",
                totalprice = 333,
                depositpaid = true,
                bookingdates = new BookingDates
                {
                    checkin = "2025-01-01",
                    checkout = "2025-01-05"
                },
                additionalneeds = "Breakfast"
            };
        }

        [Given(@"a booking has already been created")]
        public void GivenABookingHasAlreadyBeenCreated()
        {
            var request = new RestRequest("booking", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddJsonBody(bookingData);

            response = client.Execute(request);

            var data = JsonConvert.DeserializeObject<BookingResponse>(response.Content);
            bookingId = data.bookingid;
        }

        [Given(@"I am authenticated")]
        public void GivenIAmAuthenticated()
        {
            var request = new RestRequest("auth", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddJsonBody(new { username = "admin", password = "password123" });

            var authResponse = client.Execute(request);
            var tokenData = JsonConvert.DeserializeObject<TokenResponse>(authResponse.Content);

            token = tokenData.token;
        }

        [Given(@"I have updated booking data")]
        public void GivenIHaveUpdatedBookingData()
        {
            bookingData.firstname = "Viktoriia";
            bookingData.additionalneeds = "Lunch";
        }

        // WHEN

        [When(@"I send a request to create a booking")]
        public void WhenISendRequestToCreateBooking()
        {
            var request = new RestRequest("booking", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddJsonBody(bookingData);

            response = client.Execute(request);

            var data = JsonConvert.DeserializeObject<BookingResponse>(response.Content);
            bookingId = data.bookingid;
        }

        [When(@"I send a request to read the booking")]
        public void WhenISendRequestToReadTheBooking()
        {
            var request = new RestRequest($"booking/{bookingId}", Method.Get);
            request.AddHeader("Accept", "application/json");

            response = client.Execute(request);
        }

        [When(@"I send a request to update the booking")]
        public void WhenISendRequestToUpdateTheBooking()
        {
            var request = new RestRequest($"booking/{bookingId}", Method.Put);
            request.AddHeader("Content-Type", "application/json");
            request.AddHeader("Accept", "application/json");
            request.AddHeader("Cookie", $"token={token}");
            request.AddJsonBody(bookingData);

            response = client.Execute(request);
        }

        [When(@"I send a request to delete the booking")]
        public void WhenISendRequestToDeleteTheBooking()
        {
            var request = new RestRequest($"booking/{bookingId}", Method.Delete);
            request.AddHeader("Cookie", $"token={token}");
            request.AddHeader("Accept", "application/json");

            response = client.Execute(request);
        }

        // THEN

        [Then(@"the status code should be (.*)")]
        public void ThenTheStatusCodeShouldBe(int status)
        {
            Assert.That((int)response.StatusCode, Is.EqualTo(status));
        }

        [Then(@"the response should contain a booking id")]
        public void ThenTheResponseShouldContainABookingId()
        {
            var data = JsonConvert.DeserializeObject<BookingResponse>(response.Content);
            bookingId = data.bookingid;

            Assert.That(bookingId, Is.GreaterThan(0));
        }

        [Then(@"the created booking's firstname should be ""(.*)""")]
        public void ThenCreatedBookingFirstnameShouldBe(string expectedName)
        {
            var data = JsonConvert.DeserializeObject<BookingResponse>(response.Content);
            Assert.That(data.booking.firstname, Is.EqualTo(expectedName));
        }

        [Then(@"the retrieved booking's firstname should be ""(.*)""")]
        public void ThenRetrievedBookingFirstnameShouldBe(string expectedName)
        {
            var booking = JsonConvert.DeserializeObject<BookingDetails>(response.Content);
            Assert.That(booking.firstname, Is.EqualTo(expectedName));
        }

        [Then(@"the updated booking's firstname should be ""(.*)""")]
        public void ThenUpdatedBookingFirstnameShouldBe(string expectedName)
        {
            var booking = JsonConvert.DeserializeObject<BookingDetails>(response.Content);
            Assert.That(booking.firstname, Is.EqualTo(expectedName));
        }

        [Then(@"the booking should no longer exist")]
        public void ThenBookingShouldNoLongerExist()
        {
            var request = new RestRequest($"booking/{bookingId}", Method.Get);
            var deleteCheckResponse = client.Execute(request);

            Assert.That(
                (int)deleteCheckResponse.StatusCode,
                Is.EqualTo(404).Or.EqualTo(418),
                "Expected 404 or 418 after deletion."
            );
        }
    }
}
