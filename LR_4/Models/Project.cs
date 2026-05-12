namespace LR_4.Models
{
    public class Project
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public DateTime DateStart { get; set; }
        public DateTime DateEnd { get; set; }
        public double Budget { get; set; }
        public ProjectStatus Status { get; set; } = ProjectStatus.NotStarted;

        public int? UserId { get; set; }
        public User? AssignedUser { get; set; }

        public List<ProjectStage> Stages { get; set; } = new();

        public enum ProjectStatus
        {
            NotStarted,
            InProgress,
            Completed,
            Suspended,
            Overdue
        }
    }
}