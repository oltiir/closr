using Microsoft.Extensions.Logging;

namespace Closr.Business.Inbox.Channels;

public class ChannelFactory(ILogger<SimulatorChannel> logger)
{
    public IChannel Create(Channel channel) => new SimulatorChannel(channel, logger);
}
