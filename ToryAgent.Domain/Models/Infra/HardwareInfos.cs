namespace ToryAgent.Domain.Models.Infra
{
    public class HardwareInfos
    {
        public List<HardwareCpu> CPU { get; set; }
        public List<HardwareMemory> Memory { get; set; }
        public List<HardwareNetwork> Network { get; set; }
        public HardwareOS OperatingSystem { get; set; }
        public List<HardwareVideo> Video { get; set; }
    }

    public class HardwareCpu
    {
        public string ProcessorId { get; set; }
        public string Name { get; set; }
        public uint CurrentClockSpeed { get; set; }
        public uint MaxClockSpeed { get; set; }
        public uint Cores { get; set; }
        public uint LogicalProcessors { get; set; }
        public ulong Usage { get; set; }
    }

    public class HardwareMemory
    {
        public ulong Capacity { get; set; }
        public string MemoryType { get; set; }
        public uint Speed { get; set; }
        public string PartNumber { get; set; }
        public string SerialNumber { get; set; }
    }

    public class HardwareNetwork
    {
        public string Name { get; set; }
        public string AdapterType { get; set; }
        public ulong Speed { get; set; }
        public string IPAddress { get; set; }
        public string DHCP { get; set; }
        public string MACAddress { get; set; }
    }

    public class HardwareOS
    {
        public string Name { get; set; }
        public string Version { get; set; }
    }

    public class HardwareVideo
    {
        public string Name { get; set; }
        public string DriverVersion { get; set; }
        public string VideoProcessor { get; set; }
        public string VideoModeDescription { get; set; }
        public ulong AdapterRAM { get; set; }
    }
}
