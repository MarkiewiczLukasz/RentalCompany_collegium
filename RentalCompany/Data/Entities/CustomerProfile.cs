using System.ComponentModel.DataAnnotations;
using Data.Authentication;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index(nameof(UserId), IsUnique = true)]
internal sealed class CustomerProfile
{
    public int Id { get; set; }

    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;

    [DeleteBehavior(DeleteBehavior.Restrict)]
    public ApplicationUser User { get; set; } = null!;
}
