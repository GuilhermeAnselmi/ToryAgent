using Microsoft.AspNetCore.SignalR;

namespace ToryAgent.Application.Background.CpuMonitor
{
    public class TelemetryHub : Hub
    {
        public TelemetryHub() { }

        public override Task OnConnectedAsync()
        {
            // To connect, is need create Handshake message.
            // {"protocol":"json","version":1}
            // Need apply unicode with last character
            // Example: "{\"protocol\":\"json\",\"version\":1}\x1e"
            // Unicode: 0x1E

            Console.WriteLine($"Client connected: {Context.ConnectionId}");
            return base.OnConnectedAsync();
        }

        public override Task OnDisconnectedAsync(Exception exception)
        {
            Console.WriteLine($"Client disconnected: {Context.ConnectionId}");
            return base.OnDisconnectedAsync(exception);
        }
    }
}
