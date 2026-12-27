using Closr.Business.Inbox;
using Closr.Business.Inbox.Assistant;
using Closr.Business.Inbox.Channels;
using Closr.Business.Orders;
using Closr.Data.Inbox;
using Closr.Tests.Fakes;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging.Abstractions;

namespace Closr.Tests.Inbox;

public class InboxServiceTests
{
    private static readonly Guid Era = Guid.NewGuid();
    private static readonly Guid Drita = Guid.NewGuid();

    private readonly InMemoryConversationRepository _conversations = new();
    private readonly InMemoryAgentRepository _agents = new();
    private readonly FakeCustomerService _customers = new();
    private readonly InboxService _service;

    public InboxServiceTests()
    {
        var orders = new FakeOrderService();
        orders.Products.Add(new ProductInfo(Guid.NewGuid(), "Naruto", 1, 7.50m, 4, null, null));

        _service = new InboxService(
            _conversations,
            _agents,
            new KeywordReplyStrategy(orders),
            new ChannelFactory(NullLogger<SimulatorChannel>.Instance),
            _customers);
    }

    [Fact]
    public void ReceiveMessage_KnownPrice_Answers()
    {
        var chat = _service.ReceiveMessage(Channel.Instagram, "@test", "Sa kushton Naruto 1?");

        Assert.Equal(ConversationStatus.WithAssistant, chat.Summary.Status);
        Assert.Equal(1, chat.Summary.AssistantReplies);
        Assert.Equal([Sender.Customer, Sender.Assistant], chat.Messages.Select(m => m.Sender));
        Assert.Contains("7.50 €", chat.Messages[1].Text);
    }

    [Fact]
    public void ReceiveMessage_UnknownQuestion_WaitsForAgent()
    {
        var chat = _service.ReceiveMessage(Channel.Instagram, "@test", "A arrin deri të shtunën?");

        Assert.Equal(ConversationStatus.WaitingForAgent, chat.Summary.Status);
        Assert.Equal(HandOffReason.CantAnswer, chat.Summary.HandOffReason);
        Assert.Equal(Sender.Customer, Assert.Single(chat.Messages).Sender);
    }

    [Fact]
    public void ReceiveMessage_WithAgent_AssistantStaysSilent()
    {
        _conversations.Add(new Conversation
        {
            Channel = nameof(Channel.Instagram),
            Handle = "@test",
            Status = nameof(ConversationStatus.WithAgent)
        });

        var chat = _service.ReceiveMessage(Channel.Instagram, "@test", "Sa kushton Naruto 1?");

        Assert.Equal(ConversationStatus.WithAgent, chat.Summary.Status);
        Assert.Equal(Sender.Customer, Assert.Single(chat.Messages).Sender);
    }

    [Fact]
    public void ReceiveMessage_GetsCustomerFromCustomersModule()
    {
        var customer = _customers.ResolveCustomer(Channel.Instagram, "@test");

        var chat = _service.ReceiveMessage(Channel.Instagram, "@test", "Sa kushton Naruto 1?");

        Assert.Equal(customer.Id, chat.Summary.CustomerId);
        Assert.Equal(customer.Name, chat.Summary.CustomerName);
        Assert.False(chat.Summary.CustomerIsRisky);
    }

    [Fact]
    public void ReceiveMessage_CustomerBecomesRisky_ShowsRisk()
    {
        var chat = _service.ReceiveMessage(Channel.Instagram, "@test", "Sa kushton Naruto 1?");
        _customers.RiskyIds.Add(chat.Summary.CustomerId);

        chat = _service.ReceiveMessage(Channel.Instagram, "@test", "Sa kushton Naruto 1?");

        Assert.True(chat.Summary.CustomerIsRisky);
    }

    [Fact]
    public void GetConversation_CustomerBecomesRisky_ShowsRiskAtOnce()
    {
        var chat = _service.ReceiveMessage(Channel.Instagram, "@test", "Sa kushton Naruto 1?");
        _customers.RiskyIds.Add(chat.Summary.CustomerId);

        Assert.True(_service.GetConversation(chat.Summary.Id)!.Summary.CustomerIsRisky);
        Assert.True(Assert.Single(_service.ListConversations(null)).CustomerIsRisky);
    }

