using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal abstract class ResyncRequiredFileServiceException : FileServiceException
{
	public const string ErrorCode = "resyncRequired";

	protected sealed override string BaseErrorCode => "resyncRequired";

	protected override HttpStatusCode StatusCode => HttpStatusCode.Gone;

	protected ResyncRequiredFileServiceException(MonitoringData apiMonitoringData, string message, bool isExpected, bool exposeMessageToClient, Exception innerException)
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData))
	{
	}

	public override uint GetTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.ResyncRequiredExceptionTag ?? 0;
	}

	public static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.ResyncRequiredExceptionTag ?? 0;
	}
}
