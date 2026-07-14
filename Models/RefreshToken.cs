using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Models;

public class RefreshToken
{
    public int Id { get; set; }
    [Required]
    [MaxLength(255)]
    public string Token { get; set; } = "";
    public DateTime Created { get; set; }
    public DateTime Expires { get; set; }
    public DateTime? Revoked { get; set; }
    public bool IsExpired => DateTime.UtcNow >= Expires;
    public bool IsActive => Revoked == null &&  !IsExpired;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
}