namespace Clove.Website.WebsiteModels.Asset;

public class CreateAdvertisementRequest
{
    public string name { get; set; }
    public IFormFile files { get; set; }
}

public class RunAdvertisementRequest
{
    public long Crolve { get; set; }
}