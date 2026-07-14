using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models;

public class User
{
    public int Id { get; set; }
    [Required]
    [MaxLength(50)]
    public string UserName { get; set; } = "";
    [Required]
    [MaxLength(250)]
    public string PasswordHash { get; set; } = "";
    [Required]
    [MaxLength(250)]
    public string Role { get; set; } = "User";
    public ICollection<RefreshToken> RefreshTokens { get; set; }
        = new List<RefreshToken>();
}