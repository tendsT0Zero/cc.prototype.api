using cc.falaqfood.api.Data;
using cc.falaqfood.api.Models;

namespace cc.falaqfood.api.Services;

public class CrmService : ICrmService
{
    private readonly InMemoryStore _store;

    public CrmService(InMemoryStore store)
    {
        _store = store;
    }

    public Task<CrmContact?> LookupByPhoneAsync(string phoneNumber)
    {
        var contact = _store.CrmContacts.Values.FirstOrDefault(c => c.Phone == phoneNumber);
        return Task.FromResult(contact);
    }

    public Task<CrmContact?> GetByIdAsync(Guid id)
    {
        _store.CrmContacts.TryGetValue(id, out var contact);
        return Task.FromResult(contact);
    }
}