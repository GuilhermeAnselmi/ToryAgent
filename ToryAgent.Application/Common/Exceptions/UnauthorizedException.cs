using Microsoft.IdentityModel.Tokens;

namespace ToryAgent.Application.Common.Exceptions
{
    public class UnauthorizedException : UnauthorizedAccessException
    {
        public UnauthorizedException() : base() { }

        public UnauthorizedException(string message) : base(message) { }

        public UnauthorizedException(string message, Exception? inner) : base(message, inner) { }
    }
}
