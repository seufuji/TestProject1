using System;
using System.Net;
using System.Text.Json;
using RestSharp;
using RestSharp.Authenticators;
using TestProject1.Models;


namespace TestProject1
{
    public class Tests
    {
        private RestClient client;
        private static string lastCreateadIdeaId;

        private const string BaseUrl = "http://144.91.123.158:82";
        private const string StaticToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJKd3RTZXJ2aWNlQWNjZXNzVG9rZW4iLCJqdGkiOiIwNjYwODY2YS1hM2Q3LTQ0YjktOTMzZi1kYTViZjJjMjczZDgiLCJpYXQiOiIwNC8xNy8yMDI2IDE2OjMxOjM5IiwiVXNlcklkIjoiN2I3NDVmOTAtYjM5YS00YTEwLTUzOWMtMDhkZTc2YTJkM2VjIiwiRW1haWwiOiJmdWtpMTIzQG1haWwuY29tIiwiVXNlck5hbWUiOiJmdWtpMTIzNCIsImV4cCI6MTc3NjQ2NTA5OSwiaXNzIjoiSWRlYUNlbnRlcl9BcHBfU29mdFVuaSIsImF1ZCI6IklkZWFDZW50ZXJfV2ViQVBJX1NvZnRVbmkifQ.tTZmnWf9J8wEL1MejESsYBezExF6fVc14cqlBk0gl9Q";

        private const string LoginEmail = "fuki123@mail.com";
        private const string LoginPassword = "123456";

        [OneTimeSetUp]
        public void Setup()
        {
            string jwtToken;

            if (!string.IsNullOrWhiteSpace(StaticToken))
            {
                jwtToken = StaticToken;
            }
            else
            {
                jwtToken = GetJwtToken(LoginEmail, LoginPassword);
            }

            var options = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(jwtToken)
            };

            this.client = new RestClient(options);
        }

        private string GetJwtToken(string email, string password)
        {
            var tempClient = new RestClient(BaseUrl);
            var request = new RestRequest("/api/User/Authentication", Method.Post);
            request.AddJsonBody(new { email, password });

            var response = tempClient.Execute(request);

            if (response.StatusCode == HttpStatusCode.OK)
            {
                var content = JsonSerializer.Deserialize<JsonElement>(response.Content);
                var token = content.GetProperty("token").GetString();

                if (string.IsNullOrWhiteSpace(token))
                {
                    throw new InvalidOperationException("Token not found in the response.");
                }
                return token;
            }
            else
            {
                throw new InvalidOperationException($"Failed to authenticate. Status code: {response.StatusCode}, Response: {response.Content}");
            }
        }

        [Order(1)]
        [Test]

        public void CreateNewIdea_ShouldReturnSuccess()
        {
            var newIdea = new IdeaDTO
            {
                Title = "Test Idea",
                Description = "This is a test idea created during unit testing.",
                Url = ""
            };

            var request = new RestRequest("/api/Idea/Create", Method.Post);
            request.AddJsonBody(newIdea);

            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));

            var apiResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
            Assert.That(apiResponse.Msg, Is.EqualTo("Successfully created!"));

        }

        [Order(2)]
        [Test]

        public void GetAllIdeas_ShouldReturnSuccess()
        {
            var request = new RestRequest("/api/Idea/All", Method.Get);
            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            var apiResponse = JsonSerializer.Deserialize<List<ApiResponseDTO>>(response.Content);
            Assert.That(apiResponse, Is.Not.Empty);   
            lastCreateadIdeaId = apiResponse.LastOrDefault()?.Id;
        }

        [Order(3)]
        [Test]

        public void EditTheLastIdea_ShouldReturnSuccess()
        {

            var updatedIdea = new IdeaDTO
            {
                Title = "Updated Test Idea",
                Description = "This is an updated test idea created during unit testing.",
                Url = ""
            };
            var request = new RestRequest($"/api/Idea/Edit", Method.Put);
            request.AddQueryParameter("ideaId", lastCreateadIdeaId);
            request.AddJsonBody(updatedIdea);
            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            var apiResponse = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);
            Assert.That(apiResponse.Msg, Is.EqualTo("Edited successfully"));
        }

        [Order(4)]
        [Test]

        public void DeleteTheLastIdea_ShouldReturnSuccess()
        {
            var request = new RestRequest($"/api/Idea/Delete", Method.Delete);
            request.AddQueryParameter("ideaId", lastCreateadIdeaId);
            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            
            Assert.That(response.Content, Is.EqualTo("\"The idea is deleted!\""));
        }

        [Order(5)]
        [Test]

        public void TryToCreateIdeaWithoutTitle_ShouldReturnBadRequest()
        {
            var newIdea = new IdeaDTO
            {
                Title = "",
                Description = "",
                Url = ""
            };
            var request = new RestRequest("/api/Idea/Create", Method.Post);
            request.AddJsonBody(newIdea);
            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Order(6)]
        [Test]

        public void TrytoEditNonExistingIdea_ShouldReturnBadRequest()
        {
            var updatedIdea = new IdeaDTO
            {
                Title = "Updated Test Idea",
                Description = "This is an updated test idea created during unit testing.",
                Url = ""
            };

            var request = new RestRequest($"/api/Idea/Edit", Method.Put);
            
            var nonExistingIdeaId = Guid.NewGuid().ToString();
            request.AddQueryParameter("ideaId", nonExistingIdeaId);

            request.AddJsonBody(updatedIdea);
            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Order(7)]
        [Test]

        public void TryToDeleteNonExistingIdea_ShouldReturnBadRequest()
        {
            var request = new RestRequest($"/api/Idea/Delete", Method.Delete);
            var nonExistingIdeaId = Guid.NewGuid().ToString();
            request.AddQueryParameter("ideaId", nonExistingIdeaId);
            var response = this.client.Execute(request);
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Content, Is.EqualTo("\"There is no such idea!\""));
        }

        [OneTimeTearDown]
        public void TearDown()
        {
            this.client?.Dispose();
        }
    }
}