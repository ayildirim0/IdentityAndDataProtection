using System.ComponentModel.DataAnnotations;

namespace IdentityAndDataProtection.Models
{
    public class UserEnitity
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Email alanı zorunludur")]
        [EmailAddress(ErrorMessage = "Geçerli bir email giriniz")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password alanı zorunludur")]
        [MinLength(6, ErrorMessage = "Şifre en az 6 karakter olmalıdır")]
        public string PasswordHash { get; set; }
    }
}
