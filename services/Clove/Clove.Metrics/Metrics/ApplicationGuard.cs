using InfluxDB.Client.Api.Domain;
using InfluxDB.Client.Writes;
using Clove.Logging;

namespace Clove.Metrics;

public static class ApplicationGuardMetrics
{
    public static void ReportBlockedUserAgent(string userAgent)
    {
        CloveInfluxDb.WritePointInBackground(PointData
            .Measurement("UserAgentBlocked")
            .Field("userAgent", userAgent)
            .Timestamp(DateTime.UtcNow, WritePrecision.Ms)
        );
    }

    public static void ReportAllowedUserAgent(string userAgent)
    {
        CloveInfluxDb.WritePointInBackground(PointData
            .Measurement("UserAgentAllowed")
            .Field("userAgent", userAgent)
            .Timestamp(DateTime.UtcNow, WritePrecision.Ms)
        );
    }
    
    public static void ReportCaptchaSuccessForUserAgent(string userAgent)
    {
        CloveInfluxDb.WritePointInBackground(PointData
            .Measurement("UserAgentCaptchaCompleted")
            .Field("userAgent", userAgent)
            .Timestamp(DateTime.UtcNow, WritePrecision.Ms)
        );
    }

    public static void ReportOneRequest(string pathWithoutQuery, long durationInMilliseconds)
    {
        CloveInfluxDb.WritePointInBackground(PointData
            .Measurement("WebRequest")
            .Tag("path", pathWithoutQuery)
            .Field("durationInMilliseconds", durationInMilliseconds)
            .Timestamp(DateTime.UtcNow, WritePrecision.Ms)
        );
    }
}