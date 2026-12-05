using System.Text.Json;
using CEM.Api.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace CEM.Api.Tests.Unit.Configuration;

public sealed class ApiExceptionHandlerTests
{
    [Fact]
    public async Task TryHandleAsync_WithBadHttpRequestException_KeepsClientErrorStatusCode()
    {
        // Arrange
        var context = CreateContext();
        var handler = CreateHandler();

        // Act
        var handled = await handler.TryHandleAsync(
            context,
            new BadHttpRequestException(
                "Malformed request body.",
                StatusCodes.Status400BadRequest),
            CancellationToken.None);

        // Assert
        Assert.True(handled);
        Assert.Equal(
            StatusCodes.Status400BadRequest,
            context.Response.StatusCode);
    }

    [Fact]
    public async Task TryHandleAsync_WithUnexpectedException_ReturnsInternalServerError()
    {
        // Arrange
        var context = CreateContext();
        var handler = CreateHandler();

        // Act
        var handled = await handler.TryHandleAsync(
            context,
            new InvalidOperationException("Unexpected failure."),
            CancellationToken.None);

        // Assert
        Assert.True(handled);
        Assert.Equal(
            StatusCodes.Status500InternalServerError,
            context.Response.StatusCode);
    }

    [Fact]
    public async Task TryHandleAsync_WithUnexpectedException_WritesStatusTitleAndTraceId()
    {
        // Arrange
        var context = CreateContext();
        context.TraceIdentifier = "trace-for-test";
        var handler = CreateHandler();

        // Act
        await handler.TryHandleAsync(
            context,
            new InvalidOperationException("Unexpected failure."),
            CancellationToken.None);

        // Assert
        context.Response.Body.Position = 0;

        using var document = await JsonDocument.ParseAsync(
            context.Response.Body);

        var body = document.RootElement;

        Assert.Equal(500, body.GetProperty("status").GetInt32());
        Assert.Equal(
            "An unexpected error occurred.",
            body.GetProperty("title").GetString());
        Assert.False(
            string.IsNullOrWhiteSpace(
                body.GetProperty("traceId").GetString()));
    }

    private static DefaultHttpContext CreateContext()
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        return context;
    }

    private static ApiExceptionHandler CreateHandler()
    {
        return new ApiExceptionHandler(
            NullLogger<ApiExceptionHandler>.Instance);
    }
}
