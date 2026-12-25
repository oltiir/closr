using Closr.Business.Customers;
using Closr.Business.Inbox.Assistant;
using Closr.Business.Inbox.Channels;
using Closr.Data.Inbox;
using Microsoft.AspNetCore.Identity;

namespace Closr.Business.Inbox;

public class InboxService(
    IConversationRepository conversations,
    IAgentRepository agents,
    IReplyStrategy assistant,
    ChannelFactory channels,
    ICustomerService customers) : IInboxService
{
    // Ruan mesazhin, pastaj pergjigjet asistenti ose pritet agjenti
    public ConversationDetail ReceiveMessage(Channel channel, string handle, string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(handle);
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        var conversation = conversations.FindByHandle(channel.ToString(), handle);
        if (conversation is null)
        {
            conversation = new Conversation
            {
                Id = Guid.NewGuid(),
                Channel = channel.ToString(),
                Handle = handle,
                Status = nameof(ConversationStatus.WithAssistant)
            };
            conversations.Add(conversation);
        }

        // Klienti vjen nga moduli Customers
        var customer = customers.ResolveCustomer(channel, handle);
        conversation.CustomerId = customer.Id;
        conversation.CustomerName = customer.Name;
        conversation.CustomerIsRisky = customer.IsRisky;

        // Biseda e mbyllur hapet prape
        if (conversation.Status == nameof(ConversationStatus.Resolved))
        {
            conversation.Status = nameof(ConversationStatus.WithAssistant);
            conversation.HandOffReason = null;
            conversation.AssistantReplies = 0;
        }

        AddMessage(conversation, Sender.Customer, text);
        conversations.Save();

        if (conversation.Status == nameof(ConversationStatus.WithAssistant))
            AnswerOrHandOff(conversation, channel, text);

        return ToDetail(conversation);
    }

    public IReadOnlyList<ConversationSummary> ListConversations(ConversationStatus? status) =>
        conversations.List(status?.ToString()).Select(ToSummary).ToList();

    public ConversationDetail? GetConversation(Guid conversationId)
    {
        var conversation = conversations.Get(conversationId);
        return conversation is null ? null : ToDetail(conversation);
    }

    public ConversationDetail? FindConversation(Channel channel, string handle)
    {
        var conversation = conversations.FindByHandle(channel.ToString(), handle);
        return conversation is null ? null : ToDetail(conversation);
    }

    public ConversationDetail TakeConversation(Guid conversationId, Guid agentId)
    {
        var conversation = GetOrThrow(conversationId);
        Take(conversation, agentId);
        conversations.Save();

        return ToDetail(conversation);
    }

    // Nese biseda nuk eshte marre, e merr agjenti qe pergjigjet
    public MessageInfo Reply(Guid conversationId, Guid agentId, string text)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(text);

        var conversation = GetOrThrow(conversationId);
        Take(conversation, agentId);
        AddMessage(conversation, Sender.Agent, text);
        conversations.Save();

        channels.Create(Enum.Parse<Channel>(conversation.Channel)).Send(conversation.Handle, text);

        return ToInfo(conversation.Messages[^1]);
    }

    public void Resolve(Guid conversationId, Guid agentId)
    {
        var conversation = GetOrThrow(conversationId);
        CheckAgent(conversation, agentId);

        conversation.Status = nameof(ConversationStatus.Resolved);
        conversation.AgentId = null;
        conversations.Save();
    }

    public AgentInfo? AuthenticateAgent(string email, string password)
    {
        var agent = agents.FindByEmail(email);
        if (agent is null) return null;

        var result = new PasswordHasher<Agent>().VerifyHashedPassword(agent, agent.PasswordHash, password);
        if (result == PasswordVerificationResult.Failed) return null;

        return new AgentInfo(agent.Id, agent.Name, agent.Email);
    }

    private Conversation GetOrThrow(Guid id) =>
        conversations.Get(id) ?? throw new KeyNotFoundException($"Conversation {id} does not exist.");

    // Nje bisede e ka vetem nje agjent
    private static void CheckAgent(Conversation conversation, Guid agentId)
    {
        if (conversation.AgentId is not null && conversation.AgentId != agentId)
            throw new InvalidOperationException("Another agent has this conversation.");
    }

    private static void Take(Conversation conversation, Guid agentId)
    {
        if (conversation.Status == nameof(ConversationStatus.Resolved))
            throw new InvalidOperationException("This conversation is closed.");

        CheckAgent(conversation, agentId);

        conversation.Status = nameof(ConversationStatus.WithAgent);
        conversation.AgentId = agentId;
    }

    private void AnswerOrHandOff(Conversation conversation, Channel channel, string text)
    {
        var reason = HandOffRules.Check(text, conversation.AssistantReplies);
        var answer = reason is null ? assistant.Suggest(text, conversation.CustomerId).Text : null;

        if (answer is null)
        {
            conversation.Status = nameof(ConversationStatus.WaitingForAgent);
            conversation.HandOffReason = (reason ?? HandOffReason.CantAnswer).ToString();
            conversations.Save();
            return;
        }

        AddMessage(conversation, Sender.Assistant, answer);
        conversation.AssistantReplies++;
        conversations.Save();

        channels.Create(channel).Send(conversation.Handle, answer);
    }

    private static void AddMessage(Conversation conversation, Sender sender, string text) =>
        conversation.Messages.Add(new Message
        {
            Id = Guid.NewGuid(),
            Sender = sender.ToString(),
            Text = text,
            SentAt = DateTime.UtcNow
        });

    private ConversationDetail ToDetail(Conversation c) =>
        new(ToSummary(c), c.Messages.Select(ToInfo).ToList());

    // Emri dhe rreziku lexohen gjithmone nga Customers
    private ConversationSummary ToSummary(Conversation c)
    {
        var customer = customers.GetCustomer(c.CustomerId)?.Customer;

        return new(c.Id, Enum.Parse<Channel>(c.Channel), c.Handle,
            customer?.Id ?? c.CustomerId, customer?.Name ?? c.CustomerName, customer?.IsRisky ?? c.CustomerIsRisky,
            Enum.Parse<ConversationStatus>(c.Status),
            c.HandOffReason is null ? null : Enum.Parse<HandOffReason>(c.HandOffReason),
            c.AssistantReplies, c.Messages[^1].Text, c.Messages[^1].SentAt);
    }

    private static MessageInfo ToInfo(Message m) =>
        new(m.Id, Enum.Parse<Sender>(m.Sender), m.Text, m.SentAt);
}
