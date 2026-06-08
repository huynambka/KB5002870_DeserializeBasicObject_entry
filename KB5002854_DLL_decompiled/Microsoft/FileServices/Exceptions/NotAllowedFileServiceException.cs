using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal class NotAllowedFileServiceException : FileServiceException
{
	public const string DefaultMessageText = "The action is not allowed by the system.";

	public const string ErrorCode = "notAllowed";

	protected sealed override string BaseErrorCode => "notAllowed";

	protected override string DefaultMessage => "The action is not allowed by the system.";

	protected override string SpecificErrorCode => BaseErrorCode;

	protected override HttpStatusCode StatusCode => HttpStatusCode.Forbidden;

	public NotAllowedFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "The action is not allowed by the system.")
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData))
	{
	}

	public override uint GetTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.NotAllowedExceptionTag ?? 0;
	}

	public static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.NotAllowedExceptionTag ?? 0;
	}
}
