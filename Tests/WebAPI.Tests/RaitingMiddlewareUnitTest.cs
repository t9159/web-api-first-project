using Entities;
using Microsoft.AspNetCore.Http;
using Moq;
using Services;
using WebAPI.MiddleWares;

namespace WebAPI.Tests
{
    public class RaitingMiddlewareUnitTest
    {
        private const string Host = "localhost:5148";
        private const string Method = "POST";
        private const string Path = "/Orders";
        private const string Referer = "http://localhost:5148/index.html";
        private const string UserAgent = "TestAgent/1.0";

        private readonly Mock<IRatingService> _ratingServiceMock = new();
        private readonly DefaultHttpContext _httpContext = new();
        private readonly RaitingMiddleware _middleware;
        private Rating? _savedRating;
        private bool _nextCalled;

        public RaitingMiddlewareUnitTest()
        {
            _httpContext.Request.Host = new HostString(Host);
            _httpContext.Request.Method = Method;
            _httpContext.Request.Path = Path;
            _httpContext.Request.Headers.Referer = Referer;
            _httpContext.Request.Headers.UserAgent = UserAgent;

            _ratingServiceMock.Setup(service => service.AddRating(It.IsAny<Rating>()))
                .Callback<Rating>(rating => _savedRating = rating)
                .Returns(1);

            _middleware = new RaitingMiddleware(_ =>
            {
                _nextCalled = true;
                return Task.CompletedTask;
            });
        }

        [Fact]
        public async Task Invoke_Request_PassesRequestDetailsToService()
        {
            await _middleware.Invoke(_httpContext, _ratingServiceMock.Object);

            Assert.NotNull(_savedRating);
            Assert.Equal(
                (Host, Method, Path, Referer, UserAgent),
                (_savedRating.Host, _savedRating.Method, _savedRating.Path, _savedRating.Referer, _savedRating.UserAgent));
            Assert.NotNull(_savedRating.RecordDate);
        }

        [Fact]
        public async Task Invoke_RatingSaved_CallsNext()
        {
            await _middleware.Invoke(_httpContext, _ratingServiceMock.Object);

            Assert.True(_nextCalled);
        }

        [Fact]
        public async Task Invoke_NoRefererHeader_PassesNullReferer()
        {
            _httpContext.Request.Headers.Remove("Referer");

            await _middleware.Invoke(_httpContext, _ratingServiceMock.Object);

            Assert.Null(_savedRating!.Referer);
        }

        [Fact]
        public async Task Invoke_NoRowsAffected_ThrowsAndDoesNotCallNext()
        {
            _ratingServiceMock.Setup(service => service.AddRating(It.IsAny<Rating>())).Returns(0);

            await Assert.ThrowsAsync<Exception>(() => _middleware.Invoke(_httpContext, _ratingServiceMock.Object));

            Assert.False(_nextCalled);
        }
    }
}
