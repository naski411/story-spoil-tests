using System.Net;
using System.Text.Json;
using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using StorySpoil.ApiTests.DTOs;

namespace StorySpoil.ApiTests;

[TestFixture]
[NonParallelizable]
public sealed class StorySpoilApiTests
{
    private const string BaseUrl = "http://144.91.123.158:100/api";
    private static RestClient client = null!;
    private static string storyId = string.Empty;

    [OneTimeSetUp]
    public async Task AuthenticateAsync()
    {
        var suffix = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var userName = $"qa{suffix}";
        var password = "StoryTest123!";

        using var publicClient = new RestClient(BaseUrl);
        var createUserRequest = new RestRequest("User/Create", Method.Post)
            .AddJsonBody(new
            {
                userName,
                firstName = "QA",
                midName = "Automation",
                lastName = "Student",
                email = $"{userName}@example.com",
                password,
                rePassword = password
            });

        var createUserResponse = await publicClient.ExecuteAsync(createUserRequest);
        Assert.That(
            createUserResponse.StatusCode,
            Is.AnyOf(HttpStatusCode.OK, HttpStatusCode.Created),
            $"User creation failed: {createUserResponse.Content}");

        var authenticationRequest = new RestRequest("User/Authentication", Method.Post)
            .AddJsonBody(new { userName, password });
        var authenticationResponse =
            await publicClient.ExecuteAsync<AuthenticationResponseDto>(authenticationRequest);

        Assert.Multiple(() =>
        {
            Assert.That(authenticationResponse.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(authenticationResponse.Data?.AccessToken, Is.Not.Null.And.Not.Empty);
        });

        client = new RestClient(new RestClientOptions(BaseUrl)
        {
            Authenticator = new JwtAuthenticator(authenticationResponse.Data!.AccessToken!)
        });
    }

    [OneTimeTearDown]
    public void DisposeClient() => client?.Dispose();

    [Test, Order(1)]
    public async Task CreateStory_WithRequiredFields_ReturnsCreatedStoryId()
    {
        var story = new StoryDto
        {
            Title = $"Automated story {DateTimeOffset.UtcNow:O}",
            Description = "Created by the RestSharp exam test suite.",
            Url = "https://example.com/story.jpg"
        };
        var response = await client.ExecuteAsync<ApiResponseDto>(
            new RestRequest("Story/Create", Method.Post).AddJsonBody(story));

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(response.Data?.StoryId, Is.Not.Null.And.Not.Empty);
            Assert.That(response.Data?.Msg, Is.EqualTo("Successfully created!"));
        });

        storyId = response.Data!.StoryId!;
    }

    [Test, Order(2)]
    public async Task EditCreatedStory_WithValidData_ReturnsSuccess()
    {
        EnsureStoryWasCreated();
        var editedStory = new StoryDto
        {
            Title = "Edited automated story",
            Description = "The story was edited by the RestSharp test suite.",
            Url = "https://example.com/edited-story.jpg"
        };
        var response = await client.ExecuteAsync<ApiResponseDto>(
            new RestRequest($"Story/Edit/{storyId}", Method.Put).AddJsonBody(editedStory));

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Msg, Is.EqualTo("Successfully edited"));
        });
    }

    [Test, Order(3)]
    public async Task GetAllStories_ReturnsNonEmptyArray()
    {
        var response = await client.ExecuteAsync(new RestRequest("Story/All", Method.Get));

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(response.Content, Is.Not.Null.And.Not.Empty);

        using var json = JsonDocument.Parse(response.Content!);
        Assert.That(json.RootElement.ValueKind, Is.EqualTo(JsonValueKind.Array));
        Assert.That(json.RootElement.GetArrayLength(), Is.GreaterThan(0));
    }

    [Test, Order(4)]
    public async Task CreateStory_WithoutRequiredFields_ReturnsBadRequest()
    {
        var incompleteStory = new StoryDto { Url = "https://example.com/image.jpg" };
        var response = await client.ExecuteAsync(
            new RestRequest("Story/Create", Method.Post).AddJsonBody(incompleteStory));

        Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test, Order(5)]
    public async Task EditNonExistingStory_ReturnsNotFound()
    {
        var story = new StoryDto
        {
            Title = "Missing story",
            Description = "This ID does not identify an existing story."
        };
        var response = await client.ExecuteAsync<ApiResponseDto>(
            new RestRequest($"Story/Edit/{Guid.NewGuid()}", Method.Put).AddJsonBody(story));

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(response.Data?.Msg, Does.StartWith("No spoilers"));
        });
    }

    [Test, Order(6)]
    public async Task DeleteNonExistingStory_ReturnsBadRequest()
    {
        var response = await client.ExecuteAsync<ApiResponseDto>(
            new RestRequest($"Story/Delete/{Guid.NewGuid()}", Method.Delete));

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(response.Data?.Msg, Is.EqualTo("Unable to delete this story spoiler!"));
        });
    }

    [Test, Order(7)]
    public async Task DeleteCreatedStory_ReturnsSuccess()
    {
        EnsureStoryWasCreated();
        var response = await client.ExecuteAsync<ApiResponseDto>(
            new RestRequest($"Story/Delete/{storyId}", Method.Delete));

        Assert.Multiple(() =>
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(response.Data?.Msg, Is.EqualTo("Deleted successfully!"));
        });
    }

    private static void EnsureStoryWasCreated() =>
        Assert.That(storyId, Is.Not.Empty, "The create-story test must complete first.");
}
