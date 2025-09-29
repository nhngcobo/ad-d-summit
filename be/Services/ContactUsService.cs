using AD_D_Summit_BackEnd.Models;
using AD_D_Summit_BackEnd.Repositories;

namespace AD_D_Summit_BackEnd.Services
{
    public class ContactUsService : IContactUsService
    {
        private IContactUsRepository _repo;

        public ContactUsService(IContactUsRepository repo)
        {
            _repo = repo;
        }
        public async Task<(bool Success, string Message)> CreateContactUsRequest(ContactUs request)
        {
            var success = await _repo.CreateContactusRequest(request);

            return success
                ? (true, "Message Sent")
                : (false, "Failed to send Message");
        }
    }
}
