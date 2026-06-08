using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal class NotSupportedFileServiceException : FileServiceException
{
	public const string DefaultMessageText = "The request is not supported by the system.";

	public const string ErrorCode = "notSupported";

	protected sealed override string BaseErrorCode => "notSupported";

	protected override string DefaultMessage => "The request is not supported by the system.";

	protected override string SpecificErrorCode => BaseErrorCode;

	protected override HttpStatusCode StatusCode => HttpStatusCode.NotImplemented;

	public NotSupportedFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "The request is not supported by the system.")
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData))
	{
	}

	public override uint GetTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.NotSupportedExceptionTag ?? 0;
	}

	public static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.NotSupportedExceptionTag ?? 0;
	}
}
