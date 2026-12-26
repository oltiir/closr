using Closr.Business.Inbox.Channels;

namespace Closr.Business.Customers;

public record CustomerInfo(Guid Id, string Name, string? Phone, string? Email, bool IsRisky);

public record ChannelIdentityInfo(Channel Channel, string Handle);

public record RiskFlagInfo(string Reason, int? OrderNumber, DateTime CreatedAt);

public record CustomerDetail(
    CustomerInfo Customer,
    IReadOnlyList<ChannelIdentityInfo> Identities,
    IReadOnlyList<RiskFlagInfo> RiskFlags);

public record MergeSuggestionInfo(
    Guid Id,
    CustomerInfo Customer,
    CustomerInfo Duplicate,
    string MatchedOn,
    MergeSuggestionStatus Status);