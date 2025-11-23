namespace SafeVaultFinal.Models
{
    public class AuthUser
    {
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }           // <-- Add this line
        public string PasswordHash { get; set; }
        public string Role { get; set; }
    }
}