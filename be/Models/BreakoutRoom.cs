namespace AD_D_Summit_BackEnd.Models
{
    public class BreakoutRoom
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public required string RoomName { get; set; }
        public required string Topic { get; set; }
        public int Participants { get; set; }
        public required string BreakoutRoomTitle { get; set; }
    }
}
