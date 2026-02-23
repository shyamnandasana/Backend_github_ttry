namespace Demo.DTOs
{
    public class UserCreateDTO
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; } // plain password, hash it before storing
        public string Role { get; set; }
    }
}
