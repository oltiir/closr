using Closr.Business.Inbox;
using Closr.Business.Inbox.Assistant;

namespace Closr.Tests.Inbox;

public class HandOffRulesTests
{
    [Theory]
    [InlineData("Dua të flas me një njeri", 0, HandOffReason.AskedForPerson)]
    [InlineData("Porosia s'ka ardhur, jam shumë keq", 0, HandOffReason.Complaint)]
    [InlineData("Sa kushton Naruto 1?", 3, HandOffReason.ThreeAnswers)]
    [InlineData("Sa kushton Naruto 1?", 2, null)]
    public void Check_ReturnsTheReasonOrNull(string text, int assistantReplies, HandOffReason? expected)
    {
        Assert.Equal(expected, HandOffRules.Check(text, assistantReplies));
    }
}
