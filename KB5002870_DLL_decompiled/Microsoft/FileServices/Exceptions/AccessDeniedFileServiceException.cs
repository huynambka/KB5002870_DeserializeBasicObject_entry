using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal class AccessDeniedFileServiceException : FileServiceException
{
	public const string DefaultMessageText = "The caller does not have permission to perform the action.";

	public const string ErrorCode = "accessDenied";

	protected sealed override string BaseErrorCode => "accessDenied";

	protected override string DefaultMessage => "The caller does not have permission to perform the action.";

	protected override string SpecificErrorCode => BaseErrorCode;

	protected override HttpStatusCode StatusCode => HttpStatusCode.Forbidden;

	public AccessDeniedFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "The caller does not have permission to perform the action.", string errorResolutionUrl = null)
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData), errorResolutionUrl)
	{
	}

	protected AccessDeniedFileServiceException(string message, bool isExpected, bool exposeMessageToClient, Exception innerException, uint tag)
		: base(message, isExpected, exposeMessageToClient, innerException, tag)
	{
	}

	public override uint GetTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.AccessDeniedExceptionTag ?? 0;
	}

	public static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.AccessDeniedExceptionTag ?? 0;
	}
}
