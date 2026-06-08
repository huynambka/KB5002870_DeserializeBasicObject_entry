using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal class InvalidRangeFileServiceException : FileServiceException
{
	public const string DefaultMessageText = "The specified byte range is invalid or unavailable.";

	public const string ErrorCode = "invalidRange";

	protected sealed override string BaseErrorCode => "invalidRange";

	protected override string DefaultMessage => "The specified byte range is invalid or unavailable.";

	protected override string SpecificErrorCode => BaseErrorCode;

	protected override HttpStatusCode StatusCode => HttpStatusCode.RequestedRangeNotSatisfiable;

	public InvalidRangeFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "The specified byte range is invalid or unavailable.")
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData))
	{
	}

	public override uint GetTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.InvalidRangeExceptionTag ?? 0;
	}

	public static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.InvalidRangeExceptionTag ?? 0;
	}
}
