using cc.falaqfood.api.Models;

namespace cc.falaqfood.api.Services;

public interface ICrmService
{
    Task<CrmContact?> LookupByPhoneAsync(string phoneNumber);
    Task<CrmContact?> GetByIdAsync(Guid id);
}

