using Microsoft.IdentityModel.Tokens;

namespace ToryAgent.Application.Common.Exceptions
{
    public class UnauthenticatedException : SecurityTokenException
    {
        public UnauthenticatedException() { }

        public UnauthenticatedException(string message) : base(message) { }

        public UnauthenticatedException(string message, Exception? inner) : base(message, inner) { }
    }
}
