using Microsoft.AspNetCore.Identity;

namespace FullStack0507.MyIdentityInfrastcuture;

public class ApplicationUser: IdentityUser
{
    public string NationalCode { get; set; }
    public string VerifiedIdentity { get; set; }
}
