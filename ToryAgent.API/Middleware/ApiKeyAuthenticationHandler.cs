using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;
using ToryAgent.Domain.Interfaces;

namespace ToryAgent.API.Middleware
{
    public class ApiKeyAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        private const string _apiKeyHeaderName = "X-API-Key";

        private readonly IDeviceRepository _deviceRepository;

        public ApiKeyAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder,
            IDeviceRepository deviceRepository) : base(options, logger, encoder)
        {
            _deviceRepository = deviceRepository;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue(_apiKeyHeaderName, out var apiKey))
                return AuthenticateResult.Fail("API Key header not found");

            var providedApiKey = apiKey.FirstOrDefault();

            if (string.IsNullOrWhiteSpace(providedApiKey))
                return AuthenticateResult.Fail("Invalid API Key");

            var device = await _deviceRepository.GetDeviceByApiKeyAsync(providedApiKey);

            if (device == null)
                return AuthenticateResult.Fail("Device not authorized");

            await _deviceRepository.UpdateLastConnection(device.Id);

            var claims = new[] 
            { 
                new Claim(ClaimTypes.NameIdentifier, "MobileDevice"),
                new Claim("DeviceId", device.Id.ToString()),
            };
            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return await Task.FromResult(AuthenticateResult.Success(ticket));
        }

        private bool ValidateApiKey(string apiKey)
        {
            return true;
        }
    }
}
