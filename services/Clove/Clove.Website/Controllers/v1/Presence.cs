using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Clove.Dto.Users;
using Clove.Website.WebsiteModels.Users;

namespace Clove.Website.Controllers;

[ApiController]
[Route("/apisite/presence/v1")]
public class PresenceControllerV1 : ControllerBase
{
    [HttpPost("presence/register-app-presence")]
    public async Task RegisterPresence()
    {
        // TODO: Impersonating: Don't update online status if requester is impersonating
        
    }

    [HttpPost("presence/users")]
    public async Task<GetPresenceResponse> MultiGetOnlineStatus([Required,FromBody] PresenceRequest req)
    {
        var result = await services.users.MultiGetPresence(req.userIds);
        return new()
        {
            userPresences = result,
        };
    }
}