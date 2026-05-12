namespace LR_4.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string Login { get; set; }

        public Role UserRole { get; set; }
        public List<Project> Projects { get; set; } = new();
        public enum Role
        {
            User,
            Admin
        }
    }
}
