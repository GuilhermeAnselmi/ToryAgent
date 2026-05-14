namespace ToryAgent.Application.Services.Pin
{
    public class PinService : IPinService
    {
        public string Pin
        {
            get
            {
                if (DateTime.UtcNow > _expiration)
                {
                    _pin = string.Empty;
                }

                return _pin;
            }
        }
        public DateTime Expiration { get => _expiration; }

        private string _pin;
        private DateTime _expiration;

        public PinService()
        {
            _pin = string.Empty;
            _expiration = DateTime.MinValue;
        }

        public string GeneratePin()
        {
            if (DateTime.UtcNow <= _expiration)
            {
                return _pin;
            }

            _pin = new Random().Next(100000, 999999).ToString();
            _expiration = DateTime.UtcNow.AddMinutes(5);
            return _pin;
        }

        public void SolvePin()
        {
            _pin = string.Empty;
            _expiration = DateTime.MinValue;
        }
    }
}
