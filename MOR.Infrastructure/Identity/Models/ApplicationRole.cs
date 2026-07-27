using Microsoft.AspNetCore.Identity;

namespace MOR.Infrastructure.Identity.Models;

public class ApplicationRole : IdentityRole<Guid>
{
    public ApplicationRole()
    {
        
    }
    
    public ApplicationRole(string roleName)
        : base(roleName)
    {
        
    }
}