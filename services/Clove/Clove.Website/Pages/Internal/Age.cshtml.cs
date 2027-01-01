using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Clove.Models.Sessions;
using Clove.Services;

namespace Clove.Website.Pages.Auth;

public class Age : ClovePageModel
{
    public bool is18Plus { get; set; }

    public async Task OnGet()
    {
        if (userSession != null)
        {
            is18Plus = await services.users.Is18Plus(userSession.userId);
        }
    }

    [BindProperty]
    public bool ageconsent { get; set; }
    
    public async Task OnPost()
    {
        return;
        if (!ageconsent)
        {
            return;
        }

        if (await services.users.Is18Plus(userSession.userId))
            return;


        is18Plus = true;
        await services.users.MarkAs18Plus(userSession.userId);
    }
}