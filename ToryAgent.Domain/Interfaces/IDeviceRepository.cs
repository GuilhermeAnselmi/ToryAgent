using ToryAgent.Domain.Entities;

namespace ToryAgent.Domain.Interfaces
{
    public interface IDeviceRepository
    {
        Task RegisterDeviceAsync(DeviceEntity device, CancellationToken cancellationToken);
        Task<DeviceEntity?> GetDeviceByApiKeyAsync(string apiKey);
        Task UpdateLastConnection(Guid deviceId, CancellationToken cancellationToken = default);
    }
}
