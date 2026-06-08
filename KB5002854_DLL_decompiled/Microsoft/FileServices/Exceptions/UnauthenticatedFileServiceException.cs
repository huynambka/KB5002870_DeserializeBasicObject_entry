using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal class UnauthenticatedFileServiceException : FileServiceException
{
	public const string DefaultMessageText = "The caller is not authenticated.";

	public const string ErrorCode = "unauthenticated";

	protected sealed override string BaseErrorCode => "unauthenticated";

	protected override string DefaultMessage => "The caller is not authenticated.";

	protected override string SpecificErrorCode => BaseErrorCode;

	protected override HttpStatusCode StatusCode => HttpStatusCode.Unauthorized;

	public UnauthenticatedFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "The caller is not authenticated.")
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData))
	{
	}

	public override uint GetTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.UnauthenticatedExceptionTag ?? 0;
	}

	public static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.UnauthenticatedExceptionTag ?? 0;
	}
}
