namespace Closr.Business.Inbox.Channels;

public interface IChannel
{
    void Send(string handle, string text);
}
