using Zxcvbn;

namespace Services.Tests
{
    public class StrongPasswordServiceUnitTest
    {
        private const int WeakScoreLimit = 1;
        private const int StrongScoreMinimum = 3;

        private readonly StrongPasswordService _service = new();

        [Theory]
        [InlineData("123")]
        [InlineData("password")]
        [InlineData("aaaaaa")]
        public void GetStrongPassword_WeakPassword_ReturnsLowScore(string password)
        {
            Result result = _service.GetStrongPassword(password);

            Assert.InRange(result.Score, 0, WeakScoreLimit);
        }

        [Theory]
        [InlineData("Tr0ub4dour&Zebra!Quilt")]
        [InlineData("correct-horse-battery-staple-91")]
        public void GetStrongPassword_StrongPassword_ReturnsHighScore(string password)
        {
            Result result = _service.GetStrongPassword(password);

            Assert.InRange(result.Score, StrongScoreMinimum, 4);
        }

        [Fact]
        public void GetStrongPassword_EmptyString_ReturnsZero()
        {
            Result result = _service.GetStrongPassword(string.Empty);

            Assert.Equal(0, result.Score);
        }
    }
}
