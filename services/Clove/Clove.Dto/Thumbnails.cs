using Clove.Models.Assets;
using Clove.Models.Thumbnails;
using Type = Clove.Models.Assets.Type;

namespace Clove.Dto.Thumbnails;

public class ThumbnailEntry
{
    public long targetId { get; set; }
    public ThumbnailState state { get; set; }
    public string? imageUrl { get; set; }
}

public class AssetThumbnailEntryDb
{
    public long targetId { get; set; }
    public string? imageUrl { get; set; }
    public ModerationStatus moderationStatus { get; set; }
    public Type type { get; set; }
}