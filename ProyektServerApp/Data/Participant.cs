using System.ComponentModel.DataAnnotations;

namespace ProjektServerApp.Data
{
    public class Participant
    {
        public int Id { get; set; }
        [Required] public string FullName { get; set; } = "";
        public string? Position { get; set; }
        public string? Role { get; set; }
        public string? Email { get; set; }

        public int? OwnerUserId { get; set; }

        public List<TaskItem> AssignedTasks { get; set; } = new();
    }
}