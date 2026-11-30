using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        public string UserName { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;

        // Pohranjuje se hash lozinke, nikad izvorna lozinka.
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Korisnik";

        // 1:N: jedan korisnik može imati više treninga, ali svaki trening ima jednog vlasnika.
        // Strani ključ UserId nalazi se u entitetu Workout, na strani "više".
        public ICollection<Workout> Workouts { get; set; } = new List<Workout>();
    }
}
