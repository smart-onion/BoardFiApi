using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Identity;

namespace ISS.Models;

public class User: IdentityUser
{
    public string Role { get; set; }
}