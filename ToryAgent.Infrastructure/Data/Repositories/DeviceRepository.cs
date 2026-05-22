using Microsoft.EntityFrameworkCore;
using ToryAgent.Domain.Entities;
using ToryAgent.Domain.Interfaces;

namespace ToryAgent.Infrastructure.Data.Repositories
{
    public class DeviceRepository : IDeviceRepository
    {
        private readonly AppDbContext _db;

        public DeviceRepository(AppDbContext db) => _db = db;

        public async Task RegisterDeviceAsync(DeviceEntity device, CancellationToken cancellationToken)
        {
            await _db.Devices.AddAsync(device, cancellationToken);

            await _db.SaveChangesAsync(cancellationToken);
        }

        public async Task<DeviceEntity?> GetDeviceByApiKeyAsync(string apiKey)
        {
            return await _db.Devices.FirstOrDefaultAsync(d => d.ApiKey == apiKey);
        }

        public async Task UpdateLastConnection(Guid deviceId, CancellationToken cancellationToken = default)
        {
            var device = await _db.Devices.FindAsync(deviceId, cancellationToken);

            if (device != null)
            {
                device.LastConnection = DateTime.UtcNow;
                await _db.SaveChangesAsync(cancellationToken);
            }
        }
    }
}
