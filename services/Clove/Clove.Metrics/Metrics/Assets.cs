using System.Diagnostics;
using InfluxDB.Client.Api.Domain;
using InfluxDB.Client.Writes;
using Clove.Logging;

namespace Clove.Metrics;

public static class AssetMetrics
{
    public static void ReportInvalidClothingImageFormatUploadAttempt(string formatName)
    {
        CloveInfluxDb.WritePointInBackground(PointData
            .Measurement("InvalidShirtImageFormatUploadAttempt")
            .Field("format", formatName)
            .Timestamp(DateTime.UtcNow, WritePrecision.Ms)
        );
    }

    public static void ReportInvalidClothingFileUploadAttempt(string error)
    {
        CloveInfluxDb.WritePointInBackground(PointData
            .Measurement("InvalidClothingFileUploadAttempt")
            .Field("error", error)
            .Timestamp(DateTime.UtcNow, WritePrecision.Ms)
        );
    }
}