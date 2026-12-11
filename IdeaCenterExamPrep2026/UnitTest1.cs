using IdeaCenterExamPrep2026.DTOs;
using RestSharp;
using RestSharp.Authenticators;
using System.Net;

namespace IdeaCenterExamPrep2026
{
    public class Tests
    {
        private const string BaseUrl = "http://144.91.123.158:82";
        private const string Email = "mihaela@idea-center.com";
        private const string Password = "mihaela123";

        private static RestClient? client = null;
        private static string? lastCreatedIdeaId;

        [OneTimeSetUp]
        public async Task Authenticate()
        {
            var loginClient = new RestClient(BaseUrl);
            var loginRequest = new RestRequest("/api/User/Authentication", Method.Post);
            loginRequest.AddJsonBody(new
            {
                email = Email,
                password = Password
            });
            RestResponse <AuthenticationDTO> loginResponse = await loginClient.ExecuteAsync<AuthenticationDTO>(loginRequest);
            Assert.That(loginResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Failed to authenticate");
            Assert.That(loginResponse.Data.AccessToken, Is.Not.Null.And.Not.Empty, "Access token is null or empty");

            client = new RestClient(new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(loginResponse.Data.AccessToken)
            });
        }

        [OneTimeTearDown]
        public void DisposeClient()
        {
            client?.Dispose();
        }

        [Test, Order(1)]
        public async Task CreateNewIdea_WithRequiredFields_ShouldSucceed()
        {
            var request = new RestRequest("/api/Idea/Create", Method.Post);
            request.AddJsonBody(new IdeaDTO
            {
                Title = "Test idea",
                Description = "An idea created by the automated test",
                Url = ""
            });

            RestResponse<ApiResponseDTO> response = await client!.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Data?.Msg, Is.EqualTo("Successfully created!"));
        }

        [Test, Order(2)]
        public async Task GetAllIdeas_ShouldReturnNonEmptyArray()
        {
            var request = new RestRequest("/api/Idea/All", Method.Get);
            RestResponse<List<IdeaDTO>> response = await client!.ExecuteAsync<List<IdeaDTO>>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Data, Is.Not.Null);
            Assert.That(response.Data, Has.Count.GreaterThan(0), "Expected at least one idea in the response.");
            lastCreatedIdeaId = response.Data!.Last().Id;
            Assert.That(lastCreatedIdeaId, Is.Not.Null.And.Not.Empty);
        }

        [Test, Order(3)]
        public async Task EditLastCreatedIdea_ShouldSucceed()
        {
            Assert.That(lastCreatedIdeaId, Is.Not.Null.And.Not.Empty, "No created idea ID is available.");

            var request = new RestRequest("/api/Idea/Edit", Method.Put);
            request.AddQueryParameter("ideaId", lastCreatedIdeaId);
            request.AddJsonBody(new IdeaDTO
            {
                Title = "Edited test idea",
                Description = "An idea edited by the automated test",
                Url = ""
            });

            RestResponse<ApiResponseDTO> response = await client!.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Data?.Msg, Is.EqualTo("Edited successfully"));
        }

        [Test, Order(4)]
        public async Task DeleteEditedIdea_ShouldSucceed()
        {
            Assert.That(lastCreatedIdeaId, Is.Not.Null.And.Not.Empty, "No created idea ID is available.");

            var request = new RestRequest("/api/Idea/Delete", Method.Delete);
            request.AddQueryParameter("ideaId", lastCreatedIdeaId);

            RestResponse response = await client!.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), response.Content);
            Assert.That(response.Content, Does.Contain("The idea is deleted!"));
        }

        [Test, Order(5)]
        public async Task CreateIdea_WithoutRequiredFields_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/api/Idea/Create", Method.Post);
            request.AddJsonBody(new { Url = "" });

            RestResponse response = await client!.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
        }

        [Test, Order(6)]
        public async Task EditNonExistingIdea_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/api/Idea/Edit", Method.Put);
            request.AddQueryParameter("ideaId", Guid.NewGuid().ToString());
            request.AddJsonBody(new IdeaDTO
            {
                Title = "Edited test idea",
                Description = "An idea edited by the automated test",
                Url = ""
            });

            RestResponse response = await client!.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
            Assert.That(response.Content, Does.Contain("There is no such idea!"));
        }

        [Test, Order(7)]
        public async Task DeleteNonExistingIdea_ShouldReturnBadRequest()
        {
            var request = new RestRequest("/api/Idea/Delete", Method.Delete);
            request.AddQueryParameter("ideaId", Guid.NewGuid().ToString());

            RestResponse response = await client!.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest), response.Content);
            Assert.That(response.Content, Does.Contain("There is no such idea!"));
        }
    }
}
