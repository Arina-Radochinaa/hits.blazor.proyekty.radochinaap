using System.ComponentModel.DataAnnotations;

namespace ProjektServerApp.Data
{
    public class ChatMessage
    {
        public int Id { get; set; }
        public int ChatId { get; set; }
        public Chat? Chat { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        [Required] public string Text { get; set; } = "";
        public DateTime SentAt { get; set; } = DateTime.Now;
    }
}