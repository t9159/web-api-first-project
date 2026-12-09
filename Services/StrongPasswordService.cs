using Zxcvbn;

namespace Services
{
    public class StrongPasswordService : IStrongPasswordService
    {
        public Result GetStrongPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return new Result();
            }

            return Core.EvaluatePassword(password);
        }
    }
}
