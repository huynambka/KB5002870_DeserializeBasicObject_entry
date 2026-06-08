using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal class ActivityLimitReachedFileServiceException : FileServiceException
{
	public const string DefaultMessageText = "The application or user has been throttled.";

	public const string ErrorCode = "activityLimitReached";

	protected sealed override string BaseErrorCode => "activityLimitReached";

	protected override string DefaultMessage => "The application or user has been throttled.";

	protected override string SpecificErrorCode => BaseErrorCode;

	protected override HttpStatusCode StatusCode => (HttpStatusCode)429;

	public ActivityLimitReachedFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "The application or user has been throttled.")
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData))
	{
	}

	public override uint GetTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.ActivityLimitReachedExceptionTag ?? 0;
	}

	public static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.ActivityLimitReachedExceptionTag ?? 0;
	}
}
