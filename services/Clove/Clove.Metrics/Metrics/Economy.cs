using System.Diagnostics;
using InfluxDB.Client.Api.Domain;
using InfluxDB.Client.Writes;
using Clove.Logging;

namespace Clove.Metrics;

public static class EconomyMetrics
{
    /// <summary>
    /// Call this for reporting Crolve economy changes. For example, user A buys item from user B for N Crolve (seller gets N-30%), call this function with the price user A paid (not the amount user B got).
    /// </summary>
    /// <param name="CrolveAmount">Amount of Crolve. Must be at least 0.</param>
    public static void ReportCrolveVolumeChange(long CrolveAmount)
    {
        Debug.Assert(CrolveAmount > 0);
        CloveInfluxDb.WritePointInBackground(PointData
            .Measurement("EconomyCrolveVolume")
            .Field("CrolveAmount", CrolveAmount)
            .Timestamp(DateTime.UtcNow, WritePrecision.Ms)
        );
    }

    public static void ReportItemPurchaseTime(long timeInMilliseconds, bool isThirdPartySale)
    {
        CloveInfluxDb.WritePointInBackground(PointData
            .Measurement(isThirdPartySale ? "PurchaseResaleItem" : "PurchaseItem")
            .Field("durationInMilliseconds", timeInMilliseconds)
            .Timestamp(DateTime.UtcNow, WritePrecision.Ms)
        );
    }

    public static void ReportUserAlreadyOwnsItemDuringPurchase(string logHistory, long userId, long assetId)
    {
        CloveInfluxDb.WritePointInBackground(PointData
            .Measurement("UserAlreadyOwnsItemDuringPurchase")
            .Field("userId", userId)
            .Field("assetId", assetId)
            .Field("logHistory", logHistory)
            .Timestamp(DateTime.UtcNow, WritePrecision.Ms)
        );
    }
    
    public static void ReportItemNoLongerForSaleDuringPurchase(string logHistory, long userId, long assetId)
    {
        CloveInfluxDb.WritePointInBackground(PointData
            .Measurement("ItemNoLongerForSaleDuringPurchase")
            .Field("userId", userId)
            .Field("assetId", assetId)
            .Field("logHistory", logHistory)
            .Timestamp(DateTime.UtcNow, WritePrecision.Ms)
        );
    }

    public static void ReportUserDoesNotHaveEnoughCrolveDuringPurchase(string logHistory, long userId, long assetId, long balance,
        long itemPrice)
    {
        CloveInfluxDb.WritePointInBackground(PointData
            .Measurement("UserDoesNotHaveEnoughCrolveDuringPurchase")
            .Field("userId", userId)
            .Field("assetId", assetId)
            .Field("userBalance", balance)
            .Field("itemPrice", itemPrice)
            .Field("logHistory", logHistory)
            .Timestamp(DateTime.UtcNow, WritePrecision.Ms)
        );
    }
    
    public static void ReportItemStockExhaustedDuringPurchase(string logHistory, long userId, long assetId, long maxStock, long currentStock)
    {
        CloveInfluxDb.WritePointInBackground(PointData
            .Measurement("ItemStockExhaustedDuringPurchase")
            .Field("userId", userId)
            .Field("assetId", assetId)
            .Field("maxStock", maxStock)
            .Field("currentStock", currentStock)
            .Field("logHistory", logHistory)
            .Timestamp(DateTime.UtcNow, WritePrecision.Ms)
        );
    }
}