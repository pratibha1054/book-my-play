namespace bookmyplay.API.DTOs
{
    public class LoginResponse
    {
        public long? Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Role { get; set; }
        public string? ProfilePicture { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Token { get; set; }
    }
}
