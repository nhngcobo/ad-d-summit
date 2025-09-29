namespace AD_D_Summit_BackEnd.Models
{
    public class UserProfileResponse
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string Region { get; set; }
        public required string Password { get; set; }
        public required string AvatarPath { get; set; }
    }
}
