using AD_D_Summit_BackEnd.Models;

namespace AD_D_Summit_BackEnd.Repositories
{
    public interface IContactUsRepository
    {
        Task<bool> CreateContactusRequest(ContactUs request);
    }
}

