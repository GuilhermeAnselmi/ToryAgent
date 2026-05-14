namespace ToryAgent.Application.Services.Pin
{
    public interface IPinService
    {
        string Pin { get; }
        DateTime Expiration { get; }
        string GeneratePin();
        void SolvePin();
    }
}
