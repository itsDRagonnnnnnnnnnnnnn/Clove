using System.Text.RegularExpressions;
using Clove.Dto.Avatar;
using Clove.Dto.Users;
using Clove.Models.Assets;
using Clove.Models.Avatar;
using Clove.Models.Users;
using Clove.Rendering;
using Clove.Services;
using Clove.Services.App.FeatureFlags;
using Clove.Services.Exceptions;
using Clove.Website.WebsiteModels.Asset;
using BadRequestException = Clove.Exceptions.BadRequestException;
using ServiceProvider = Clove.Services.ServiceProvider;
using Type = Clove.Models.Assets.Type;

namespace Clove.Website.Controllers
{
    /// <summary>
    /// This class extends ControllerServices. It is meant for extension methods that are used by multiple controllers, but also require access to multiple services.
    /// </summary>
    public class ControllerServicesExtended : ControllerServices
    {

        [Obsolete("Use AvatarService.RedrawAvatar instead")]
        public static async Task RedrawAvatar(long userId, IEnumerable<long>? newAssetIds = null, ColorEntry? colors = null,
            AvatarType? avatarType = null, bool forceRedraw = false, bool ignoreLock = false)
        {
            using var avatar = ServiceProvider.GetOrCreate<AvatarService>();
            await avatar.RedrawAvatar(userId, newAssetIds, colors, avatarType, forceRedraw, ignoreLock);
        }
        
        [Obsolete("Use MigrateItem.MigrateItemFromClove() instead")]
        public async Task<MigrateItem> MigrateItemFromClove(string CloveUrl, bool isForSale = false, int? price = null, IEnumerable<Models.Assets.Type>? allowedTypes = null)
        {
            return await MigrateItem.MigrateItemFromClove(CloveUrl, isForSale, price, allowedTypes);
        }
        
        [Obsolete("Use InventoryService instead")]
        public async Task<bool> CanViewInventory(long userId, long contextUserId = 0)
        {
            using var inv = ServiceProvider.GetOrCreate<InventoryService>();
            return await inv.CanViewInventory(userId, contextUserId);
        }

        [Obsolete("Use InventoryService instead")]
        public async Task<IEnumerable<Clove.Dto.Users.CanViewInventoryEntry>> MultiCanViewInventory(IEnumerable<long> userIds, long contextUserId = 0)
        {
            using var inv = ServiceProvider.GetOrCreate<InventoryService>();
            return await inv.MultiCanViewInventory(userIds, contextUserId);
        }
    }
}

