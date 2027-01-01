using Microsoft.AspNetCore.Mvc.RazorPages;
using Clove.Models.Sessions;
using Clove.Website.Controllers;

namespace Clove.Website.Pages;

public class ClovePageModel : PageModel
{
    protected ControllerServices services { get; } = new();
    public Clove.Models.Sessions.UserSession? userSession
    {
        get
        {
            var dict = HttpContext.Items;
            if (dict.ContainsKey(Clove.Website.Middleware.SessionMiddleware.CookieName))
                return (UserSession?)dict[Middleware.SessionMiddleware.CookieName];

            return null;
        }
    }

    public bool isAuthenticated => userSession != null;
    protected string rawIpAddress => Clove.Website.Controllers.ControllerBase.GetRequesterIpRaw(HttpContext);
    protected string hashedIp => Clove.Website.Controllers.ControllerBase.GetIP(rawIpAddress);

    protected string GetIpHashWithSalt(string salt)
    {
        return Clove.Website.Controllers.ControllerBase.GetIP(rawIpAddress, salt);
    }
    public string nonce { get; set; }
}