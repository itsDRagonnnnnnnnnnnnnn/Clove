using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Clove.Libraries.EasyJwt;
using Clove.Libraries.Password;
using Clove.Models.Sessions;

namespace Clove.Website.Pages.Auth;

public class Captcha : ClovePageModel
{
    public string siteKey => Clove.Configuration.HCaptchaPublicKey;
    
    [FromForm(Name = "h-captcha-response")]
    public string hCaptchaResponse { get; set; }

    
    public void OnGet()
    {
        HttpContext.Response.StatusCode = 401;
    }

    public async Task<IActionResult> OnPost()
    {
        if (string.IsNullOrEmpty(hCaptchaResponse))
        {
            HttpContext.Response.StatusCode = 401;
            return Page();
        }

        var result = await Clove.Libraries.Captcha.HCaptcha.IsValid(rawIpAddress, hCaptchaResponse);
        if (result)
        {
            var ua = HttpContext.Request.Headers.UserAgent;
            var jwt = new UserAgentBypass()
            {
                userAgent = ua,
                createdAt = DateTime.UtcNow,
            };
            jwt.ipAddress = GetIpHashWithSalt(jwt.GetSalt());
            
            var jwtService = new EasyJwt();
            var jwtToken = jwtService.CreateJwt(jwt, Clove.Configuration.UserAgentBypassSecret);
            HttpContext.Response.Cookies.Append("uabypass1", jwtToken, new()
            {
                IsEssential = true,
                Path = "/",
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(7),
                Secure = true,
            });
            Clove.Metrics.ApplicationGuardMetrics.ReportCaptchaSuccessForUserAgent(ua);
            return new RedirectResult("/auth/home");
        }
        
        return Page();
    }
}