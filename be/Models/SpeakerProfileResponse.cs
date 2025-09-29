namespace AD_D_Summit_BackEnd.Models
{
    public class SpeakerProfileResponse
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Expertise { get; set; }
        public int Rating { get; set; }
        public required string Region { get; set; }
        public int TalksGiven { get; set; }
        public int YearsExperience { get; set; }
        public int Satisfaction { get; set; }
        public required string Bio { get; set; }
        public required string ImageUrl { get; set; }
    }
}
