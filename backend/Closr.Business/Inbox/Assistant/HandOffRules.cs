namespace Closr.Business.Inbox.Assistant;

public static class HandOffRules
{
    private static readonly string[] PersonWords =
        ["njeri", "agjent", "operator", "dikush", "person", "human", "agent"];

    private static readonly string[] ComplaintWords =
        ["ankes", "ankohem", "keq", "vonë", "vone", "s'ka ardhur", "nuk ka ardhur", "complaint", "bad", "late", "broken"];

    // Kthen arsyen pse duhet agjenti, ose null
    public static HandOffReason? Check(string text, int assistantReplies)
    {
        if (PersonWords.Any(word => text.Contains(word, StringComparison.OrdinalIgnoreCase)))
            return HandOffReason.AskedForPerson;

        if (ComplaintWords.Any(word => text.Contains(word, StringComparison.OrdinalIgnoreCase)))
            return HandOffReason.Complaint;

        if (assistantReplies >= 3)
            return HandOffReason.ThreeAnswers;

        return null;
    }
}
