using System.ComponentModel.DataAnnotations;

namespace ProjektServerApp.Data
{
    public class Chat
    {
        public int Id { get; set; }
        [Required] public string Name { get; set; } = "";
        public string? Description { get; set; }
        public string? Password { get; set; }   // <-- пароль комнаты (может быть пустым)
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<ChatMessage> Messages { get; set; } = new();
        public List<User> Members { get; set; } = new();
    }
}