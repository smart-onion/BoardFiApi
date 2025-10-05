using ISS.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace ISS.Data;


public class ApplicationContext : IdentityDbContext<User>
{
    
}