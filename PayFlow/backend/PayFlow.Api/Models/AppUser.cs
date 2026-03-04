using System.ComponentModel.DataAnnotations;

namespace PayFlow.Api.Models;

public class AppUser
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string Name { get; set; } = "";

    [MaxLength(200)]
    public string Email { get; set; } = "";

    [MaxLength(500)]
    public string PasswordHash { get; set; } = "";

    [MaxLength(200)]
    public string PasswordSalt { get; set; } = "";
}
