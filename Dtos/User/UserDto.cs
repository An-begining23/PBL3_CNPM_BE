namespace api.Dtos.User
{
    public class UserDto
    {
         public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; }= string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string Avatar { get; set; }= string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string AdminRole { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty; 
        public string LastLogin { get; set; } = string.Empty;
    }
}