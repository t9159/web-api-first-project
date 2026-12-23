using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using WebAPI.MiddleWares;

namespace WebAPI.Tests
{
    public class ErrorHandlingMiddlewareUnitTest
    {
        private readonly Mock<ILogger<ErrorHandlingMiddleware>> _loggerMock = new();
        private readonly DefaultHttpContext _httpContext = new();

        [Fact]
        public async Task Invoke_NextSucceeds_KeepsStatusCode()
        {
            var middleware = new ErrorHandlingMiddleware(context =>
            {
                context.Response.StatusCode = StatusCodes.Status201Created;
                return Task.CompletedTask;
            });

            await middleware.Invoke(_httpContext, _loggerMock.Object);

            Assert.Equal(StatusCodes.Status201Created, _httpContext.Response.StatusCode);
            VerifyErrorLogged(Times.Never());
        }

        [Fact]
        public async Task Invoke_NextThrows_Returns500()
        {
            ErrorHandlingMiddleware middleware = CreateThrowingMiddleware();

            await middleware.Invoke(_httpContext, _loggerMock.Object);

            Assert.Equal(StatusCodes.Status500InternalServerError, _httpContext.Response.StatusCode);
        }

        [Fact]
        public async Task Invoke_NextThrows_LogsError()
        {
            ErrorHandlingMiddleware middleware = CreateThrowingMiddleware();

            await middleware.Invoke(_httpContext, _loggerMock.Object);

            VerifyErrorLogged(Times.AtLeastOnce());
        }

        private static ErrorHandlingMiddleware CreateThrowingMiddleware()
        {
            return new ErrorHandlingMiddleware(_ => throw new InvalidOperationException("Something failed"));
        }

        private void VerifyErrorLogged(Times times)
        {
            _loggerMock.Verify(
                logger => logger.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    It.IsAny<Exception?>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                times);
        }
    }
}
