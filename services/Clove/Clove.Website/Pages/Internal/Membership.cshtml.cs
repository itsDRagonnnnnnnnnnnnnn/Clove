using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Clove.Dto.Users;
using Clove.Models.Users;

namespace Clove.Website.Pages.Internal;

public class Membership : ClovePageModel
{
    public MembershipType existingMembershipType { get; set; }
    public string? successMessage { get; set; }
    public string? errorMessage { get; set; }
    public async Task OnGet()
    {
        if (userSession == null)
            return;
        var mem = await services.users.GetUserMembership(userSession.userId);
        existingMembershipType = mem?.membershipType ?? MembershipType.None;
    }

    [BindProperty]
    public MembershipType membershipType { get; set; }
    public async Task OnPost()
    {
        if (!Enum.IsDefined(membershipType) || userSession is null)
            return;
        await services.users.InsertOrUpdateMembership(userSession.userId, membershipType);
        var metadata = MembershipMetadata.GetMetadata(membershipType);
        successMessage = "Membership successfully changed to " + metadata.displayName + ". You will now receive "  + metadata.dailyCrolve + " Crolve each day.";
        existingMembershipType = membershipType;
    }
}