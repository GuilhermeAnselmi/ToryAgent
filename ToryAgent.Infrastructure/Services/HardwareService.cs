using Hardware.Info;
using ToryAgent.Domain.Interfaces.Infra.Services;
using ToryAgent.Domain.Models.Infra;

namespace ToryAgent.Infrastructure.Services
{
    public class HardwareService : IHardwareService
    {
        private readonly IHardwareInfo _hardware;

        public HardwareService(IHardwareInfo hardware)
        {
            _hardware = hardware;
        }

        public async Task<HardwareInfos> GetHardwareInfosAsync()
        {
            var taskCpu = GetCpuInfosAsync();
            var taskMemory = GetMemoryInfosAsync();
            var taskNetwork = GetNetworkInfosAsync();
            var taskOS = GetOSInfosAsync();
            var taskVideo = GetVideoInfosAsync();

            await Task.WhenAll(taskCpu, taskMemory, taskNetwork, taskOS, taskVideo);

            var cpus = taskCpu.Result;
            var memories = taskMemory.Result;
            var networks = taskNetwork.Result;
            var opetaringSystem = taskOS.Result;
            var videos = taskVideo.Result;

            HardwareInfos infos = new()
            {
                CPU = cpus,
                Memory = memories,
                Network = networks,
                OperatingSystem = opetaringSystem,
                Video = videos
            };

            return infos;
        }

        private async Task<List<HardwareCpu>> GetCpuInfosAsync()
        {
            var cpuInfos = new List<HardwareCpu>();

            _hardware.RefreshCPUList();

            foreach (var cpu in _hardware.CpuList)
            {
                cpuInfos.Add(new()
                {
                    ProcessorId = cpu.ProcessorId ?? "-",
                    Name = cpu.Name ?? "-",
                    CurrentClockSpeed = cpu.CurrentClockSpeed,
                    MaxClockSpeed = cpu.MaxClockSpeed,
                    Cores = cpu.NumberOfCores,
                    LogicalProcessors = cpu.NumberOfLogicalProcessors,
                    Usage = cpu.PercentProcessorTime
                });
            }

            return cpuInfos;
        }

        private async Task<List<HardwareMemory>> GetMemoryInfosAsync()
        {
            var memoryInfos = new List<HardwareMemory>();

            _hardware.RefreshMemoryList();

            foreach (var memory in _hardware.MemoryList)
            {
                memoryInfos.Add(new()
                {
                    Capacity = memory.Capacity,
                    MemoryType = memory.MemoryType.ToString(),
                    Speed = memory.Speed,
                    PartNumber = memory.PartNumber ?? "-",
                    SerialNumber = memory.SerialNumber ?? "-"
                });
            }

            return memoryInfos;
        }

        private async Task<List<HardwareNetwork>> GetNetworkInfosAsync()
        {
            var networkInfos = new List<HardwareNetwork>();

            _hardware.RefreshNetworkAdapterList();

            foreach (var network in _hardware.NetworkAdapterList)
            {
                networkInfos.Add(new()
                {
                    Name = network.Name ?? "-",
                    AdapterType = network.AdapterType ?? "-",
                    Speed = network.Speed,
                    IPAddress = network.IPAddressList.FirstOrDefault()?.ToString() ?? "-",
                    DHCP = network.DHCPServer?.ToString() ?? "-",
                    MACAddress = network.MACAddress ?? "-"
                });
            }

            return networkInfos;
        }

        private async Task<HardwareOS> GetOSInfosAsync()
        {
            _hardware.RefreshOperatingSystem();

            var osInfo = new HardwareOS()
            {
                Name = _hardware.OperatingSystem.Name ?? "-",
                Version = _hardware.OperatingSystem.VersionString ?? "-"
            };

            return osInfo;
        }

        private async Task<List<HardwareVideo>> GetVideoInfosAsync()
        {
            var videoInfos = new List<HardwareVideo>();

            _hardware.RefreshVideoControllerList();

            foreach (var video in _hardware.VideoControllerList)
            {
                videoInfos.Add(new()
                {
                    Name = video.Name ?? "-",
                    DriverVersion = video.DriverVersion ?? "-",
                    VideoProcessor = video.VideoProcessor ?? "-",
                    VideoModeDescription = video.VideoModeDescription ?? "-",
                    AdapterRAM = video.AdapterRAM
                });
            }

            return videoInfos;
        }
    }
}
