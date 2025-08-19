using System.ComponentModel.DataAnnotations;

namespace PomodoroApp.Models
{
    public class UserAccount
    {
        public int Id { get; set; }

        [Required, StringLength(50)]
        public string Username { get; set; } = "";

        // Parolayı ASLA düz metin saklamıyoruz:
        [Required, StringLength(200)]
        public string PasswordHash { get; set; } = "";
    }
}
