namespace Closr.Data.Customers;

public interface IMergeSuggestionRepository
{
    MergeSuggestion? Get(Guid id);

    IReadOnlyList<MergeSuggestion> ListPending();

    bool ExistsForPair(Guid customerId, Guid duplicateId);

    void Add(MergeSuggestion suggestion);

    void Save();
}