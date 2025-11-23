using System.ComponentModel.DataAnnotations;

namespace SafeVaultFinal.Models
{
    public class UserModel
    {
        [Required]
        [StringLength(100)]
        public string Username { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }
    }
}