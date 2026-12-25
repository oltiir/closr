using Microsoft.Extensions.Logging;

namespace Closr.Business.Inbox.Channels;

public class SimulatorChannel(Channel channel, ILogger<SimulatorChannel> logger) : IChannel
{
    // Kanal i simuluar, nuk dergon askund
    public void Send(string handle, string text) =>
        logger.LogInformation("{Channel} to {Handle}: {Text}", channel, handle, text);
}
