using System.ComponentModel.DataAnnotations;

namespace ProjektServerApp.Data
{
    public class User
    {
        public int Id { get; set; }
        [Required] public string Login { get; set; } = "";
        [Required] public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "Participant";
        public int? ParticipantId { get; set; }
        public Participant? Participant { get; set; }
    }
}