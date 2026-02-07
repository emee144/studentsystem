namespace StudentSystem.Models

{
    public class User
    {
        public int Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string Salt { get; set; } = string.Empty;  

        public int RoleId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public Role? Role { get; set; }

    }

}