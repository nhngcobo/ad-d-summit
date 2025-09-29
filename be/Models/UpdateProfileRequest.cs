namespace AD_D_Summit_BackEnd.Models
{
    public class UpdateProfileRequest
    {
        public string Email { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }

    }

    public class ConfirmAttendanceRequest
    {
        public string Attending { get; set; }
        public required string Email { get; set; }
        public string FunFact { get; set; }
        public bool? RequireAccomodation { get; set; }
        public string? DietaryRequirements { get; set; }
        public string? Roommate { get; set; }
    }

    public class ConfirmTravelRequest
    {
        public string Travel { get; set; }
        public required string Email { get; set; }
        public DateTime? ArrivalTimeOffice { get; set; }
        public DateTime? ArrivalTimeVenue { get; set; }
    }
}
