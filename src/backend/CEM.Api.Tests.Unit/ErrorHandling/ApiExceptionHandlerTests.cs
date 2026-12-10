using System.Text.Json;
using CEM.Api.ErrorHandling;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace CEM.Api.Tests.Unit.ErrorHandling;

public sealed class ApiExceptionHandlerTests
{
    public static TheoryData<Exception, int, string> ExceptionCases => new()
    {
        {
            new BadHttpRequestException("Malformed request body.", StatusCodes.Status400BadRequest),
            StatusCodes.Status400BadRequest,
            "The request is invalid."
        },
        {
            new InvalidOperationException("Unexpected failure."),
            StatusCodes.Status500InternalServerError,
            "An unexpected error occurred."
        }
    };

    [Theory]
    [MemberData(nameof(ExceptionCases))]
    public async Task TryHandleAsync_WritesExpectedStatusAndProblemDetails(
        Exception exception,
        int expectedStatus,
        string expectedTitle)
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddApiExceptionHandling();
        await using var provider = services.BuildServiceProvider();

        var handler = new ApiExceptionHandler(
            NullLogger<ApiExceptionHandler>.Instance,
            provider.GetRequiredService<IProblemDetailsService>());

        var context = new DefaultHttpContext
        {
            RequestServices = provider,
            TraceIdentifier = "trace-for-test"
        };
        context.Request.Path = "/api/companies";
        context.Response.Body = new MemoryStream();

        var handled = await handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(expectedStatus, context.Response.StatusCode);

        context.Response.Body.Position = 0;
        using var document = await JsonDocument.ParseAsync(context.Response.Body);
        var root = document.RootElement;

        Assert.Equal(expectedStatus, root.GetProperty("status").GetInt32());
        Assert.Equal(expectedTitle, root.GetProperty("title").GetString());
        Assert.Equal("/api/companies", root.GetProperty("instance").GetString());
        Assert.False(root.TryGetProperty("type", out _));
        Assert.False(root.TryGetProperty("traceId", out _));
    }
}