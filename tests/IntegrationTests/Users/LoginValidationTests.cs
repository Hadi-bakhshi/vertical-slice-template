using System.Net;

namespace IntegrationTests.Users;

public sealed class LoginValidationTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task Login_Should_ReturnBadRequest_WhenEmailIsInvalid()
    {
        HttpResponseMessage response = await HttpClient.PostAsJsonAsync("users/login", new { email = "not-an-email", password = "Password123" }, cancellationToken: TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_Should_ReturnBadRequest_WhenPasswordIsEmpty()
    {
        HttpResponseMessage response = await HttpClient.PostAsJsonAsync("users/login", new { email = "test@example.com", password = string.Empty }, cancellationToken: TestContext.Current.CancellationToken);

        response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }
}
