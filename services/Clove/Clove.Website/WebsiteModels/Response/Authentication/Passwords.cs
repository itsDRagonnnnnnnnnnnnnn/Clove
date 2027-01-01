namespace Clove.Website.WebsiteModels.Authentication;

public class ChangePasswordRequest
{
    public string currentPassword { get; set; }
    public string newPassword { get; set; }
}

