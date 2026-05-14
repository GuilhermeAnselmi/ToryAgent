using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography;

namespace ToryAgent.Domain.Entities
{
    [Table("Devices")]
    public class DeviceEntity : AbstractEntityBase
    {
        [Required]
        public string ApiKey { get; set; }
        public DateTime? LastConnection { get; set; }

        public DeviceEntity()
        {
            var rawApiKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
            ApiKey = $"sk_local_{rawApiKey}";
        }
    }
}
