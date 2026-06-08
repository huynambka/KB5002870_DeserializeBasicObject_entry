using System;
using System.Net;

namespace Microsoft.FileServices.Exceptions;

internal class InvalidRequestFileServiceException : FileServiceException
{
	public const string DefaultMessageText = "The request is malformed or incorrect.";

	public const string ErrorCode = "invalidRequest";

	protected sealed override string BaseErrorCode => "invalidRequest";

	protected override string DefaultMessage => "The request is malformed or incorrect.";

	protected override string SpecificErrorCode => BaseErrorCode;

	protected override HttpStatusCode StatusCode => HttpStatusCode.BadRequest;

	public InvalidRequestFileServiceException(MonitoringData apiMonitoringData, bool exposeMessageToClient = false, bool isExpected = true, Exception innerException = null, string message = "The request is malformed or incorrect.")
		: base(message, isExpected, exposeMessageToClient, innerException, UsageTag(apiMonitoringData))
	{
	}

	protected InvalidRequestFileServiceException(string message, bool isExpected, bool exposeMessageToClient, Exception innerException, uint tag)
		: base(message, isExpected, exposeMessageToClient, innerException, tag)
	{
	}

	public override uint GetTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.InvalidRequestExceptionTag ?? 0;
	}

	public static uint UsageTag(MonitoringData apiMonitoringData)
	{
		return apiMonitoringData?.InvalidRequestExceptionTag ?? 0;
	}
}
