using Microsoft.AspNetCore.Mvc;
using Moq;
using Services;
using WebAPI.Controllers;
using Zxcvbn;

namespace WebAPI.Tests
{
    public class StrongPasswordControllerUnitTest
    {
        private const string Password = "Tr0ub4dour&Zebra!Quilt";

        private readonly Mock<IStrongPasswordService> _serviceMock = new();
        private readonly StrongPasswordController _controller;

        public StrongPasswordControllerUnitTest()
        {
            _controller = new StrongPasswordController(_serviceMock.Object);
        }

        [Fact]
        public void Post_AnyPassword_ReturnsOkWithServiceResult()
        {
            var serviceResult = new Result();
            _serviceMock.Setup(service => service.GetStrongPassword(Password)).Returns(serviceResult);

            ActionResult<Result> result = _controller.Post(Password);

            OkObjectResult ok = Assert.IsType<OkObjectResult>(result.Result);
            Assert.Same(serviceResult, ok.Value);
        }

        [Fact]
        public void Post_AnyPassword_PassesPasswordToServiceOnce()
        {
            _controller.Post(Password);

            _serviceMock.Verify(service => service.GetStrongPassword(Password), Times.Once);
        }
    }
}
