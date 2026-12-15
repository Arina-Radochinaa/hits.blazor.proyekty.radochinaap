namespace ProjektServerApp.Data
{
    public class EventLog
    {
        public int Id { get; set; }
        public string Description { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? UserLogin { get; set; }
    }
}
