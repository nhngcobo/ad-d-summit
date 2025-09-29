using AD_D_Summit_BackEnd.Models;

namespace AD_D_Summit_BackEnd.Services
{
    public interface IContactUsService
    {
        Task<(bool Success, string Message)> CreateContactUsRequest(ContactUs request);

    }
}
