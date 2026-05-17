using System.Collections;
using Microsoft.AspNetCore.Identity;

namespace webApp.Models
{
    public class ApplicationUser : IdentityUser
    {
        public List<Link> links { get; set; } = new List<Link>();
    }
}