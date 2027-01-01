using Type = Clove.Models.Assets.Type;

namespace Clove.Dto.Games;

public class GameMediaEntry
{
    public Type assetType { get; set; }
    public long? imageId { get; set; }
    public string? videoHash { get; set; }
    public string? videoTitle { get; set; }
    public bool approved { get; set; }
}