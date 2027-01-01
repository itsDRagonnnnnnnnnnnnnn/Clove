using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Clove.Website.Pages;

public class VisitGameStudio : ClovePageModel
{
    public void OnGet()
    {
        HttpContext.Response.Headers.ContentType = "text/plain";
    }
}