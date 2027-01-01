using Clove.Models.Groups;

namespace Clove.Website.WebsiteModels.Groups;

public class UpdatePermissionsRequest
{
    public Dictionary<string, bool> permissions { get; set; }
}