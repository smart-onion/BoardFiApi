using System.ComponentModel.DataAnnotations;
using BoardFi.Core.Enums;
using BoardFi.Core.Primitives;

namespace BoardFi.Core.Entities;

public class Account: AggregateRoot
{
    [Required]
    public string? Username { get; set; }
    public string? LoginName { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Cabin { get; set; }
    [Required]
    public string? Folio { get; set; }
    public string? Password { get; set; }
    public string? UserType { get; set; }
    public AccountStatus? Status { get; set; }
}