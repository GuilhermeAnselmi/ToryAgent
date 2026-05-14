using MediatR;
using ToryAgent.Application.Services.Pin;
using ToryAgent.Domain.Entities;
using ToryAgent.Domain.Interfaces;

namespace ToryAgent.Application.Features.AuthService.Commands.Register
{
    public record RegisterCommand(
        string Code
    ) : IRequest<RegisterViewModel>;

    public record RegisterViewModel(
        string ApiKey
    );

    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterViewModel>
    {
        private readonly IPinService _pinService;
        private readonly IDeviceRepository _deviceRepository;

        public RegisterCommandHandler(IPinService pinService, IDeviceRepository deviceRepository)
        {
            _pinService = pinService;
            _deviceRepository = deviceRepository;
        }

        public async Task<RegisterViewModel> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var code = _pinService.Pin;

            if (string.IsNullOrEmpty(code) || request.Code != code)
                throw new InvalidOperationException("Invalid code.");

            DeviceEntity device = new();

            await _deviceRepository.RegisterDeviceAsync(device, cancellationToken);

            _pinService.SolvePin();

            return new RegisterViewModel(device.ApiKey);
        }
    }
}
