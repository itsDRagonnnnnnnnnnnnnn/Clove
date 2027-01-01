using System.Text.RegularExpressions;
using Clove.Libraries;
using Clove.Libraries.CloveApi;
using Clove.Services;
using Clove.Services.App.FeatureFlags;
using Clove.Services.Exceptions;
using ServiceProvider = Clove.Services.ServiceProvider;
using Clove.Models.Assets;
using Type = Clove.Models.Assets.Type;

namespace Clove.Website.WebsiteModels.Asset;

public class AssetTypeNotAllowedException : Exception
{
    public AssetTypeNotAllowedException(Clove.Models.Assets.Type? type = null) : base("Asset type is invalid or not in allowedTypes list: " + type)
    {
        
    }
}

public class MigrateItem
{
    public long assetId { get; set; }
    public long assetVersionId { get; set; }

    public MigrateItem(long assetId, long assetVersionId)
    {
        this.assetId = assetId;
        this.assetVersionId = assetVersionId;
    }

    private static Regex assetIdUrlRegex = new("\\?id=([0-9]+)");

    private static async Task<WebsiteModels.Asset.MigrateItem?> TryGetMigratedItem(long assetId)
    {
        using var assets = ServiceProvider.GetOrCreate<AssetsService>();
        try
        {
            // Check if already exists
            var ourAssetId = await assets.GetAssetIdFromCloveAssetId(assetId);
            var latestVersion = await assets.GetLatestAssetVersion(ourAssetId);
            return new WebsiteModels.Asset.MigrateItem(ourAssetId, latestVersion.assetVersionId);
        }
        catch (RecordNotFoundException)
        {
            // Don't care
        }

        return null;
    }
    
    public static async Task<MigrateItem> MigrateItemFromClove(string CloveUrl, bool isForSale = false,
        int? price = null, IEnumerable<Models.Assets.Type>? allowedTypes = null, ProductDataResponse? defaultResponse = null, bool doRender = true, bool autoApprove = false)
    {
        using var assets = ServiceProvider.GetOrCreate<AssetsService>();
        var CloveApi = new CloveApi();
        FeatureFlags.FeatureCheck(FeatureFlag.UploadContentEnabled);
        var assetId = Libraries.Assets.UrlUtilities.GetAssetIdFromUrl(CloveUrl);
        // first try, likely
        var existing = await TryGetMigratedItem(assetId);
        if (existing != null)
            return existing;
        
        await using var migrationLock = await Services.Cache.redLock.CreateLockAsync("MigrateItemFromCloveV1:"+assetId, TimeSpan.FromSeconds(30));
        if (!migrationLock.IsAcquired)
            throw new LockNotAcquiredException();
        
        // second try, very unlikely but prevents duplicates.
        existing = await TryGetMigratedItem(assetId);
        if (existing != null)
            return existing;

        var CloveDetails = defaultResponse ?? await CloveApi.GetProductInfoAssetDelivery(assetId);
        if (allowedTypes != null)
        {
            if (CloveDetails.AssetTypeId == null || !allowedTypes.Contains(CloveDetails.AssetTypeId.Value))
            {
                throw new AssetTypeNotAllowedException(CloveDetails.AssetTypeId);
            }
        }

        Stream? content;
        long? contentId = null;
        if (CloveDetails.AssetTypeId == Models.Assets.Type.Audio)
        {
            content = await CloveApi.GetAssetAudioContent(assetId);
        }
        else
        {
            if (CloveDetails is ProductInfoWithAssetDelivery extended)
            {
                var url = extended.location;
                if (string.IsNullOrEmpty(url))
                    throw new Exception("Clove did not return a URL for this asset. Is the ID correct?");
                content = await CloveApi.GetStreamAsync(url);   
            }
            else
            {
                content = await CloveApi.GetAssetContent(assetId);
            }
            if (CloveDetails.AssetTypeId is Models.Assets.Type.TeeShirt or Models.Assets.Type.Shirt
                or Models.Assets.Type.Pants)
            {
                var reader = new StreamReader(content);
                var str = await reader.ReadToEndAsync();
                content.Position = 0;

                var CloveUrls = assetIdUrlRegex.Match(str);
                if (CloveUrls.Success)
                {
                    contentId = long.Parse(CloveUrls.Groups[1].Value);
                }
                else
                {
                    throw new Exception("Could not match for CloveUrl");
                }
            }
        }

        var disableRender = !doRender;
#if DEBUG
        disableRender = true;
#endif
        var modState = autoApprove ? ModerationStatus.ReviewApproved : ((CloveDetails?.AssetTypeId is Type.Animation or Type.SolidModel or Type.Lua or Type.Mesh or Type.MeshPart or Type.Model)
            ? ModerationStatus.ReviewApproved
            : ModerationStatus.AwaitingApproval);

        if (contentId != null)
        {
            var imageData = await CloveApi.GetAssetContent((long) contentId);
            if (CloveDetails.AssetTypeId == null)
                throw new Exception("Null " + nameof(CloveDetails.AssetTypeId));
            var ok = await assets.ValidateClothing(imageData, CloveDetails.AssetTypeId.Value);
            if (ok == null)
            {
                throw new Exception("ValidateClothing() returned false");
            }

            if (CloveDetails.Name == null)
                throw new Exception("Null " + nameof(CloveDetails.Name));

            // upload content
            imageData.Position = 0;
            var shirtResult = await assets.CreateAsset(CloveDetails.Name, null, 2, CreatorType.User, 2, imageData,
                Models.Assets.Type.Image, Genre.All, modState, DateTime.UtcNow, DateTime.UtcNow,
                contentId,
                disableRender);

            imageData.Position = 0;
            var img = await Imager.ReadAsync(content);
            imageData.Position = 0;
            await assets.InsertOrUpdateAssetVersionMetadataImage(shirtResult.assetVersionId, (int)imageData.Length, img.width, img.height, img.imageFormat, await assets.GenerateImageHash(imageData));
            
            contentId = shirtResult.assetId;
            content = null;
        }

        if (CloveDetails.Name == null)
            throw new Exception("Null " + nameof(CloveDetails.Name));
        if (CloveDetails.AssetTypeId == null)
            throw new Exception("Null " + nameof(CloveDetails.AssetTypeId));
        var assetResult = await assets.CreateAsset(CloveDetails.Name, CloveDetails.Description, 2,
            CreatorType.User, 2, content, CloveDetails.AssetTypeId.Value, Genre.All,
            modState, CloveDetails.Created, CloveDetails.Updated, assetId, disableRender,
            contentId, assetIdOverride: assetId);
        
        if (CloveDetails.AssetTypeId.Value == Type.Image && content != null)
        {
            content.Position = 0;
            var img = await Imager.ReadAsync(content);
            content.Position = 0;
            await assets.InsertOrUpdateAssetVersionMetadataImage(assetResult.assetVersionId, (int)content.Length, img.width, img.height, img.imageFormat, await assets.GenerateImageHash(content));
        }

        await assets.SetItemPrice(assetResult.assetId, price, null);
        await assets.UpdateAssetMarketInfo(assetResult.assetId, isForSale, false, false, null, null);

        return new(assetResult.assetId, assetResult.assetVersionId);
    }
}