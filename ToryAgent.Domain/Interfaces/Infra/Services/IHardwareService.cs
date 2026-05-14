using ToryAgent.Domain.Models.Infra;

namespace ToryAgent.Domain.Interfaces.Infra.Services
{
    public interface IHardwareService
    {
        Task<HardwareInfos> GetHardwareInfosAsync();
    }
}
