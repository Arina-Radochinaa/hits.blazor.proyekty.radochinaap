using System.ComponentModel.DataAnnotations;

namespace ProjektServerApp.Data
{
    public class Project
    {
        public int Id { get; set; }
        [Required] public string Name { get; set; } = "";
        public string? Description { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Today;
        public DateTime? EndDate { get; set; }
        public ProjectStatus Status { get; set; } = ProjectStatus.Планируется;

        public int? OwnerUserId { get; set; }

        public List<TaskItem> Tasks { get; set; } = new();
        public List<Participant> Participants { get; set; } = new();
    }

    public enum ProjectStatus { Планируется, ВРаботе, Завершен, Приостановлен }
}