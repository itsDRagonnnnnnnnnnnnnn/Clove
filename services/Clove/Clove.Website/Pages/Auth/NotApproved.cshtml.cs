using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Clove.Dto.Users;
using Clove.Models.Sessions;
using Clove.Models.Users;
using Clove.Services.Exceptions;
using Clove.Website.Controllers;

namespace Clove.Website.Pages;

public class NotApproved : ClovePageModel
{
    public UserBanEntry? ban { get; set; }
    public bool unlockAccount { get; set; }

    private async Task LoadBan()
    {
        if (userSession == null) return;
        try
        {
            ban = await services.users.GetBanData(userSession.userId);
        }
        catch (RecordNotFoundException)
        {
            if (userSession.accountStatus == AccountStatus.Ok) return;
            // TODO: Report this - means accountStatus is invalid or ban doesn't exist when it should.
            ban = new()
            {
                reason = "Reason was not specified. Please contact us via our contact page.",
                createdAt = DateTime.UtcNow,
            };
        }
    }
    public async Task<IActionResult> OnGet()
    {
        await LoadBan();
        if (ban == null)
            return Redirect("/home");
        return new PageResult();
    }

    public async Task<IActionResult> OnPost()
    {
        await LoadBan();
        if (ban == null)
            return Redirect("/home");
        if (ban.canUnlock && userSession != null)
        {
            await services.users.DeleteBan(userSession.userId);
            return new RedirectResult("/home");
        }

        return new PageResult();
    }
}