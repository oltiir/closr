namespace Closr.Data.Customers;

public class MergeSuggestionRepository(ClosrDbContext db) : IMergeSuggestionRepository
{
    public MergeSuggestion? Get(Guid id) => db.MergeSuggestions.FirstOrDefault(s => s.Id == id);

    public IReadOnlyList<MergeSuggestion> ListPending() =>
        db.MergeSuggestions.Where(s => s.Status == "Pending").ToList();

    
    public bool ExistsForPair(Guid customerId, Guid duplicateId) =>
        db.MergeSuggestions.Any(s =>
            (s.CustomerId == customerId && s.DuplicateId == duplicateId)
            || (s.CustomerId == duplicateId && s.DuplicateId == customerId));

    public void Add(MergeSuggestion suggestion) => db.MergeSuggestions.Add(suggestion);

    public void Save() => db.SaveChanges();
}