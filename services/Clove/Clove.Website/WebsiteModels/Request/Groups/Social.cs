using Clove.Models.Groups;

namespace Clove.Website.WebsiteModels.Groups;

public class UpdateSocialLinkRequest
{
    public SocialLinkType type { get; set; }
    public string url { get; set; }
    public string title { get; set; }
}