    [Fact]
    public void ReceiveMessage_EachChatHasItsOwnCustomer()
    {
        var first = _service.ReceiveMessage(Channel.Instagram, "@first", "Sa kushton Naruto 1?").Summary.CustomerId;
        var second = _service.ReceiveMessage(Channel.Instagram, "@second", "Sa kushton Naruto 1?").Summary.CustomerId;
        var again = _service.ReceiveMessage(Channel.Instagram, "@first", "Sa kushton Naruto 1?").Summary.CustomerId;

        Assert.NotEqual(first, second);
        Assert.Equal(first, again);
    }

    [Fact]
    public void TakeConversation_AnotherAgentHasIt_Throws()
    {
        var chat = _service.ReceiveMessage(Channel.Instagram, "@test", "Dua të flas me një njeri");

        var taken = _service.TakeConversation(chat.Summary.Id, Era);

        Assert.Equal(ConversationStatus.WithAgent, taken.Summary.Status);
        Assert.Throws<InvalidOperationException>(() => _service.TakeConversation(chat.Summary.Id, Drita));
        Assert.Equal(Era, _conversations.Get(chat.Summary.Id)!.AgentId);
    }

    [Fact]
    public void Reply_WaitingChat_TakesIt()
    {
        var id = _service.ReceiveMessage(Channel.Instagram, "@test", "Dua të flas me një njeri").Summary.Id;

        _service.Reply(id, Era, "Përshëndetje, si mund t'ju ndihmoj?");

        var chat = _service.GetConversation(id)!;
        Assert.Equal(ConversationStatus.WithAgent, chat.Summary.Status);
        Assert.Equal([Sender.Customer, Sender.Agent], chat.Messages.Select(m => m.Sender));
        Assert.Equal(Era, _conversations.Get(id)!.AgentId);
    }

    [Fact]
    public void Resolve_ThenNewMessage_ReopensTheSameChat()
    {
        _service.ReceiveMessage(Channel.Instagram, "@test", "Sa kushton Naruto 1?");
        var id = _service.ReceiveMessage(Channel.Instagram, "@test", "Dua të flas me një njeri").Summary.Id;
        _service.TakeConversation(id, Era);

        _service.Resolve(id, Era);

        Assert.Equal(ConversationStatus.Resolved, _service.GetConversation(id)!.Summary.Status);
        Assert.Null(_conversations.Get(id)!.AgentId);

        var chat = _service.ReceiveMessage(Channel.Instagram, "@test", "Sa kushton Naruto 1?");

        Assert.Equal(id, chat.Summary.Id);
        Assert.Equal(ConversationStatus.WithAssistant, chat.Summary.Status);
        Assert.Null(chat.Summary.HandOffReason);
        Assert.Equal(1, chat.Summary.AssistantReplies);
    }

    [Fact]
    public void Resolve_AnotherAgentHasIt_Throws()
    {
        var id = _service.ReceiveMessage(Channel.Instagram, "@test", "Dua të flas me një njeri").Summary.Id;
        _service.TakeConversation(id, Era);

        Assert.Throws<InvalidOperationException>(() => _service.Resolve(id, Drita));

        Assert.Equal(ConversationStatus.WithAgent, _service.GetConversation(id)!.Summary.Status);
        Assert.Equal(Era, _conversations.Get(id)!.AgentId);
    }

    [Fact]
    public void AuthenticateAgent_WrongPassword_ReturnsNull()
    {
        var hash = new PasswordHasher<Agent>().HashPassword(null!, "closr-demo");
        _agents.Agents.Add(new Agent { Id = Era, Name = "Era", Email = "era@kapitulli.test", PasswordHash = hash });

        Assert.Equal(Era, _service.AuthenticateAgent("era@kapitulli.test", "closr-demo")?.Id);
        Assert.Null(_service.AuthenticateAgent("era@kapitulli.test", "wrong"));
        Assert.Null(_service.AuthenticateAgent("nobody@kapitulli.test", "closr-demo"));
    }
}
