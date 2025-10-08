using Session5_oop.Interfaces;

namespace Session5_oop;

internal class BasicAuthenticationService : IAuthenticationService
{
    public string UserName { get; set; }
    public string Password { get; set; }
    public string Role { get; set; }
    public bool AuthenticateUser(string userName, string password)
    {
        if (userName == UserName && password == Password)
            return true;
        return false;
    }



    public bool AuthorizeUser(string userName, string role)
    {
        if (userName == UserName && role == Role)
            return true;
        return false;
    }

  
}
